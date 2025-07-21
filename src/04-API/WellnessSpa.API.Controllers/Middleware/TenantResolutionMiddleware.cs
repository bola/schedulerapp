using WellnessSpa.API.Controllers.Services;
using WellnessSpa.Data.Interfaces;

namespace WellnessSpa.API.Controllers.Middleware
{
    public class TenantResolutionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<TenantResolutionMiddleware> _logger;

        public TenantResolutionMiddleware(RequestDelegate next, ILogger<TenantResolutionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, ITenantContext tenantContext, ITenantRepository tenantRepository)
        {
            try
            {
                await ResolveTenantAsync(context, tenantContext, tenantRepository);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to resolve tenant from request");
                // Continue without tenant resolution - fallback to default
            }

            await _next(context);
        }

        private async Task ResolveTenantAsync(HttpContext context, ITenantContext tenantContext, ITenantRepository tenantRepository)
        {
            // Clear any existing tenant context
            tenantContext.Clear();

            // Skip tenant resolution for certain paths
            var path = context.Request.Path.Value?.ToLower();
            if (ShouldSkipTenantResolution(path))
            {
                _logger.LogDebug("Skipping tenant resolution for path: {Path}", path);
                return;
            }

            // Try multiple resolution strategies in order of preference
            
            // 1. Try Host header (subdomain resolution)
            if (await TryResolveFromHostHeader(context, tenantContext, tenantRepository))
            {
                _logger.LogDebug("Resolved tenant {TenantId} from Host header: {Subdomain}", 
                    tenantContext.TenantId, tenantContext.Subdomain);
                return;
            }

            // 2. Try X-Tenant-Id header
            if (TryResolveFromTenantHeader(context, tenantContext))
            {
                _logger.LogDebug("Resolved tenant {TenantId} from X-Tenant-Id header", tenantContext.TenantId);
                return;
            }

            // 3. Try JWT claims (if authenticated)
            if (TryResolveFromJwtClaims(context, tenantContext))
            {
                _logger.LogDebug("Resolved tenant {TenantId} from JWT claims", tenantContext.TenantId);
                return;
            }

            // 4. Development fallback - use default tenant
            if (ShouldUseDevelopmentFallback(context))
            {
                tenantContext.SetTenant(1, "default");
                _logger.LogDebug("Using development fallback tenant: 1");
            }
        }

        private async Task<bool> TryResolveFromHostHeader(HttpContext context, ITenantContext tenantContext, ITenantRepository tenantRepository)
        {
            var host = context.Request.Host.Host;
            if (string.IsNullOrEmpty(host))
                return false;

            // Handle localhost development scenarios
            if (host == "localhost" || host == "127.0.0.1" || host.StartsWith("192.168.") || host.StartsWith("10."))
            {
                // For development, check if there's a subdomain query parameter
                if (context.Request.Query.TryGetValue("subdomain", out var subdomainParam))
                {
                    var subdomainValue = subdomainParam.ToString();
                    if (!string.IsNullOrEmpty(subdomainValue))
                    {
                        var tenant = await tenantRepository.GetByDomainAsync(subdomainValue);
                        if (tenant != null && tenant.IsActive)
                        {
                            tenantContext.SetTenant(tenant.TenantId, subdomainValue);
                            return true;
                        }
                    }
                }
                return false;
            }

            // Extract subdomain from host (e.g., "myspa.wellnessspa.app" -> "myspa")
            var parts = host.Split('.');
            if (parts.Length < 3) // Need at least subdomain.domain.tld
                return false;

            var subdomain = parts[0].ToLower();
            
            // Skip common non-tenant subdomains
            var reservedSubdomains = new[] { "www", "api", "admin", "app", "cdn", "static", "assets", "mail" };
            if (reservedSubdomains.Contains(subdomain))
                return false;

            // Look up tenant by subdomain
            var tenantEntity = await tenantRepository.GetByDomainAsync(subdomain);
            if (tenantEntity != null && tenantEntity.IsActive)
            {
                tenantContext.SetTenant(tenantEntity.TenantId, subdomain);
                return true;
            }

            return false;
        }

        private bool TryResolveFromTenantHeader(HttpContext context, ITenantContext tenantContext)
        {
            if (context.Request.Headers.TryGetValue("X-Tenant-Id", out var headerValue))
            {
                var tenantIdStr = headerValue.FirstOrDefault();
                if (int.TryParse(tenantIdStr, out var tenantId) && tenantId > 0)
                {
                    tenantContext.SetTenant(tenantId, $"tenant-{tenantId}");
                    return true;
                }
            }
            return false;
        }

        private bool TryResolveFromJwtClaims(HttpContext context, ITenantContext tenantContext)
        {
            var user = context.User;
            if (user?.Identity?.IsAuthenticated == true)
            {
                var tenantClaim = user.FindFirst("tenant_id")?.Value;
                if (int.TryParse(tenantClaim, out var tenantId) && tenantId > 0)
                {
                    tenantContext.SetTenant(tenantId, $"jwt-tenant-{tenantId}");
                    return true;
                }
            }
            return false;
        }

        private bool ShouldSkipTenantResolution(string? path)
        {
            if (string.IsNullOrEmpty(path))
                return false;

            var skipPaths = new[]
            {
                "/health",
                "/swagger",
                "/api/v1/tenants/onboard",
                "/api/v1/tenants/check-subdomain",
                "/api/v1/tenants/resolve"
            };

            return skipPaths.Any(skipPath => path.StartsWith(skipPath));
        }

        private bool ShouldUseDevelopmentFallback(HttpContext context)
        {
            // Use fallback in development environment
            var isDevelopment = context.RequestServices.GetService<IWebHostEnvironment>()?.IsDevelopment() ?? false;
            if (!isDevelopment)
                return false;

            // Only for localhost requests
            var host = context.Request.Host.Host;
            return host == "localhost" || host == "127.0.0.1" || host.StartsWith("192.168.") || host.StartsWith("10.");
        }
    }
}