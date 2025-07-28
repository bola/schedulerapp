using WellnessSpa.Business.DTOs;
using WellnessSpa.Business.DTOs.Common;

namespace WellnessSpa.Admin.Blazor.Services;

public class StaffService
{
    private readonly ApiService _apiService;

    public StaffService(ApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<List<StaffDto>> GetStaffAsync(int page = 1, int size = 100)
    {
        try
        {
            var response = await _apiService.GetAsync<PaginatedResponse<StaffDto>>($"/staff?page={page}&size={size}");
            return response?.Data?.ToList() ?? new List<StaffDto>();
        }
        catch
        {
            return new List<StaffDto>();
        }
    }

    public async Task<StaffDto?> GetStaffAsync(int id)
    {
        return await _apiService.GetAsync<StaffDto>($"/staff/{id}");
    }

    public async Task<ApiResponse<StaffDto>> CreateStaffAsync(StaffDto staff)
    {
        return await _apiService.PostAsync<StaffDto>("/staff", staff);
    }

    public async Task<ApiResponse<StaffDto>> UpdateStaffAsync(int id, StaffDto staff)
    {
        return await _apiService.PutAsync<StaffDto>($"/staff/{id}", staff);
    }

    public async Task<ApiResponse<bool>> DeleteStaffAsync(int id)
    {
        return await _apiService.DeleteAsync($"/staff/{id}");
    }

    public async Task<List<StaffDto>?> GetStaffByDepartmentAsync(string department)
    {
        return await _apiService.GetAsync<List<StaffDto>>($"/staff/department/{Uri.EscapeDataString(department)}");
    }

    public async Task<List<StaffDto>?> GetAvailableStaffAsync()
    {
        return await _apiService.GetAsync<List<StaffDto>>("/staff/available");
    }

    public async Task<List<StaffDto>?> GetStaffByServiceAsync(int serviceId)
    {
        return await _apiService.GetAsync<List<StaffDto>>($"/staff/service/{serviceId}");
    }

    public async Task<ApiResponse<bool>> UpdateStaffAvailabilityAsync(int id, bool isAvailable, string reason = "")
    {
        return await _apiService.PutAsync<bool>($"/staff/{id}/availability", new { isAvailable, reason });
    }

    public async Task<List<StaffDto>?> SearchStaffAsync(string searchTerm)
    {
        return await _apiService.GetAsync<List<StaffDto>>($"/staff/search?term={Uri.EscapeDataString(searchTerm)}");
    }
}