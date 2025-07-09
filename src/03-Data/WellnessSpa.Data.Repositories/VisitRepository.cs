using Dapper;
using WellnessSpa.Core.Entities.Bookings;
using WellnessSpa.Data.Interfaces;
using WellnessSpa.Data.Repositories.Base;
using WellnessSpa.Data.Repositories.Infrastructure;

namespace WellnessSpa.Data.Repositories
{
    public class VisitRepository : BaseRepository<Visit>, IVisitRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public VisitRepository(IDbConnectionFactory connectionFactory)
            : base(connectionFactory.GetConnectionString(), "Visits")
        {
            _connectionFactory = connectionFactory;
        }

        protected override string GetIdPropertyName() => "VisitId";

        public async Task<IEnumerable<Visit>> GetAllAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT v.*, 
                       c.FirstName + ' ' + c.LastName as ClientName,
                       c.Email as ClientEmail,
                       c.Phone as ClientPhone
                FROM Visits v
                INNER JOIN Clients c ON v.ClientId = c.ClientId
                WHERE v.TenantId = @TenantId AND v.Status > 0
                ORDER BY v.StartTime DESC";

            return await connection.QueryAsync<Visit>(sql, new { TenantId = tenantId });
        }

        public async Task<IEnumerable<Visit>> GetByClientIdAsync(int tenantId, int clientId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT v.*, 
                       c.FirstName + ' ' + c.LastName as ClientName,
                       c.Email as ClientEmail
                FROM Visits v
                INNER JOIN Clients c ON v.ClientId = c.ClientId
                WHERE v.ClientId = @ClientId 
                    AND v.TenantId = @TenantId 
                    AND v.Status > 0
                ORDER BY v.StartTime DESC";

            return await connection.QueryAsync<Visit>(sql, new { ClientId = clientId, TenantId = tenantId });
        }

        public async Task<IEnumerable<Visit>> GetByStaffIdAsync(int tenantId, int staffId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT v.*, 
                       c.FirstName + ' ' + c.LastName as ClientName,
                       c.Email as ClientEmail
                FROM Visits v
                INNER JOIN Clients c ON v.ClientId = c.ClientId
                WHERE v.StaffId = @StaffId 
                    AND v.TenantId = @TenantId 
                    AND v.Status > 0
                ORDER BY v.StartTime DESC";

            return await connection.QueryAsync<Visit>(sql, new { StaffId = staffId, TenantId = tenantId });
        }

        public async Task<IEnumerable<Visit>> GetByDateRangeAsync(int tenantId, DateTime startDate, DateTime endDate)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT v.*, 
                       c.FirstName + ' ' + c.LastName as ClientName,
                       c.Email as ClientEmail
                FROM Visits v
                INNER JOIN Clients c ON v.ClientId = c.ClientId
                WHERE v.StartTime BETWEEN @StartDate AND @EndDate
                    AND v.TenantId = @TenantId 
                    AND v.Status > 0
                ORDER BY v.StartTime DESC";

            return await connection.QueryAsync<Visit>(sql, new { 
                StartDate = startDate, 
                EndDate = endDate, 
                TenantId = tenantId 
            });
        }

        public async Task<IEnumerable<Visit>> GetByStatusAsync(int tenantId, int status)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT v.*, 
                       c.FirstName + ' ' + c.LastName as ClientName,
                       c.Email as ClientEmail
                FROM Visits v
                INNER JOIN Clients c ON v.ClientId = c.ClientId
                WHERE v.VisitStatus = @VisitStatus
                    AND v.TenantId = @TenantId 
                    AND v.Status > 0
                ORDER BY v.StartTime DESC";

            return await connection.QueryAsync<Visit>(sql, new { VisitStatus = status, TenantId = tenantId });
        }

        public async Task<IEnumerable<Visit>> GetTodaysVisitsAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT v.*, 
                       c.FirstName + ' ' + c.LastName as ClientName,
                       c.Email as ClientEmail,
                       c.Phone as ClientPhone
                FROM Visits v
                INNER JOIN Clients c ON v.ClientId = c.ClientId
                WHERE CAST(v.StartTime AS DATE) = CAST(GETUTCDATE() AS DATE)
                    AND v.TenantId = @TenantId 
                    AND v.Status > 0
                ORDER BY v.StartTime";

            return await connection.QueryAsync<Visit>(sql, new { TenantId = tenantId });
        }

        public async Task<IEnumerable<Visit>> GetUpcomingVisitsAsync(int tenantId, int days = 7)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT v.*, 
                       c.FirstName + ' ' + c.LastName as ClientName,
                       c.Email as ClientEmail,
                       c.Phone as ClientPhone
                FROM Visits v
                INNER JOIN Clients c ON v.ClientId = c.ClientId
                WHERE v.StartTime BETWEEN GETUTCDATE() AND DATEADD(day, @Days, GETUTCDATE())
                    AND v.TenantId = @TenantId 
                    AND v.Status > 0
                    AND v.VisitStatus IN (0, 1) -- Scheduled or InProgress
                ORDER BY v.StartTime";

            return await connection.QueryAsync<Visit>(sql, new { TenantId = tenantId, Days = days });
        }

        public async Task<IEnumerable<Visit>> GetActiveVisitsAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT v.*, 
                       c.FirstName + ' ' + c.LastName as ClientName,
                       c.Email as ClientEmail,
                       c.Phone as ClientPhone
                FROM Visits v
                INNER JOIN Clients c ON v.ClientId = c.ClientId
                WHERE v.TenantId = @TenantId 
                    AND v.Status > 0
                    AND v.VisitStatus IN (0, 1) -- Scheduled or InProgress
                ORDER BY v.StartTime";

            return await connection.QueryAsync<Visit>(sql, new { TenantId = tenantId });
        }

        public async Task<Visit?> GetByBookingIdAsync(int tenantId, int bookingId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT v.*, 
                       c.FirstName + ' ' + c.LastName as ClientName,
                       c.Email as ClientEmail
                FROM Visits v
                INNER JOIN Clients c ON v.ClientId = c.ClientId
                WHERE v.BookingId = @BookingId 
                    AND v.TenantId = @TenantId 
                    AND v.Status > 0";

            return await connection.QuerySingleOrDefaultAsync<Visit>(sql, new { BookingId = bookingId, TenantId = tenantId });
        }

        public async Task<bool> CheckInAsync(int visitId, int tenantId, string modifiedBy)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                UPDATE Visits 
                SET CheckInTime = GETUTCDATE(),
                    VisitStatus = 1, -- InProgress
                    ModifiedOn = GETUTCDATE(),
                    ModifiedBy = @ModifiedBy
                WHERE VisitId = @VisitId 
                    AND TenantId = @TenantId
                    AND Status > 0";

            var rowsAffected = await connection.ExecuteAsync(sql, new { 
                VisitId = visitId, 
                TenantId = tenantId,
                ModifiedBy = modifiedBy
            });

            return rowsAffected > 0;
        }

        public async Task<bool> CheckOutAsync(int visitId, int tenantId, string modifiedBy)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                UPDATE Visits 
                SET CheckOutTime = GETUTCDATE(),
                    VisitStatus = 2, -- Completed
                    ModifiedOn = GETUTCDATE(),
                    ModifiedBy = @ModifiedBy
                WHERE VisitId = @VisitId 
                    AND TenantId = @TenantId
                    AND Status > 0";

            var rowsAffected = await connection.ExecuteAsync(sql, new { 
                VisitId = visitId, 
                TenantId = tenantId,
                ModifiedBy = modifiedBy
            });

            return rowsAffected > 0;
        }

        public async Task<bool> UpdateVisitStatusAsync(int visitId, int visitStatus, int tenantId, string modifiedBy)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                UPDATE Visits 
                SET VisitStatus = @VisitStatus,
                    ModifiedOn = GETUTCDATE(),
                    ModifiedBy = @ModifiedBy
                WHERE VisitId = @VisitId 
                    AND TenantId = @TenantId
                    AND Status > 0";

            var rowsAffected = await connection.ExecuteAsync(sql, new { 
                VisitId = visitId, 
                VisitStatus = visitStatus,
                TenantId = tenantId,
                ModifiedBy = modifiedBy
            });

            return rowsAffected > 0;
        }

        public async Task<IEnumerable<VisitNote>> GetVisitNotesAsync(int tenantId, int visitId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT vn.*, 
                       s.FirstName + ' ' + s.LastName as StaffName
                FROM VisitNotes vn
                INNER JOIN Staff s ON vn.StaffId = s.StaffId
                INNER JOIN Visits v ON vn.VisitId = v.VisitId
                WHERE vn.VisitId = @VisitId 
                    AND v.TenantId = @TenantId 
                    AND vn.Status > 0
                ORDER BY vn.CreatedOn DESC";

            return await connection.QueryAsync<VisitNote>(sql, new { VisitId = visitId, TenantId = tenantId });
        }

        public async Task<VisitNote> AddVisitNoteAsync(VisitNote visitNote)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                INSERT INTO VisitNotes 
                (VisitId, StaffId, NoteType, Note, Status, CreatedOn, CreatedBy, ModifiedOn, ModifiedBy)
                OUTPUT INSERTED.*
                VALUES 
                (@VisitId, @StaffId, @NoteType, @Note, @Status, @CreatedOn, @CreatedBy, @ModifiedOn, @ModifiedBy)";

            return await connection.QuerySingleAsync<VisitNote>(sql, visitNote);
        }

        public async Task<IEnumerable<VisitService>> GetVisitServicesAsync(int tenantId, int visitId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT vs.*, 
                       s.Name as ServiceName,
                       s.Description as ServiceDescription
                FROM VisitServices vs
                INNER JOIN Services s ON vs.ServiceId = s.ServiceId
                INNER JOIN Visits v ON vs.VisitId = v.VisitId
                WHERE vs.VisitId = @VisitId 
                    AND v.TenantId = @TenantId 
                    AND vs.Status > 0
                ORDER BY vs.CreatedOn";

            return await connection.QueryAsync<VisitService>(sql, new { VisitId = visitId, TenantId = tenantId });
        }

        // Additional methods needed by VisitService
        public async Task<IEnumerable<Visit>> GetByDateAsync(int tenantId, DateTime date)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT v.*, 
                       c.FirstName + ' ' + c.LastName as ClientName,
                       c.Email as ClientEmail,
                       c.Phone as ClientPhone
                FROM Visits v
                INNER JOIN Clients c ON v.ClientId = c.ClientId
                WHERE CAST(v.ScheduledDate AS DATE) = CAST(@Date AS DATE)
                    AND v.TenantId = @TenantId 
                    AND v.Status > 0
                ORDER BY v.ScheduledStartTime";

            return await connection.QueryAsync<Visit>(sql, new { Date = date, TenantId = tenantId });
        }

        public async Task<IEnumerable<Visit>> GetByStatusAsync(int tenantId, WellnessSpa.Core.Entities.Enums.VisitStatus status)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT v.*, 
                       c.FirstName + ' ' + c.LastName as ClientName,
                       c.Email as ClientEmail
                FROM Visits v
                INNER JOIN Clients c ON v.ClientId = c.ClientId
                WHERE v.VisitStatus = @VisitStatus
                    AND v.TenantId = @TenantId 
                    AND v.Status > 0
                ORDER BY v.ScheduledDate DESC";

            return await connection.QueryAsync<Visit>(sql, new { VisitStatus = (int)status, TenantId = tenantId });
        }

        public async Task<IEnumerable<VisitNote>> GetVisitNotesAsync(int visitId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM VisitNotes
                WHERE VisitId = @VisitId 
                    AND Status > 0
                ORDER BY CreatedOn DESC";

            return await connection.QueryAsync<VisitNote>(sql, new { VisitId = visitId });
        }

    }
}