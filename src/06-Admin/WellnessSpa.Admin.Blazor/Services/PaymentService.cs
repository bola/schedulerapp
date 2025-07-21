using WellnessSpa.Business.DTOs;
using WellnessSpa.Business.DTOs.Common;

namespace WellnessSpa.Admin.Blazor.Services;

public class PaymentService
{
    private readonly ApiService _apiService;

    public PaymentService(ApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<List<PaymentDto>> GetPaymentsAsync(int page = 1, int size = 100)
    {
        try
        {
            var response = await _apiService.GetAsync<PaginatedResponse<PaymentDto>>($"/payments?page={page}&size={size}");
            return response?.Data?.ToList() ?? new List<PaymentDto>();
        }
        catch
        {
            return new List<PaymentDto>();
        }
    }

    public async Task<PaymentDto?> GetPaymentAsync(int id)
    {
        return await _apiService.GetAsync<PaymentDto>($"/payments/{id}");
    }

    public async Task<ApiResponse<PaymentDto>> ProcessPaymentAsync(PaymentDto payment)
    {
        return await _apiService.PostAsync<PaymentDto>("/payments", payment);
    }

    public async Task<ApiResponse<PaymentDto>> UpdatePaymentAsync(int id, PaymentDto payment)
    {
        return await _apiService.PutAsync<PaymentDto>($"/payments/{id}", payment);
    }

    public async Task<List<PaymentDto>?> GetPaymentsByClientAsync(int clientId)
    {
        return await _apiService.GetAsync<List<PaymentDto>>($"/payments/client/{clientId}");
    }

    public async Task<List<PaymentDto>?> GetPaymentsByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        var start = startDate.ToString("yyyy-MM-dd");
        var end = endDate.ToString("yyyy-MM-dd");
        return await _apiService.GetAsync<List<PaymentDto>>($"/payments/date-range?startDate={start}&endDate={end}");
    }

    public async Task<List<PaymentDto>?> GetPaymentsByStatusAsync(string status)
    {
        return await _apiService.GetAsync<List<PaymentDto>>($"/payments/status/{Uri.EscapeDataString(status)}");
    }

    public async Task<ApiResponse<PaymentDto>> ProcessRefundAsync(int paymentId, decimal refundAmount, string reason)
    {
        return await _apiService.PostAsync<PaymentDto>($"/payments/{paymentId}/refund", new { refundAmount, reason });
    }

    public async Task<ApiResponse<bool>> RetryPaymentAsync(int paymentId)
    {
        return await _apiService.PostAsync<bool>($"/payments/{paymentId}/retry", new { });
    }

    public async Task<ApiResponse<bool>> SendReceiptAsync(int paymentId)
    {
        return await _apiService.PostAsync<bool>($"/payments/{paymentId}/send-receipt", new { });
    }

    public async Task<List<PaymentDto>?> SearchPaymentsAsync(string searchTerm)
    {
        return await _apiService.GetAsync<List<PaymentDto>>($"/payments/search?term={Uri.EscapeDataString(searchTerm)}");
    }

    public async Task<byte[]?> ExportPaymentsAsync(DateTime? startDate = null, DateTime? endDate = null)
    {
        var queryParams = new List<string>();
        if (startDate.HasValue) queryParams.Add($"startDate={startDate.Value:yyyy-MM-dd}");
        if (endDate.HasValue) queryParams.Add($"endDate={endDate.Value:yyyy-MM-dd}");
        
        var query = queryParams.Any() ? "?" + string.Join("&", queryParams) : "";
        return await _apiService.GetAsync<byte[]>($"/payments/export{query}");
    }

    public async Task<decimal> GetRevenueAsync(DateTime? startDate = null, DateTime? endDate = null)
    {
        try
        {
            var queryParams = new List<string>();
            if (startDate.HasValue) queryParams.Add($"startDate={startDate.Value:yyyy-MM-dd}");
            if (endDate.HasValue) queryParams.Add($"endDate={endDate.Value:yyyy-MM-dd}");
            
            var query = queryParams.Any() ? "?" + string.Join("&", queryParams) : "";
            var result = await _apiService.GetAsync<decimal>($"/payments/revenue{query}");
            return result;
        }
        catch
        {
            return 0;
        }
    }
}