using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace WellnessSpa.Admin.Blazor.Services;

public class CustomAuthenticationStateProvider : AuthenticationStateProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<CustomAuthenticationStateProvider> _logger;
    private readonly ClaimsPrincipal _anonymous = new(new ClaimsIdentity());

    public CustomAuthenticationStateProvider(IHttpContextAccessor httpContextAccessor, ILogger<CustomAuthenticationStateProvider> logger)
    {
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        try
        {
            _logger.LogInformation("=== SESSION-BASED AUTHENTICATION CHECK ===");
            
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext?.User?.Identity?.IsAuthenticated == true)
            {
                _logger.LogInformation("User authenticated via session - User: {UserName}", httpContext.User.Identity.Name);
                return Task.FromResult(new AuthenticationState(httpContext.User));
            }
            
            _logger.LogInformation("No authenticated session found, returning anonymous");
            return Task.FromResult(new AuthenticationState(_anonymous));
        }
        catch (Exception ex)
        {
            _logger.LogError("Auth check error: {Message}", ex.Message);
            return Task.FromResult(new AuthenticationState(_anonymous));
        }
    }

    public void NotifyUserAuthentication(string token)
    {
        _logger.LogInformation("=== NOTIFY USER AUTHENTICATION ===");
        _logger.LogInformation("Token received (length): {TokenLength}", token?.Length ?? 0);
        
        // Trigger authentication state change
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        
        _logger.LogInformation("Authentication state change notified");
    }

    public void NotifyUserLogout()
    {
        _logger.LogInformation("NotifyUserLogout called");
        var authState = Task.FromResult(new AuthenticationState(_anonymous));
        NotifyAuthenticationStateChanged(authState);
    }
}