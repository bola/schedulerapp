using WellnessSpa.Core.Entities.Bookings;
using WellnessSpa.Core.Entities.Enums;
using WellnessSpa.Core.Interfaces.Business;
using WellnessSpa.Data.Interfaces;

namespace WellnessSpa.Business.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IClientRepository _clientRepository;
        private readonly IPaymentRepository _paymentRepository;

        public BookingService(
            IBookingRepository bookingRepository,
            IClientRepository clientRepository,
            IPaymentRepository paymentRepository)
        {
            _bookingRepository = bookingRepository;
            _clientRepository = clientRepository;
            _paymentRepository = paymentRepository;
        }

        public async Task<Booking> CreateBookingAsync(Booking booking)
        {
            // Validate business rules
            await ValidateBookingAsync(booking);
            
            // Set initial status
            booking.BookingStatus = BookingStatus.Scheduled;
            booking.CreatedOn = DateTime.UtcNow;
            booking.ModifiedOn = DateTime.UtcNow;

            return await _bookingRepository.CreateAsync(booking);
        }

        public async Task<Booking?> GetBookingByIdAsync(int bookingId, int tenantId)
        {
            return await _bookingRepository.GetByIdAsync(bookingId, tenantId);
        }

        public async Task<IEnumerable<Booking>> GetBookingsByDateAsync(DateTime date, int tenantId)
        {
            // Use GetTodaysBookingsAsync if it's today, otherwise use GetByDateRangeAsync for single day
            if (date.Date == DateTime.UtcNow.Date)
            {
                return await _bookingRepository.GetTodaysBookingsAsync(tenantId);
            }
            return await _bookingRepository.GetByDateRangeAsync(tenantId, date.Date, date.Date.AddDays(1));
        }

        public async Task<IEnumerable<Booking>> GetBookingsByClientAsync(int clientId, int tenantId)
        {
            return await _bookingRepository.GetByClientIdAsync(tenantId, clientId);
        }

        public async Task<IEnumerable<Booking>> GetBookingsByStaffAsync(int staffId, DateTime date, int tenantId)
        {
            return await _bookingRepository.GetByStaffIdAsync(tenantId, staffId, date);
        }

        public async Task<bool> UpdateBookingStatusAsync(int bookingId, BookingStatus status, int tenantId, string modifiedBy)
        {
            var booking = await _bookingRepository.GetByIdAsync(bookingId, tenantId);
            if (booking == null) return false;

            booking.BookingStatus = status;
            booking.ModifiedOn = DateTime.UtcNow;
            booking.ModifiedBy = modifiedBy;

            return await _bookingRepository.UpdateAsync(booking);
        }

        public async Task<bool> RescheduleBookingAsync(int bookingId, DateTime newDate, string newTime, int tenantId, string modifiedBy)
        {
            var booking = await _bookingRepository.GetByIdAsync(bookingId, tenantId);
            if (booking == null) return false;

            // Validate new time slot is available
            var isAvailable = await IsResourceAvailableAsync(booking.ResourceId ?? 0, newDate, newTime, tenantId, bookingId);
            if (!isAvailable) return false;

            booking.BookingDate = newDate;
            booking.StartTime = newTime;
            booking.ModifiedOn = DateTime.UtcNow;
            booking.ModifiedBy = modifiedBy;

            return await _bookingRepository.UpdateAsync(booking);
        }

        public async Task<bool> CancelBookingAsync(int bookingId, string reason, int tenantId, string modifiedBy)
        {
            var booking = await _bookingRepository.GetByIdAsync(bookingId, tenantId);
            if (booking == null) return false;

            booking.BookingStatus = BookingStatus.Cancelled;
            booking.Notes = $"Cancelled: {reason}";
            booking.ModifiedOn = DateTime.UtcNow;
            booking.ModifiedBy = modifiedBy;

            return await _bookingRepository.UpdateAsync(booking);
        }

        public async Task<(IEnumerable<Booking> bookings, int totalCount)> GetBookingsAsync(int tenantId, int page, int size)
        {
            var allBookings = await _bookingRepository.GetAllAsync(tenantId);
            var totalCount = allBookings.Count();
            var pagedBookings = allBookings.Skip((page - 1) * size).Take(size);
            return (pagedBookings, totalCount);
        }

        public async Task<IEnumerable<Booking>> GetBookingsByDateRangeAsync(int tenantId, DateTime startDate, DateTime endDate)
        {
            return await _bookingRepository.GetByDateRangeAsync(tenantId, startDate, endDate);
        }

        public async Task<IEnumerable<Booking>> GetTodaysBookingsAsync(int tenantId)
        {
            return await GetBookingsByDateAsync(DateTime.Today, tenantId);
        }

        public async Task<Booking> UpdateBookingAsync(Booking booking)
        {
            booking.ModifiedOn = DateTime.UtcNow;
            await _bookingRepository.UpdateAsync(booking);
            return booking;
        }

        public async Task<bool> ConfirmBookingAsync(int bookingId, int tenantId, string modifiedBy)
        {
            return await UpdateBookingStatusAsync(bookingId, BookingStatus.Confirmed, tenantId, modifiedBy);
        }

        public async Task<bool> DeleteBookingAsync(int bookingId, int tenantId, string deletedBy)
        {
            return await _bookingRepository.DeleteAsync(bookingId, tenantId, deletedBy);
        }

        public async Task<bool> CheckAvailabilityAsync(int serviceId, int staffId, DateTime date, string time, int tenantId)
        {
            return await IsStaffAvailableAsync(staffId, date, time, tenantId);
        }

        public async Task<bool> IsResourceAvailableAsync(int resourceId, DateTime date, string time, int tenantId, int? excludeBookingId = null)
        {
            var startTimeSpan = TimeSpan.Parse(time);
            var endTimeSpan = startTimeSpan.Add(TimeSpan.FromMinutes(60)); // Assume 60-minute default
            return await _bookingRepository.IsResourceAvailableAsync(tenantId, resourceId, date, startTimeSpan, endTimeSpan);
        }

        public async Task<bool> IsStaffAvailableAsync(int staffId, DateTime date, string time, int tenantId, int? excludeBookingId = null)
        {
            var startTimeSpan = TimeSpan.Parse(time);
            var endTimeSpan = startTimeSpan.Add(TimeSpan.FromMinutes(60)); // Assume 60-minute default
            return await _bookingRepository.IsStaffAvailableAsync(tenantId, staffId, date, startTimeSpan, endTimeSpan);
        }

        private async Task ValidateBookingAsync(Booking booking)
        {
            // Validate client exists
            var client = await _clientRepository.GetByIdAsync(booking.ClientId, booking.TenantId);
            if (client == null)
                throw new ArgumentException("Client not found");

            // Validate time slot availability
            var startTimeSpan = TimeSpan.Parse(booking.StartTime);
            var endTimeSpan = TimeSpan.Parse(booking.EndTime);
            var isAvailable = await _bookingRepository.IsStaffAvailableAsync(
                booking.TenantId,
                booking.StaffId, 
                booking.BookingDate, 
                startTimeSpan, 
                endTimeSpan);

            if (!isAvailable)
                throw new InvalidOperationException("Time slot is not available");

            // Additional business rule validations can be added here
        }

        private string CalculateEndTime(string startTime, int durationMinutes)
        {
            if (TimeSpan.TryParse(startTime, out var start))
            {
                var end = start.Add(TimeSpan.FromMinutes(durationMinutes));
                return end.ToString(@"hh\:mm");
            }
            throw new ArgumentException("Invalid start time format");
        }
    }
}