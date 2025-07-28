using WellnessSpa.Business.DTOs;
using WellnessSpa.Business.DTOs.Common;

namespace WellnessSpa.Admin.Blazor.Services;

public class BookingService
{
    private readonly ApiService _apiService;

    public BookingService(ApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<List<BookingDto>> GetBookingsAsync(int page = 1, int size = 100)
    {
        try
        {
            var response = await _apiService.GetAsync<PaginatedResponse<BookingDto>>($"/bookings?page={page}&size={size}");
            return response?.Data?.ToList() ?? new List<BookingDto>();
        }
        catch
        {
            return new List<BookingDto>();
        }
    }

    public async Task<BookingDto?> GetBookingAsync(int id)
    {
        return await _apiService.GetAsync<BookingDto>($"/bookings/{id}");
    }

    public async Task<ApiResponse<BookingDto>> CreateBookingAsync(BookingDto booking)
    {
        return await _apiService.PostAsync<BookingDto>("/bookings", booking);
    }

    public async Task<ApiResponse<BookingDto>> UpdateBookingAsync(int id, BookingDto booking)
    {
        return await _apiService.PutAsync<BookingDto>($"/bookings/{id}", booking);
    }

    public async Task<List<BookingDto>?> GetTodaysBookingsAsync()
    {
        return await _apiService.GetAsync<List<BookingDto>>("/bookings/today");
    }

    public async Task<List<BookingDto>?> GetBookingsByClientAsync(int clientId)
    {
        return await _apiService.GetAsync<List<BookingDto>>($"/bookings/client/{clientId}");
    }

    public async Task<List<BookingDto>?> GetBookingsByStaffAsync(int staffId)
    {
        return await _apiService.GetAsync<List<BookingDto>>($"/bookings/staff/{staffId}");
    }

    public async Task<List<BookingDto>?> GetBookingsByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        var start = startDate.ToString("yyyy-MM-dd");
        var end = endDate.ToString("yyyy-MM-dd");
        return await _apiService.GetAsync<List<BookingDto>>($"/bookings/date-range?startDate={start}&endDate={end}");
    }

    public async Task<ApiResponse<bool>> CancelBookingAsync(int id, string reason)
    {
        return await _apiService.PostAsync<bool>($"/bookings/{id}/cancel", new { reason });
    }

    public async Task<ApiResponse<bool>> ConfirmBookingAsync(int id)
    {
        return await _apiService.PostAsync<bool>($"/bookings/{id}/confirm", new { });
    }

    public async Task<ApiResponse<bool>> StartServiceAsync(int id)
    {
        return await _apiService.PostAsync<bool>($"/bookings/{id}/start", new { });
    }

    public async Task<ApiResponse<bool>> CompleteBookingAsync(int id)
    {
        return await _apiService.PostAsync<bool>($"/bookings/{id}/complete", new { });
    }
}