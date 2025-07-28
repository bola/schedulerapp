using WellnessSpa.Core.Entities.Bookings;
using WellnessSpa.Core.Entities.Enums;

namespace WellnessSpa.Core.Interfaces.Business
{
    public interface IBookingService
    {
        Task<Booking> CreateBookingAsync(Booking booking);
        Task<Booking?> GetBookingByIdAsync(int bookingId, int tenantId);
        Task<(IEnumerable<Booking> bookings, int totalCount)> GetBookingsAsync(int tenantId, int page, int size);
        Task<IEnumerable<Booking>> GetBookingsByDateAsync(DateTime date, int tenantId);
        Task<IEnumerable<Booking>> GetBookingsByClientAsync(int clientId, int tenantId);
        Task<IEnumerable<Booking>> GetBookingsByStaffAsync(int staffId, DateTime date, int tenantId);
        Task<IEnumerable<Booking>> GetBookingsByDateRangeAsync(int tenantId, DateTime startDate, DateTime endDate);
        Task<IEnumerable<Booking>> GetTodaysBookingsAsync(int tenantId);
        Task<Booking> UpdateBookingAsync(Booking booking);
        Task<bool> UpdateBookingStatusAsync(int bookingId, BookingStatus status, int tenantId, string modifiedBy);
        Task<bool> RescheduleBookingAsync(int bookingId, DateTime newDate, string newTime, int tenantId, string modifiedBy);
        Task<bool> CancelBookingAsync(int bookingId, string reason, int tenantId, string modifiedBy);
        Task<bool> ConfirmBookingAsync(int bookingId, int tenantId, string modifiedBy);
        Task<bool> DeleteBookingAsync(int bookingId, int tenantId, string deletedBy);
        Task<bool> CheckAvailabilityAsync(int serviceId, int staffId, DateTime date, string time, int tenantId);
        Task<bool> IsResourceAvailableAsync(int resourceId, DateTime date, string time, int tenantId, int? excludeBookingId = null);
        Task<bool> IsStaffAvailableAsync(int staffId, DateTime date, string time, int tenantId, int? excludeBookingId = null);
    }
}