using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Blazored.LocalStorage;
using WellnessSpa.Business.DTOs.Common;

namespace WellnessSpa.Admin.Blazor.Services;

public class AuthenticationService
{
    private readonly ApiService _apiService;
    private readonly ILocalStorageService _localStorage;
    private readonly AuthenticationStateProvider _authenticationStateProvider;

    public AuthenticationService(
        ApiService apiService, 
        ILocalStorageService localStorage,
        AuthenticationStateProvider authenticationStateProvider)
    {
        _apiService = apiService;
        _localStorage = localStorage;
        _authenticationStateProvider = authenticationStateProvider;
    }

    public async Task<ApiResponse<LoginResponse>> LoginAsync(string email, string password)
    {
        try
        {
            var loginRequest = new LoginRequest
            {
                Email = email,
                Password = password
            };

            var response = await _apiService.PostAsync<LoginResponse>("/auth/login", loginRequest);
            
            if (response.Success && response.Data != null)
            {
                await _localStorage.SetItemAsync("auth_token", response.Data.Token);
                await _localStorage.SetItemAsync("user_info", response.Data.User);
                await _localStorage.SetItemAsync("tenant_id", response.Data.TenantId);
                await _localStorage.SetItemAsync("tenant_subdomain", response.Data.TenantSubdomain);
                
                // Notify the authentication state provider
                ((CustomAuthenticationStateProvider)_authenticationStateProvider).NotifyUserAuthentication(response.Data.Token);
            }

            return response;
        }
        catch (Exception ex)
        {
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
            var registerRequest = new RegisterRequest
            {
                Email = email,
                Password = password,
                FullName = fullName,
                BusinessName = businessName,
                Subdomain = subdomain
            };

            var response = await _apiService.PostAsync<LoginResponse>("/auth/register", registerRequest);
            
            if (response.Success && response.Data != null)
            {
                await _localStorage.SetItemAsync("auth_token", response.Data.Token);
                await _localStorage.SetItemAsync("user_info", response.Data.User);
                await _localStorage.SetItemAsync("tenant_id", response.Data.TenantId);
                await _localStorage.SetItemAsync("tenant_subdomain", response.Data.TenantSubdomain);
                
                // Notify the authentication state provider
                ((CustomAuthenticationStateProvider)_authenticationStateProvider).NotifyUserAuthentication(response.Data.Token);
            }

            return response;
        }
        catch (Exception ex)
        {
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
        await _localStorage.RemoveItemAsync("auth_token");
        await _localStorage.RemoveItemAsync("user_info");
        await _localStorage.RemoveItemAsync("tenant_id");
        await _localStorage.RemoveItemAsync("tenant_subdomain");
        
        ((CustomAuthenticationStateProvider)_authenticationStateProvider).NotifyUserLogout();
    }

    public async Task<string?> GetCurrentUserAsync()
    {
        try
        {
            var userInfo = await _localStorage.GetItemAsync<UserInfo>("user_info");
            return userInfo?.Name;
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> IsAuthenticatedAsync()
    {
        var token = await _localStorage.GetItemAsync<string>("auth_token");
        return !string.IsNullOrEmpty(token);
    }
}

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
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
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}