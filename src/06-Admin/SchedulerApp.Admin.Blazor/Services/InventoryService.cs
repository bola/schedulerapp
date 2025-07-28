using WellnessSpa.Business.DTOs;
using WellnessSpa.Business.DTOs.Common;

namespace WellnessSpa.Admin.Blazor.Services;

public class InventoryService
{
    private readonly ApiService _apiService;

    public InventoryService(ApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<List<InventoryDto>> GetInventoryAsync(int page = 1, int size = 100)
    {
        try
        {
            var response = await _apiService.GetAsync<PaginatedResponse<InventoryDto>>($"/inventory?page={page}&size={size}");
            return response?.Data?.ToList() ?? new List<InventoryDto>();
        }
        catch
        {
            return new List<InventoryDto>();
        }
    }

    public async Task<InventoryDto?> GetInventoryItemAsync(int id)
    {
        return await _apiService.GetAsync<InventoryDto>($"/inventory/{id}");
    }

    public async Task<ApiResponse<InventoryDto>> AddInventoryItemAsync(InventoryDto item)
    {
        return await _apiService.PostAsync<InventoryDto>("/inventory", item);
    }

    public async Task<ApiResponse<InventoryDto>> UpdateInventoryItemAsync(int id, InventoryDto item)
    {
        return await _apiService.PutAsync<InventoryDto>($"/inventory/{id}", item);
    }

    public async Task<ApiResponse<bool>> DeleteInventoryItemAsync(int id)
    {
        return await _apiService.DeleteAsync($"/inventory/{id}");
    }

    public async Task<List<InventoryDto>?> GetLowStockItemsAsync()
    {
        return await _apiService.GetAsync<List<InventoryDto>>("/inventory/low-stock");
    }

    public async Task<List<InventoryDto>?> GetExpiredItemsAsync()
    {
        return await _apiService.GetAsync<List<InventoryDto>>("/inventory/expired");
    }

    public async Task<List<InventoryDto>?> GetInventoryByCategoryAsync(string category)
    {
        return await _apiService.GetAsync<List<InventoryDto>>($"/inventory/category/{Uri.EscapeDataString(category)}");
    }

    public async Task<List<InventoryDto>?> SearchInventoryAsync(string searchTerm)
    {
        return await _apiService.GetAsync<List<InventoryDto>>($"/inventory/search?term={Uri.EscapeDataString(searchTerm)}");
    }

    public async Task<ApiResponse<InventoryDto>> UpdateStockAsync(int id, int quantity, string reason)
    {
        return await _apiService.PostAsync<InventoryDto>($"/inventory/{id}/update-stock", new { quantity, reason });
    }

    public async Task<ApiResponse<bool>> RestockItemAsync(int id, int quantity, decimal costPrice, string supplier)
    {
        return await _apiService.PostAsync<bool>($"/inventory/{id}/restock", new { quantity, costPrice, supplier });
    }

    public async Task<byte[]?> ExportInventoryAsync(string? category = null)
    {
        var query = !string.IsNullOrEmpty(category) ? $"?category={Uri.EscapeDataString(category)}" : "";
        return await _apiService.GetAsync<byte[]>($"/inventory/export{query}");
    }

    public async Task<decimal> GetInventoryValueAsync()
    {
        try
        {
            var result = await _apiService.GetAsync<decimal>("/inventory/value");
            return result;
        }
        catch
        {
            return 0;
        }
    }

    public async Task<List<string>?> GetCategoriesAsync()
    {
        return await _apiService.GetAsync<List<string>>("/inventory/categories");
    }

    public async Task<List<string>?> GetSuppliersAsync()
    {
        return await _apiService.GetAsync<List<string>>("/inventory/suppliers");
    }
}