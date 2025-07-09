using WellnessSpa.Core.Entities.Bookings;
using WellnessSpa.Core.Entities.Enums;
using WellnessSpa.Core.Interfaces.Data.Base;

namespace WellnessSpa.Core.Interfaces.Data
{
    public interface IBookingRepository : IRepository<Booking>
    {
        Task<IEnumerable<Booking>> GetBookingsByDateAsync(DateTime date, int tenantId);
        Task<IEnumerable<Booking>> GetBookingsByDateRangeAsync(DateTime startDate, DateTime endDate, int tenantId);
        Task<IEnumerable<Booking>> GetBookingsByClientAsync(int clientId, int tenantId);
        Task<IEnumerable<Booking>> GetBookingsByStaffAsync(int staffId, DateTime date, int tenantId);
        Task<IEnumerable<Booking>> GetBookingsByResourceAsync(int resourceId, DateTime date, int tenantId);
        Task<IEnumerable<Booking>> GetBookingsByStatusAsync(BookingStatus status, int tenantId);
        Task<bool> IsTimeSlotAvailableAsync(int staffId, int? resourceId, DateTime date, string startTime, string endTime, int tenantId, int? excludeBookingId = null);
        Task<IEnumerable<Booking>> GetConflictingBookingsAsync(int staffId, int? resourceId, DateTime date, string startTime, string endTime, int tenantId);
    }
}