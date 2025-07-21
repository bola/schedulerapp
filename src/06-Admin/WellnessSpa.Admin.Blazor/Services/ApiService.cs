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
    private readonly JsonSerializerOptions _jsonOptions;

    public ApiService(HttpClient httpClient, ILocalStorageService localStorage, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _localStorage = localStorage;
        _configuration = configuration;
        
        var baseUrl = _configuration["ApiSettings:BaseUrl"];
        if (!string.IsNullOrEmpty(baseUrl))
        {
            _httpClient.BaseAddress = new Uri(baseUrl);
        }
        
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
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
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync(endpoint, content);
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
            Console.WriteLine($"API POST Error: {ex.Message}");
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