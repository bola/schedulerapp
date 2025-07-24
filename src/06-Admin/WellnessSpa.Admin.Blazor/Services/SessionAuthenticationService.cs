using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Components.Authorization;
using WellnessSpa.Business.DTOs.Common;

namespace WellnessSpa.Admin.Blazor.Services;

public class SessionAuthenticationService
{
    private readonly ApiService _apiService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly AuthenticationStateProvider _authenticationStateProvider;
    private readonly ILogger<SessionAuthenticationService> _logger;

    public SessionAuthenticationService(
        ApiService apiService,
        IHttpContextAccessor httpContextAccessor,
        AuthenticationStateProvider authenticationStateProvider,
        ILogger<SessionAuthenticationService> logger)
    {
        _apiService = apiService;
        _httpContextAccessor = httpContextAccessor;
        _authenticationStateProvider = authenticationStateProvider;
        _logger = logger;
    }

    public async Task<ApiResponse<LoginResponse>> LoginAsync(string email, string password, string? tenantDomain = null)
    {
        try
        {
            _logger.LogInformation("=== SESSION AUTH SERVICE LOGIN STARTED ===");
            _logger.LogInformation("Email: {Email}", email);
            _logger.LogInformation("TenantDomain: {TenantDomain}", tenantDomain ?? "172.20.240.1");
            
            var loginRequest = new LoginRequest
            {
                Email = email,
                Password = password,
                TenantDomain = tenantDomain ?? "172.20.240.1"
            };

            _logger.LogInformation("Making API call to /api/v1/auth/login...");
            _logger.LogInformation("LoginRequest object - Email: {Email}, TenantDomain: {TenantDomain}", loginRequest.Email, loginRequest.TenantDomain);
            var response = await _apiService.PostAsync<LoginResponse>("/api/v1/auth/login", loginRequest);
            
            _logger.LogInformation("API Response received - Success: {Success}", response.Success);
            _logger.LogInformation("API Response message: {Message}", response.Message);
            
            if (response.Success && response.Data != null)
            {
                _logger.LogInformation("=== API LOGIN SUCCESS ===");
                _logger.LogInformation("User ID: {UserId}", response.Data.User.Id);
                _logger.LogInformation("User Email: {UserEmail}", response.Data.User.Email);
                _logger.LogInformation("User Role: {UserRole}", response.Data.User.Role);
                _logger.LogInformation("Tenant ID: {TenantId}", response.Data.TenantId);
                
                // Create claims for the authenticated user
                var claims = new List<Claim>
                {
                    new(ClaimTypes.Name, response.Data.User.Name ?? response.Data.User.Email),
                    new(ClaimTypes.Email, response.Data.User.Email),
                    new(ClaimTypes.NameIdentifier, response.Data.User.Id.ToString()),
                    new(ClaimTypes.Role, response.Data.User.Role),
                    new("tenant_id", response.Data.TenantId),
                    new("user_id", response.Data.User.Id.ToString()),
                    new("email", response.Data.User.Email),
                    new("role", response.Data.User.Role),
                    new("jwt_token", response.Data.Token)
                };

                var claimsIdentity = new ClaimsIdentity(claims, "Identity.Application");
                var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

                // Sign in the user with session-based authentication
                var httpContext = _httpContextAccessor.HttpContext;
                if (httpContext != null)
                {
                    _logger.LogInformation("Signing in user with session-based authentication...");
                    await httpContext.SignInAsync("Identity.Application", claimsPrincipal);
                    _logger.LogInformation("User signed in successfully");
                }

                // Notify the authentication state provider
                _logger.LogInformation("Notifying authentication state provider...");
                ((CustomAuthenticationStateProvider)_authenticationStateProvider).NotifyUserAuthentication(response.Data.Token);
                _logger.LogInformation("Authentication state provider notified");
                
                _logger.LogInformation("=== SESSION AUTH SERVICE LOGIN COMPLETED SUCCESSFULLY ===");
            }
            else
            {
                _logger.LogError("=== API LOGIN FAILED ===");
                _logger.LogError("Response Success: {Success}", response.Success);
                _logger.LogError("Response Message: {Message}", response.Message);
            }

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "=== SESSION AUTH SERVICE EXCEPTION ===");
            
            return new ApiResponse<LoginResponse>
            {
                Success = false,
                Message = $"Connection failed: {ex.Message}. Please ensure the API server is running.",
                Data = null
            };
        }
    }

    public async Task<ApiResponse<LoginResponse>> RegisterAsync(string email, string password, string fullName, string businessName, string subdomain)
    {
        try
        {
            _logger.LogInformation("=== SESSION AUTH SERVICE REGISTER STARTED ===");
            _logger.LogInformation("Email: {Email}", email);
            _logger.LogInformation("FullName: {FullName}", fullName);
            _logger.LogInformation("BusinessName: {BusinessName}", businessName);
            _logger.LogInformation("Subdomain: {Subdomain}", subdomain);
            
            var registerRequest = new RegisterRequest
            {
                Email = email,
                Password = password,
                FullName = fullName,
                BusinessName = businessName,
                Subdomain = subdomain
            };

            _logger.LogInformation("Making API call to /api/v1/auth/register...");
            var response = await _apiService.PostAsync<LoginResponse>("/api/v1/auth/register", registerRequest);
            
            _logger.LogInformation("API Response received - Success: {Success}", response.Success);
            _logger.LogInformation("API Response message: {Message}", response.Message);
            
            if (response.Success && response.Data != null)
            {
                _logger.LogInformation("=== API REGISTER SUCCESS ===");
                _logger.LogInformation("User ID: {UserId}", response.Data.User.Id);
                _logger.LogInformation("User Email: {UserEmail}", response.Data.User.Email);
                _logger.LogInformation("User Role: {UserRole}", response.Data.User.Role);
                _logger.LogInformation("Tenant ID: {TenantId}", response.Data.TenantId);

                // Create claims for the authenticated user
                var claims = new List<Claim>
                {
                    new(ClaimTypes.Name, response.Data.User.Name ?? response.Data.User.Email),
                    new(ClaimTypes.Email, response.Data.User.Email),
                    new(ClaimTypes.NameIdentifier, response.Data.User.Id.ToString()),
                    new(ClaimTypes.Role, response.Data.User.Role),
                    new("tenant_id", response.Data.TenantId),
                    new("user_id", response.Data.User.Id.ToString()),
                    new("email", response.Data.User.Email),
                    new("role", response.Data.User.Role),
                    new("jwt_token", response.Data.Token)
                };

                var claimsIdentity = new ClaimsIdentity(claims, "Identity.Application");
                var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

                // Sign in the user with session-based authentication
                var httpContext = _httpContextAccessor.HttpContext;
                if (httpContext != null)
                {
                    _logger.LogInformation("Signing in user with session-based authentication...");
                    await httpContext.SignInAsync("Identity.Application", claimsPrincipal);
                    _logger.LogInformation("User signed in successfully");
                }

                // Notify the authentication state provider
                _logger.LogInformation("Notifying authentication state provider...");
                ((CustomAuthenticationStateProvider)_authenticationStateProvider).NotifyUserAuthentication(response.Data.Token);
                _logger.LogInformation("Authentication state provider notified");
                
                _logger.LogInformation("=== SESSION AUTH SERVICE REGISTER COMPLETED SUCCESSFULLY ===");
            }
            else
            {
                _logger.LogError("=== API REGISTER FAILED ===");
                _logger.LogError("Response Success: {Success}", response.Success);
                _logger.LogError("Response Message: {Message}", response.Message);
            }

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "=== SESSION AUTH SERVICE REGISTER EXCEPTION ===");
            
            return new ApiResponse<LoginResponse>
            {
                Success = false,
                Message = $"Registration failed: {ex.Message}. Please ensure the API server is running.",
                Data = null
            };
        }
    }

    public async Task LogoutAsync()
    {
        _logger.LogInformation("=== SESSION AUTH SERVICE LOGOUT ===");
        
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext != null)
        {
            await httpContext.SignOutAsync("Identity.Application");
            _logger.LogInformation("User signed out successfully");
        }
        
        ((CustomAuthenticationStateProvider)_authenticationStateProvider).NotifyUserLogout();
    }

    public async Task<string?> GetCurrentUserAsync()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext?.User?.Identity?.IsAuthenticated == true)
        {
            return httpContext.User.FindFirst(ClaimTypes.Name)?.Value;
        }
        return null;
    }

    public async Task<bool> IsAuthenticatedAsync()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        return httpContext?.User?.Identity?.IsAuthenticated == true;
    }
}

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? TenantDomain { get; set; }
}

public class RegisterRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string BusinessName { get; set; } = string.Empty;
    public string Subdomain { get; set; } = string.Empty;
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public UserInfo User { get; set; } = new();
    public string TenantId { get; set; } = string.Empty;
    public string TenantSubdomain { get; set; } = string.Empty;
}

public class UserInfo
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int TenantId { get; set; }
    
    // Computed property for full name - handle empty names gracefully
    public string Name => !string.IsNullOrWhiteSpace($"{FirstName} {LastName}".Trim()) 
        ? $"{FirstName} {LastName}".Trim() 
        : Email.Split('@')[0]; // Use email username as fallback
}