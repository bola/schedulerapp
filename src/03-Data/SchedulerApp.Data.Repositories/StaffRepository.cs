using Dapper;
using WellnessSpa.Core.Entities.Staff;
using WellnessSpa.Data.Interfaces;
using WellnessSpa.Data.Repositories.Base;
using WellnessSpa.Data.Repositories.Infrastructure;

namespace WellnessSpa.Data.Repositories
{
    public class StaffRepository : BaseRepository<Staff>, IStaffRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public StaffRepository(IDbConnectionFactory connectionFactory)
            : base(connectionFactory.GetConnectionString(), "Staff")
        {
            _connectionFactory = connectionFactory;
        }

        protected override string GetIdPropertyName() => "StaffId";

        public async Task<IEnumerable<Staff>> GetAllAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Staff 
                WHERE TenantId = @TenantId AND Status > 0 AND IsActive = 1
                ORDER BY FirstName, LastName";

            return await connection.QueryAsync<Staff>(sql, new { TenantId = tenantId });
        }

        public async Task<IEnumerable<Staff>> GetActiveStaffAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Staff 
                WHERE TenantId = @TenantId AND Status > 0 AND IsActive = 1
                ORDER BY FirstName, LastName";

            return await connection.QueryAsync<Staff>(sql, new { TenantId = tenantId });
        }

        public async Task<IEnumerable<Staff>> GetStaffByServiceAsync(int serviceId, int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT s.* FROM Staff s
                INNER JOIN StaffServices ss ON s.StaffId = ss.StaffId
                WHERE ss.ServiceId = @ServiceId 
                    AND s.TenantId = @TenantId 
                    AND s.Status > 0 
                    AND s.IsActive = 1
                    AND ss.IsActive = 1
                ORDER BY s.FirstName, s.LastName";

            return await connection.QueryAsync<Staff>(sql, new { ServiceId = serviceId, TenantId = tenantId });
        }

        public async Task<Staff?> GetByEmailAsync(string email, int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Staff 
                WHERE Email = @Email AND TenantId = @TenantId AND Status > 0";

            return await connection.QuerySingleOrDefaultAsync<Staff>(sql, new { Email = email, TenantId = tenantId });
        }

        public async Task<bool> IsEmailExistsAsync(string email, int tenantId, int? excludeStaffId = null)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT COUNT(1) FROM Staff 
                WHERE Email = @Email 
                    AND TenantId = @TenantId 
                    AND Status > 0";

            if (excludeStaffId.HasValue)
            {
                sql += " AND StaffId != @ExcludeStaffId";
            }

            var count = await connection.QuerySingleAsync<int>(sql, new { 
                Email = email, 
                TenantId = tenantId, 
                ExcludeStaffId = excludeStaffId 
            });

            return count > 0;
        }

        public async Task<IEnumerable<Staff>> SearchAsync(string searchTerm, int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Staff 
                WHERE TenantId = @TenantId 
                    AND Status > 0 
                    AND (FirstName LIKE @SearchTerm 
                         OR LastName LIKE @SearchTerm 
                         OR Email LIKE @SearchTerm
                         OR Title LIKE @SearchTerm)
                ORDER BY FirstName, LastName";

            var searchPattern = $"%{searchTerm}%";
            return await connection.QueryAsync<Staff>(sql, new { TenantId = tenantId, SearchTerm = searchPattern });
        }

        public async Task<IEnumerable<Staff>> GetByServiceIdAsync(int tenantId, int serviceId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT s.* FROM Staff s
                INNER JOIN StaffServices ss ON s.StaffId = ss.StaffId
                WHERE ss.ServiceId = @ServiceId 
                    AND s.TenantId = @TenantId 
                    AND s.Status > 0 
                    AND s.IsActive = 1
                    AND ss.IsActive = 1
                ORDER BY s.FirstName, s.LastName";

            return await connection.QueryAsync<Staff>(sql, new { ServiceId = serviceId, TenantId = tenantId });
        }

        public async Task<IEnumerable<StaffAvailability>> GetStaffAvailabilityAsync(int tenantId, int staffId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM StaffAvailability 
                WHERE StaffId = @StaffId AND TenantId = @TenantId AND Status > 0
                ORDER BY DayOfWeek, StartTime";

            return await connection.QueryAsync<StaffAvailability>(sql, new { StaffId = staffId, TenantId = tenantId });
        }

        public async Task<bool> UpdateStaffAvailabilityAsync(StaffAvailability availability)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            // Check if record exists by StaffId, DayOfWeek, and TenantId
            var existingRecord = await connection.QueryFirstOrDefaultAsync<StaffAvailability>(@"
                SELECT * FROM StaffAvailability 
                WHERE StaffId = @StaffId AND DayOfWeek = @DayOfWeek AND TenantId = @TenantId",
                new { availability.StaffId, availability.DayOfWeek, availability.TenantId });

            if (existingRecord != null)
            {
                // UPDATE existing record
                var updateSql = @"
                    UPDATE StaffAvailability 
                    SET StartTime = @StartTime,
                        EndTime = @EndTime,
                        IsAvailable = @IsAvailable,
                        Notes = @Notes,
                        ModifiedOn = @ModifiedOn,
                        ModifiedBy = @ModifiedBy
                    WHERE StaffId = @StaffId AND DayOfWeek = @DayOfWeek AND TenantId = @TenantId";

                var rowsAffected = await connection.ExecuteAsync(updateSql, availability);
                return rowsAffected > 0;
            }
            else
            {
                // INSERT new record
                var insertSql = @"
                    INSERT INTO StaffAvailability (StaffId, TenantId, DayOfWeek, StartTime, EndTime, IsAvailable, Notes, CreatedOn, CreatedBy, ModifiedOn, ModifiedBy, Status)
                    VALUES (@StaffId, @TenantId, @DayOfWeek, @StartTime, @EndTime, @IsAvailable, @Notes, @CreatedOn, @CreatedBy, @ModifiedOn, @ModifiedBy, @Status)";

                var rowsAffected = await connection.ExecuteAsync(insertSql, availability);
                return rowsAffected > 0;
            }
        }

        public async Task<IEnumerable<Staff>> GetAvailableStaffAsync(int tenantId, DateTime date, TimeSpan startTime, TimeSpan endTime)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var dayOfWeek = (int)date.DayOfWeek;
            
            var sql = @"
                SELECT DISTINCT s.* FROM Staff s
                INNER JOIN StaffAvailability sa ON s.StaffId = sa.StaffId
                WHERE s.TenantId = @TenantId 
                    AND s.Status > 0 
                    AND s.IsActive = 1
                    AND sa.DayOfWeek = @DayOfWeek
                    AND sa.IsAvailable = 1
                    AND sa.StartTime <= @StartTime
                    AND sa.EndTime >= @EndTime
                    AND sa.Status > 0
                ORDER BY s.FirstName, s.LastName";

            return await connection.QueryAsync<Staff>(sql, new { 
                TenantId = tenantId, 
                DayOfWeek = dayOfWeek, 
                StartTime = startTime, 
                EndTime = endTime 
            });
        }

        public async Task<IEnumerable<StaffService>> GetStaffServicesAsync(int tenantId, int staffId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM StaffServices 
                WHERE StaffId = @StaffId AND TenantId = @TenantId AND IsActive = 1
                ORDER BY ServiceId";

            return await connection.QueryAsync<StaffService>(sql, new { StaffId = staffId, TenantId = tenantId });
        }

        public async Task<bool> AssignServiceToStaffAsync(int tenantId, int staffId, int serviceId, string assignedBy)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                INSERT INTO StaffServices 
                (TenantId, StaffId, ServiceId, IsActive, CreatedOn, CreatedBy, ModifiedOn, ModifiedBy)
                VALUES 
                (@TenantId, @StaffId, @ServiceId, 1, @CreatedOn, @CreatedBy, @ModifiedOn, @ModifiedBy)";

            var now = DateTime.UtcNow;
            var rowsAffected = await connection.ExecuteAsync(sql, new { 
                TenantId = tenantId,
                StaffId = staffId,
                ServiceId = serviceId,
                CreatedOn = now,
                CreatedBy = assignedBy,
                ModifiedOn = now,
                ModifiedBy = assignedBy
            });

            return rowsAffected > 0;
        }

        public async Task<bool> RemoveServiceFromStaffAsync(int tenantId, int staffId, int serviceId, string removedBy)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                UPDATE StaffServices 
                SET IsActive = 0, ModifiedOn = @ModifiedOn, ModifiedBy = @ModifiedBy
                WHERE TenantId = @TenantId AND StaffId = @StaffId AND ServiceId = @ServiceId";

            var rowsAffected = await connection.ExecuteAsync(sql, new { 
                TenantId = tenantId,
                StaffId = staffId,
                ServiceId = serviceId,
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = removedBy
            });

            return rowsAffected > 0;
        }

        public async Task<Staff?> GetByUserIdAsync(int tenantId, int userId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Staff 
                WHERE UserId = @UserId AND TenantId = @TenantId AND Status > 0";

            return await connection.QuerySingleOrDefaultAsync<Staff>(sql, new { UserId = userId, TenantId = tenantId });
        }
    }
}