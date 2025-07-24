using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Blazored.LocalStorage;
using WellnessSpa.Business.DTOs.Common;

namespace WellnessSpa.Admin.Blazor.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;
    private readonly ILocalStorageService _localStorage;
    private readonly IConfiguration _configuration;
    private readonly TenantService _tenantService;
    private readonly ILogger<ApiService> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    public ApiService(HttpClient httpClient, ILocalStorageService localStorage, IConfiguration configuration, TenantService tenantService, ILogger<ApiService> logger)
    {
        _httpClient = httpClient;
        _localStorage = localStorage;
        _configuration = configuration;
        _tenantService = tenantService;
        _logger = logger;
        
        var baseUrl = _configuration["ApiSettings:BaseUrl"];
        _logger.LogInformation("=== API SERVICE CONSTRUCTOR ===");
        _logger.LogInformation("Base URL from config: {BaseUrl}", baseUrl);
        
        // Don't set BaseAddress for server-side calls in Blazor Server
        // We'll construct absolute URLs manually
        _logger.LogInformation("Using manual URL construction for server-side HTTP calls");
        
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase, // API returns camelCase (success, message, data)
            WriteIndented = true,
            // Allow special characters in JSON strings (fixes password with ! character)
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            PropertyNameCaseInsensitive = true // Allow case-insensitive matching
        };
    }

    private async Task SetAuthorizationHeader()
    {
        var token = await _localStorage.GetItemAsync<string>("auth_token");
        if (!string.IsNullOrEmpty(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }

    private async Task SetTenantHeaders()
    {
        var tenantId = await _localStorage.GetItemAsync<string>("tenant_id");
        var tenantSubdomain = await _localStorage.GetItemAsync<string>("tenant_subdomain");
        var currentHost = await _tenantService.GetCurrentHostAsync();
        
        if (!string.IsNullOrEmpty(tenantId))
        {
            _httpClient.DefaultRequestHeaders.Remove("X-Tenant-Id");
            _httpClient.DefaultRequestHeaders.Add("X-Tenant-Id", tenantId);
        }
        
        if (!string.IsNullOrEmpty(tenantSubdomain))
        {
            _httpClient.DefaultRequestHeaders.Remove("X-Tenant-Subdomain");
            _httpClient.DefaultRequestHeaders.Add("X-Tenant-Subdomain", tenantSubdomain);
        }
        
        // Send the current host for tenant resolution
        if (!string.IsNullOrEmpty(currentHost))
        {
            _httpClient.DefaultRequestHeaders.Remove("X-Client-Host");
            _httpClient.DefaultRequestHeaders.Add("X-Client-Host", currentHost);
        }
    }

    private void SetHostHeader(string hostValue)
    {
        if (!string.IsNullOrEmpty(hostValue))
        {
            _httpClient.DefaultRequestHeaders.Remove("Host");
            _httpClient.DefaultRequestHeaders.Add("Host", hostValue);
        }
    }

    public async Task<T?> GetAsync<T>(string endpoint)
    {
        try
        {
            await SetAuthorizationHeader();
            await SetTenantHeaders();
            
            var response = await _httpClient.GetAsync(endpoint);
            
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<T>(content, _jsonOptions);
            }
            
            return default(T);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"API GET Error: {ex.Message}");
            return default(T);
        }
    }

    public async Task<ApiResponse<T>> PostAsync<T>(string endpoint, object data)
    {
        try
        {
            await SetAuthorizationHeader();
            await SetTenantHeaders();
            
            var json = JsonSerializer.Serialize(data, _jsonOptions);
            var baseUrl = _configuration["ApiSettings:BaseUrl"];
            var absoluteUrl = $"{baseUrl?.TrimEnd('/')}{endpoint}";
            
            _logger.LogInformation("=== API POST REQUEST ===");
            _logger.LogInformation("Base URL from config: {BaseUrl}", baseUrl);
            _logger.LogInformation("Endpoint: {Endpoint}", endpoint);
            _logger.LogInformation("Constructed absolute URL: {AbsoluteUrl}", absoluteUrl);
            _logger.LogInformation("Request JSON: {Json}", json);
            
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync(absoluteUrl, content);
            var responseContent = await response.Content.ReadAsStringAsync();
            
            _logger.LogInformation("=== API RESPONSE ===");
            _logger.LogInformation("Status Code: {StatusCode}", response.StatusCode);
            _logger.LogInformation("Response Headers: {Headers}", string.Join(", ", response.Headers.Select(h => $"{h.Key}: {string.Join(", ", h.Value)}")));
            _logger.LogInformation("Content-Type: {ContentType}", response.Content.Headers.ContentType?.ToString());
            
            // If response content looks like HTML (404 error), log it completely
            if (responseContent.Contains("<html") || responseContent.Contains("<!DOCTYPE"))
            {
                _logger.LogError("=== RECEIVED HTML INSTEAD OF JSON ===");
                _logger.LogError("Full HTML Response: {HtmlContent}", responseContent);
            }
            else
            {
                _logger.LogInformation("Response Content: {Content}", responseContent);
            }
            
            if (response.IsSuccessStatusCode)
            {
                var result = JsonSerializer.Deserialize<ApiResponse<T>>(responseContent, _jsonOptions);
                return result ?? new ApiResponse<T> { Success = false, Message = "Failed to deserialize response" };
            }
            
            return new ApiResponse<T> 
            { 
                Success = false, 
                Message = $"API Error: {response.StatusCode}" 
            };
        }
        catch (Exception ex)
        {
            _logger.LogError("API POST Error: {Message}", ex.Message);
            return new ApiResponse<T> 
            { 
                Success = false, 
                Message = ex.Message 
            };
        }
    }

    public async Task<ApiResponse<T>> PutAsync<T>(string endpoint, object data)
    {
        try
        {
            await SetAuthorizationHeader();
            await SetTenantHeaders();
            
            var json = JsonSerializer.Serialize(data, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PutAsync(endpoint, content);
            var responseContent = await response.Content.ReadAsStringAsync();
            
            if (response.IsSuccessStatusCode)
            {
                var result = JsonSerializer.Deserialize<ApiResponse<T>>(responseContent, _jsonOptions);
                return result ?? new ApiResponse<T> { Success = false, Message = "Failed to deserialize response" };
            }
            
            return new ApiResponse<T> 
            { 
                Success = false, 
                Message = $"API Error: {response.StatusCode}" 
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"API PUT Error: {ex.Message}");
            return new ApiResponse<T> 
            { 
                Success = false, 
                Message = ex.Message 
            };
        }
    }

    public async Task<ApiResponse<bool>> DeleteAsync(string endpoint)
    {
        try
        {
            await SetAuthorizationHeader();
            await SetTenantHeaders();
            
            var response = await _httpClient.DeleteAsync(endpoint);
            
            return new ApiResponse<bool> 
            { 
                Success = response.IsSuccessStatusCode,
                Data = response.IsSuccessStatusCode,
                Message = response.IsSuccessStatusCode ? "Deleted successfully" : $"Error: {response.StatusCode}"
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"API DELETE Error: {ex.Message}");
            return new ApiResponse<bool> 
            { 
                Success = false, 
                Data = false,
                Message = ex.Message 
            };
        }
    }
}