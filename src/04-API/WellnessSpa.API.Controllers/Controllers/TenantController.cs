using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using WellnessSpa.API.Controllers.Base;
using WellnessSpa.API.Controllers.Common;
using WellnessSpa.API.Controllers.Services;
using WellnessSpa.API.Interfaces.Common;
using WellnessSpa.Core.Entities.Identity;
using WellnessSpa.Data.Interfaces;
using UserRoleEnum = WellnessSpa.Core.Entities.Enums.UserRole;

namespace WellnessSpa.API.Controllers.Controllers
{
    [Route("api/v{version:apiVersion}/tenants")]
    public class TenantController : BaseController
    {
        private readonly ITenantRepository _tenantRepository;
        private readonly IUserRepository _userRepository;

        public TenantController(ITenantRepository tenantRepository, IUserRepository userRepository, ITenantContext tenantContext)
            : base(tenantContext)
        {
            _tenantRepository = tenantRepository;
            _userRepository = userRepository;
        }

        [HttpPost("onboard")]
        [AllowAnonymous]
        public async Task<ActionResult<IApiResult<OnboardingResponse>>> OnboardTenantAsync([FromBody] OnboardingRequest request)
        {
            // Validate request
            if (string.IsNullOrWhiteSpace(request.Subdomain) || 
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.BusinessName))
            {
                return Error<OnboardingResponse>("Missing required fields: subdomain, email, and business name are required");
            }

            if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8)
            {
                return Error<OnboardingResponse>("Password must be at least 8 characters long");
            }

            // Validate email format
            if (!System.Text.RegularExpressions.Regex.IsMatch(request.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                return Error<OnboardingResponse>("Invalid email format");
            }

            // Validate subdomain format
            if (!System.Text.RegularExpressions.Regex.IsMatch(request.Subdomain, @"^[a-z0-9]([a-z0-9\-]*[a-z0-9])?$"))
            {
                return Error<OnboardingResponse>("Subdomain can only contain lowercase letters, numbers, and hyphens");
            }

            // Check subdomain availability
            var subdomainAvailable = await _tenantRepository.IsDomainAvailableAsync(request.Subdomain.ToLower());
            if (!subdomainAvailable)
            {
                return Error<OnboardingResponse>("Subdomain is not available. Please choose a different subdomain.");
            }

            // Create tenant
            var tenant = new Tenant
            {
                Domain = request.Subdomain.ToLower(),
                Name = request.BusinessName,
                Plan = request.SelectedPlan ?? "starter",
                ContactEmail = request.Email.ToLower(),
                TimeZone = "UTC",
                Currency = "NGN",
                Settings = "{}",
                IsActive = true,
                Status = 1, // Active
                CreatedOn = DateTime.UtcNow,
                CreatedBy = "system",
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = "system"
            };

            // Save tenant to database
            var createdTenant = await _tenantRepository.CreateAsync(tenant);

            // Create admin user with password hash
            var salt = BCrypt.Net.BCrypt.GenerateSalt();
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password, salt);
            
            var adminUser = new User
            {
                TenantId = createdTenant.TenantId,
                Email = request.Email.ToLower(),
                PasswordHash = passwordHash,
                Salt = salt,
                Role = UserRoleEnum.TenantAdmin,
                IsActive = true,
                EmailConfirmed = true, // Auto-confirm for demo
                Status = 1, // Active
                CreatedOn = DateTime.UtcNow,
                CreatedBy = "system",
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = "system"
            };

            // Save user to database
            var createdUser = await _userRepository.CreateAsync(adminUser);

            var response = new OnboardingResponse
            {
                Success = true,
                TenantId = createdTenant.TenantId.ToString(),
                Message = "Tenant created successfully",
                RedirectUrl = $"https://{createdTenant.Domain}.wellnessspa.app/admin/dashboard.html"
            };

            return Success(response, "Onboarding completed successfully");
        }

        [HttpGet("check-subdomain/{subdomain}")]
        [AllowAnonymous]
        public async Task<ActionResult<IApiResult<SubdomainCheckResponse>>> CheckSubdomainAsync(string subdomain)
        {
            var isAvailable = await _tenantRepository.IsDomainAvailableAsync(subdomain.ToLower());
            
            // Also check reserved subdomains
            var reserved = new[] 
            { 
                "admin", "api", "www", "mail", "ftp", "app", "test", "demo", 
                "staging", "dev", "support", "help", "blog", "cdn", "static",
                "wellness", "spa", "beauty", "massage"
            };
            
            if (reserved.Contains(subdomain.ToLower()))
            {
                isAvailable = false;
            }
            
            var response = new SubdomainCheckResponse
            {
                Subdomain = subdomain,
                Available = isAvailable,
                Reason = isAvailable ? null : "Subdomain is already taken"
            };

            return Success(response);
        }

        [HttpGet("resolve/{subdomain}")]
        public async Task<ActionResult<IApiResult<TenantInfo>>> ResolveTenantAsync(string subdomain)
        {
            var tenant = await _tenantRepository.GetByDomainAsync(subdomain.ToLower());
            if (tenant == null)
            {
                return NotFound<TenantInfo>("Tenant not found");
            }

            var tenantInfo = new TenantInfo
            {
                Id = tenant.TenantId.ToString(),
                Subdomain = tenant.Domain,
                Name = tenant.Name,
                Plan = tenant.Plan,
                Status = tenant.IsActive ? "active" : "inactive",
                Features = new TenantFeatures
                {
                    MaxStaff = tenant.Plan == "starter" ? 3 : 15,
                    MaxBookingsPerMonth = tenant.Plan == "starter" ? 100 : int.MaxValue,
                    HasAdvancedAnalytics = tenant.Plan != "starter",
                    HasApiAccess = tenant.Plan != "starter"
                }
            };

            return Success(tenantInfo);
        }

    }

    public class OnboardingRequest
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string BusinessName { get; set; } = string.Empty;
        public string Subdomain { get; set; } = string.Empty;
        public string BusinessType { get; set; } = string.Empty;
        public string? SelectedPlan { get; set; }
    }

    public class OnboardingResponse
    {
        public bool Success { get; set; }
        public string TenantId { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string RedirectUrl { get; set; } = string.Empty;
    }

    public class SubdomainCheckResponse
    {
        public string Subdomain { get; set; } = string.Empty;
        public bool Available { get; set; }
        public string? Reason { get; set; }
    }

    public class TenantInfo
    {
        public string Id { get; set; } = string.Empty;
        public string Subdomain { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Plan { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public TenantFeatures Features { get; set; } = new();
    }

    public class TenantFeatures
    {
        public int MaxStaff { get; set; }
        public int MaxBookingsPerMonth { get; set; }
        public bool HasAdvancedAnalytics { get; set; }
        public bool HasApiAccess { get; set; }
    }
}