using Dapper;
using WellnessSpa.Core.Entities.Bookings;
using WellnessSpa.Data.Interfaces;
using WellnessSpa.Data.Repositories.Base;
using WellnessSpa.Data.Repositories.Infrastructure;

namespace WellnessSpa.Data.Repositories
{
    public class BookingRepository : BaseRepository<Booking>, IBookingRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public BookingRepository(IDbConnectionFactory connectionFactory)
            : base(connectionFactory.GetConnectionString(), "Bookings")
        {
            _connectionFactory = connectionFactory;
        }

        protected override string GetIdPropertyName() => "BookingId";

        public async Task<IEnumerable<Booking>> GetAllAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT b.*, 
                       c.FirstName + ' ' + c.LastName as ClientName,
                       s.FirstName + ' ' + s.LastName as StaffName,
                       sv.Name as ServiceName
                FROM Bookings b
                INNER JOIN Clients c ON b.ClientId = c.ClientId
                INNER JOIN Staff s ON b.StaffId = s.StaffId
                INNER JOIN Services sv ON b.ServiceId = sv.ServiceId
                WHERE b.TenantId = @TenantId AND b.Status > 0
                ORDER BY b.BookingDate DESC, b.StartTime DESC";

            return await connection.QueryAsync<Booking>(sql, new { TenantId = tenantId });
        }

        public async Task<IEnumerable<Booking>> GetBookingsByDateAsync(DateTime date, int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Bookings 
                WHERE BookingDate = @Date AND TenantId = @TenantId AND Status > 0
                ORDER BY StartTime";

            return await connection.QueryAsync<Booking>(sql, new { Date = date.Date, TenantId = tenantId });
        }

        public async Task<IEnumerable<Booking>> GetBookingsByClientAsync(int clientId, int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Bookings 
                WHERE ClientId = @ClientId AND TenantId = @TenantId AND Status > 0
                ORDER BY BookingDate DESC, StartTime DESC";

            return await connection.QueryAsync<Booking>(sql, new { ClientId = clientId, TenantId = tenantId });
        }

        public async Task<IEnumerable<Booking>> GetBookingsByStaffAsync(int staffId, DateTime date, int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Bookings 
                WHERE StaffId = @StaffId AND BookingDate = @Date AND TenantId = @TenantId AND Status > 0
                ORDER BY StartTime";

            return await connection.QueryAsync<Booking>(sql, new { StaffId = staffId, Date = date.Date, TenantId = tenantId });
        }

        public async Task<bool> IsTimeSlotAvailableAsync(int? staffId, int? resourceId, DateTime date, string startTime, string endTime, int tenantId, int? excludeBookingId = null)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT COUNT(*) FROM Bookings 
                WHERE BookingDate = @Date 
                AND TenantId = @TenantId 
                AND Status > 0
                AND BookingStatus IN (1, 2) -- Scheduled or Confirmed
                AND (
                    (@StaffId IS NOT NULL AND StaffId = @StaffId) OR
                    (@ResourceId IS NOT NULL AND ResourceId = @ResourceId)
                )
                AND (
                    (StartTime < @EndTime AND EndTime > @StartTime)
                )
                AND (@ExcludeBookingId IS NULL OR BookingId != @ExcludeBookingId)";

            var count = await connection.QuerySingleAsync<int>(sql, new 
            { 
                Date = date.Date, 
                TenantId = tenantId, 
                StaffId = staffId,
                ResourceId = resourceId,
                StartTime = startTime,
                EndTime = endTime,
                ExcludeBookingId = excludeBookingId 
            });

            return count == 0;
        }

        public async Task<IEnumerable<Booking>> GetBookingsByDateRangeAsync(DateTime startDate, DateTime endDate, int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Bookings 
                WHERE BookingDate >= @StartDate 
                AND BookingDate <= @EndDate 
                AND TenantId = @TenantId 
                AND Status > 0
                ORDER BY BookingDate, StartTime";

            return await connection.QueryAsync<Booking>(sql, new 
            { 
                StartDate = startDate.Date, 
                EndDate = endDate.Date, 
                TenantId = tenantId 
            });
        }

        public async Task<IEnumerable<Booking>> GetByDateRangeAsync(int tenantId, DateTime startDate, DateTime endDate)
        {
            return await GetBookingsByDateRangeAsync(startDate, endDate, tenantId);
        }

        public async Task<IEnumerable<Booking>> GetByStaffIdAsync(int tenantId, int staffId, DateTime date)
        {
            return await GetBookingsByStaffAsync(staffId, date, tenantId);
        }

        public async Task<IEnumerable<Booking>> GetByClientIdAsync(int tenantId, int clientId)
        {
            return await GetBookingsByClientAsync(clientId, tenantId);
        }

        public async Task<IEnumerable<Booking>> GetByResourceIdAsync(int tenantId, int resourceId, DateTime date)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Bookings 
                WHERE ResourceId = @ResourceId AND BookingDate = @Date AND TenantId = @TenantId AND Status > 0
                ORDER BY StartTime";

            return await connection.QueryAsync<Booking>(sql, new { ResourceId = resourceId, Date = date.Date, TenantId = tenantId });
        }

        public async Task<bool> IsResourceAvailableAsync(int tenantId, int resourceId, DateTime date, TimeSpan startTime, TimeSpan endTime)
        {
            return await IsTimeSlotAvailableAsync(null, resourceId, date, startTime.ToString(), endTime.ToString(), tenantId);
        }

        public async Task<bool> IsStaffAvailableAsync(int tenantId, int staffId, DateTime date, TimeSpan startTime, TimeSpan endTime)
        {
            return await IsTimeSlotAvailableAsync(staffId, null, date, startTime.ToString(), endTime.ToString(), tenantId);
        }

        public async Task<IEnumerable<Booking>> GetTodaysBookingsAsync(int tenantId)
        {
            return await GetBookingsByDateAsync(DateTime.Today, tenantId);
        }

        public async Task<IEnumerable<Booking>> GetUpcomingBookingsAsync(int tenantId, int days = 7)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Bookings 
                WHERE BookingDate >= @StartDate 
                AND BookingDate <= @EndDate 
                AND TenantId = @TenantId 
                AND Status > 0
                AND BookingStatus IN (1, 2) -- Scheduled or Confirmed
                ORDER BY BookingDate, StartTime";

            var startDate = DateTime.Today;
            var endDate = DateTime.Today.AddDays(days);

            return await connection.QueryAsync<Booking>(sql, new 
            { 
                StartDate = startDate, 
                EndDate = endDate, 
                TenantId = tenantId 
            });
        }

        public async Task<IEnumerable<Booking>> GetBookingsByStatusAsync(int tenantId, int status)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Bookings 
                WHERE BookingStatus = @Status AND TenantId = @TenantId AND Status > 0
                ORDER BY BookingDate DESC, StartTime DESC";

            return await connection.QueryAsync<Booking>(sql, new { Status = status, TenantId = tenantId });
        }

    }
}