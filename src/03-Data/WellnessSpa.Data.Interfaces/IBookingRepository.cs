using WellnessSpa.Core.Entities.Bookings;
using WellnessSpa.Data.Interfaces.Base;

namespace WellnessSpa.Data.Interfaces
{
    public interface IBookingRepository : IRepository<Booking>
    {
        Task<IEnumerable<Booking>> GetByDateRangeAsync(int tenantId, DateTime startDate, DateTime endDate);
        Task<IEnumerable<Booking>> GetByStaffIdAsync(int tenantId, int staffId, DateTime date);
        Task<IEnumerable<Booking>> GetByClientIdAsync(int tenantId, int clientId);
        Task<IEnumerable<Booking>> GetByResourceIdAsync(int tenantId, int resourceId, DateTime date);
        Task<bool> IsResourceAvailableAsync(int tenantId, int resourceId, DateTime date, TimeSpan startTime, TimeSpan endTime);
        Task<bool> IsStaffAvailableAsync(int tenantId, int staffId, DateTime date, TimeSpan startTime, TimeSpan endTime);
        Task<IEnumerable<Booking>> GetTodaysBookingsAsync(int tenantId);
        Task<IEnumerable<Booking>> GetUpcomingBookingsAsync(int tenantId, int days = 7);
        Task<IEnumerable<Booking>> GetBookingsByStatusAsync(int tenantId, int status);
    }
}