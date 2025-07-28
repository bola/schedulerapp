using WellnessSpa.Business.DTOs.Common;

namespace WellnessSpa.Admin.Blazor.Services;

public class DashboardService
{
    private readonly ApiService _apiService;

    public DashboardService(ApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<DashboardStats?> GetDashboardStatsAsync()
    {
        try
        {
            var today = DateTime.Today;
            var startOfMonth = new DateTime(today.Year, today.Month, 1);
            var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);

            // Get all dashboard data in parallel
            var todaysBookingsTask = _apiService.GetAsync<List<object>>("/bookings/today");
            var todaysVisitsTask = _apiService.GetAsync<List<object>>("/visits/today");
            var todaysPaymentsTask = _apiService.GetAsync<List<object>>("/payments/today");
            var monthlyRevenueTask = _apiService.GetAsync<decimal>($"/payments/revenue?startDate={startOfMonth:yyyy-MM-dd}&endDate={endOfMonth:yyyy-MM-dd}");
            var outstandingTask = _apiService.GetAsync<decimal>("/payments/outstanding");
            var clientsTask = _apiService.GetAsync<PaginatedResponse<object>>("/clients?page=1&size=1");

            await Task.WhenAll(todaysBookingsTask, todaysVisitsTask, todaysPaymentsTask, monthlyRevenueTask, outstandingTask, clientsTask);

            var todaysBookings = await todaysBookingsTask;
            var todaysVisits = await todaysVisitsTask;
            var todaysPayments = await todaysPaymentsTask;
            var monthlyRevenue = await monthlyRevenueTask;
            var outstanding = await outstandingTask;
            var clients = await clientsTask;

            return new DashboardStats
            {
                TodaysAppointments = todaysBookings?.Count ?? 0,
                TodaysVisits = todaysVisits?.Count ?? 0,
                TodaysRevenue = todaysPayments?.Count * 50000 ?? 0, // Mock calculation
                MonthlyRevenue = monthlyRevenue,
                OutstandingAmount = outstanding,
                TotalClients = clients?.TotalCount ?? 0,
                BookingRate = CalculateBookingRate(todaysBookings?.Count ?? 0),
                StaffUtilization = CalculateStaffUtilization()
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Dashboard Service Error: {ex.Message}");
            return new DashboardStats();
        }
    }

    private static decimal CalculateBookingRate(int todaysBookings)
    {
        // Simple calculation - in reality this would be more complex
        return Math.Min(95, 60 + (todaysBookings * 2));
    }

    private static decimal CalculateStaffUtilization()
    {
        // Mock calculation - in reality this would come from staff scheduling data
        return Random.Shared.Next(70, 90);
    }
}

public class DashboardStats
{
    public int TodaysAppointments { get; set; }
    public int TodaysVisits { get; set; }
    public decimal TodaysRevenue { get; set; }
    public decimal MonthlyRevenue { get; set; }
    public decimal OutstandingAmount { get; set; }
    public int TotalClients { get; set; }
    public decimal BookingRate { get; set; }
    public decimal StaffUtilization { get; set; }
}