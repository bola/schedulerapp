using WellnessSpa.Business.DTOs;
using WellnessSpa.Business.DTOs.Common;

namespace WellnessSpa.Admin.Blazor.Services;

public class ServiceService
{
    private readonly ApiService _apiService;

    public ServiceService(ApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<List<ServiceDto>> GetServicesAsync(int page = 1, int size = 100)
    {
        try
        {
            var response = await _apiService.GetAsync<PaginatedResponse<ServiceDto>>($"/services?page={page}&size={size}");
            return response?.Data?.ToList() ?? new List<ServiceDto>();
        }
        catch
        {
            return new List<ServiceDto>();
        }
    }

    public async Task<ServiceDto?> GetServiceAsync(int id)
    {
        return await _apiService.GetAsync<ServiceDto>($"/services/{id}");
    }

    public async Task<ApiResponse<ServiceDto>> CreateServiceAsync(ServiceDto service)
    {
        return await _apiService.PostAsync<ServiceDto>("/services", service);
    }

    public async Task<ApiResponse<ServiceDto>> UpdateServiceAsync(int id, ServiceDto service)
    {
        return await _apiService.PutAsync<ServiceDto>($"/services/{id}", service);
    }

    public async Task<ApiResponse<bool>> DeleteServiceAsync(int id)
    {
        return await _apiService.DeleteAsync($"/services/{id}");
    }

    public async Task<List<ServiceDto>?> GetServicesByCategoryAsync(string category)
    {
        return await _apiService.GetAsync<List<ServiceDto>>($"/services/category/{Uri.EscapeDataString(category)}");
    }

    public async Task<List<ServiceDto>?> GetPopularServicesAsync()
    {
        return await _apiService.GetAsync<List<ServiceDto>>("/services/popular");
    }

    public async Task<List<ServiceDto>?> GetServicesByStaffAsync(int staffId)
    {
        return await _apiService.GetAsync<List<ServiceDto>>($"/services/staff/{staffId}");
    }

    public async Task<ApiResponse<bool>> ToggleServiceStatusAsync(int id)
    {
        return await _apiService.PutAsync<bool>($"/services/{id}/toggle-status", new { });
    }

    public async Task<List<ServiceDto>?> SearchServicesAsync(string searchTerm)
    {
        return await _apiService.GetAsync<List<ServiceDto>>($"/services/search?term={Uri.EscapeDataString(searchTerm)}");
    }

    public async Task<List<string>?> GetServiceCategoriesAsync()
    {
        return await _apiService.GetAsync<List<string>>("/services/categories");
    }
}