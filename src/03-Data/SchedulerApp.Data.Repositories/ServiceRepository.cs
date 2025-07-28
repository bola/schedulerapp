using Dapper;
using WellnessSpa.Core.Entities.Services;
using WellnessSpa.Data.Interfaces;
using WellnessSpa.Data.Repositories.Base;
using WellnessSpa.Data.Repositories.Infrastructure;

namespace WellnessSpa.Data.Repositories
{
    public class ServiceRepository : BaseRepository<Service>, IServiceRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public ServiceRepository(IDbConnectionFactory connectionFactory)
            : base(connectionFactory.GetConnectionString(), "Services")
        {
            _connectionFactory = connectionFactory;
        }

        protected override string GetIdPropertyName() => "ServiceId";

        public async Task<IEnumerable<Service>> GetAllAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT s.*, sc.Name as CategoryName 
                FROM Services s
                LEFT JOIN ServiceCategories sc ON s.ServiceCategoryId = sc.ServiceCategoryId
                WHERE s.TenantId = @TenantId AND s.Status > 0 AND s.IsActive = 1
                ORDER BY sc.Name, s.Name";

            return await connection.QueryAsync<Service>(sql, new { TenantId = tenantId });
        }

        public async Task<IEnumerable<Service>> GetByCategoryAsync(int categoryId, int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Services 
                WHERE ServiceCategoryId = @CategoryId 
                    AND TenantId = @TenantId 
                    AND Status > 0 
                    AND IsActive = 1
                ORDER BY Name";

            return await connection.QueryAsync<Service>(sql, new { CategoryId = categoryId, TenantId = tenantId });
        }

        public async Task<IEnumerable<Service>> GetActiveServicesAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Services 
                WHERE TenantId = @TenantId AND Status > 0 AND IsActive = 1
                ORDER BY Name";

            return await connection.QueryAsync<Service>(sql, new { TenantId = tenantId });
        }

        public async Task<IEnumerable<Service>> GetServicesByStaffAsync(int staffId, int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT s.* FROM Services s
                INNER JOIN StaffServices ss ON s.ServiceId = ss.ServiceId
                WHERE ss.StaffId = @StaffId 
                    AND s.TenantId = @TenantId 
                    AND s.Status > 0 
                    AND s.IsActive = 1
                    AND ss.IsActive = 1
                ORDER BY s.Name";

            return await connection.QueryAsync<Service>(sql, new { StaffId = staffId, TenantId = tenantId });
        }

        public async Task<IEnumerable<Service>> SearchAsync(string searchTerm, int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Services 
                WHERE TenantId = @TenantId 
                    AND Status > 0 
                    AND IsActive = 1
                    AND (Name LIKE @SearchTerm OR Description LIKE @SearchTerm)
                ORDER BY Name";

            var searchPattern = $"%{searchTerm}%";
            return await connection.QueryAsync<Service>(sql, new { TenantId = tenantId, SearchTerm = searchPattern });
        }

        public async Task<IEnumerable<Service>> GetServicesByPriceRangeAsync(decimal minPrice, decimal maxPrice, int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Services 
                WHERE TenantId = @TenantId 
                    AND Status > 0 
                    AND IsActive = 1
                    AND Price BETWEEN @MinPrice AND @MaxPrice
                ORDER BY Price, Name";

            return await connection.QueryAsync<Service>(sql, new { 
                TenantId = tenantId, 
                MinPrice = minPrice, 
                MaxPrice = maxPrice 
            });
        }

        public async Task<IEnumerable<Service>> GetServicesByDurationAsync(int minDuration, int maxDuration, int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Services 
                WHERE TenantId = @TenantId 
                    AND Status > 0 
                    AND IsActive = 1
                    AND Duration BETWEEN @MinDuration AND @MaxDuration
                ORDER BY Duration, Name";

            return await connection.QueryAsync<Service>(sql, new { 
                TenantId = tenantId, 
                MinDuration = minDuration, 
                MaxDuration = maxDuration 
            });
        }

        public async Task<IEnumerable<Service>> GetByCategoryIdAsync(int tenantId, int categoryId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Services 
                WHERE ServiceCategoryId = @CategoryId 
                    AND TenantId = @TenantId 
                    AND Status > 0 
                    AND IsActive = 1
                ORDER BY Name";

            return await connection.QueryAsync<Service>(sql, new { CategoryId = categoryId, TenantId = tenantId });
        }

        public async Task<IEnumerable<Service>> GetByStaffIdAsync(int tenantId, int staffId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT s.* FROM Services s
                INNER JOIN StaffServices ss ON s.ServiceId = ss.ServiceId
                WHERE ss.StaffId = @StaffId 
                    AND s.TenantId = @TenantId 
                    AND s.Status > 0 
                    AND s.IsActive = 1
                    AND ss.IsActive = 1
                ORDER BY s.Name";

            return await connection.QueryAsync<Service>(sql, new { StaffId = staffId, TenantId = tenantId });
        }

        public async Task<IEnumerable<Service>> GetByResourceIdAsync(int tenantId, int resourceId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT s.* FROM Services s
                INNER JOIN ServiceResources sr ON s.ServiceId = sr.ServiceId
                WHERE sr.ResourceId = @ResourceId 
                    AND s.TenantId = @TenantId 
                    AND s.Status > 0 
                    AND s.IsActive = 1
                    AND sr.Status > 0
                ORDER BY s.Name";

            return await connection.QueryAsync<Service>(sql, new { ResourceId = resourceId, TenantId = tenantId });
        }

        public async Task<IEnumerable<Service>> SearchServicesAsync(int tenantId, string searchTerm)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Services 
                WHERE TenantId = @TenantId 
                    AND Status > 0 
                    AND IsActive = 1
                    AND (Name LIKE @SearchTerm OR Description LIKE @SearchTerm)
                ORDER BY Name";

            var searchPattern = $"%{searchTerm}%";
            return await connection.QueryAsync<Service>(sql, new { TenantId = tenantId, SearchTerm = searchPattern });
        }

        public async Task<IEnumerable<ServiceResource>> GetServiceResourcesAsync(int tenantId, int serviceId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT sr.*, r.Name as ResourceName, r.Type as ResourceType
                FROM ServiceResources sr
                INNER JOIN Resources r ON sr.ResourceId = r.ResourceId
                WHERE sr.ServiceId = @ServiceId 
                    AND r.TenantId = @TenantId 
                    AND sr.Status > 0
                    AND r.Status > 0
                    AND r.IsActive = 1
                ORDER BY sr.IsRequired DESC, r.Name";

            return await connection.QueryAsync<ServiceResource>(sql, new { ServiceId = serviceId, TenantId = tenantId });
        }

        public async Task<bool> AssignResourceToServiceAsync(int tenantId, int serviceId, int resourceId, string assignedBy)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            // Check if assignment already exists
            var existsSql = @"
                SELECT COUNT(*) FROM ServiceResources 
                WHERE ServiceId = @ServiceId AND ResourceId = @ResourceId AND Status > 0";

            var existingCount = await connection.QuerySingleAsync<int>(existsSql, new { ServiceId = serviceId, ResourceId = resourceId });
            
            if (existingCount > 0)
            {
                return false; // Already assigned
            }

            var sql = @"
                INSERT INTO ServiceResources (ServiceId, ResourceId, IsRequired, IsPreferred, Status, CreatedOn, CreatedBy, ModifiedOn, ModifiedBy)
                VALUES (@ServiceId, @ResourceId, 1, 0, 1, @CreatedOn, @CreatedBy, @ModifiedOn, @ModifiedBy)";

            var now = DateTime.UtcNow;
            var rowsAffected = await connection.ExecuteAsync(sql, new 
            { 
                ServiceId = serviceId, 
                ResourceId = resourceId,
                CreatedOn = now,
                CreatedBy = assignedBy,
                ModifiedOn = now,
                ModifiedBy = assignedBy
            });

            return rowsAffected > 0;
        }

        public async Task<bool> RemoveResourceFromServiceAsync(int tenantId, int serviceId, int resourceId, string removedBy)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                UPDATE ServiceResources 
                SET Status = 0, ModifiedOn = @ModifiedOn, ModifiedBy = @ModifiedBy
                WHERE ServiceId = @ServiceId AND ResourceId = @ResourceId AND Status > 0";

            var rowsAffected = await connection.ExecuteAsync(sql, new 
            { 
                ServiceId = serviceId, 
                ResourceId = resourceId,
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = removedBy
            });

            return rowsAffected > 0;
        }

        public async Task<IEnumerable<Resource>> GetAvailableResourcesAsync(int tenantId, int serviceId, DateTime date, TimeSpan startTime, TimeSpan endTime)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT DISTINCT r.*
                FROM Resources r
                INNER JOIN ServiceResources sr ON r.ResourceId = sr.ResourceId
                WHERE sr.ServiceId = @ServiceId
                    AND r.TenantId = @TenantId
                    AND r.Status > 0
                    AND r.IsActive = 1
                    AND sr.Status > 0
                    AND r.ResourceId NOT IN (
                        SELECT DISTINCT b.ResourceId
                        FROM Bookings b
                        WHERE b.ResourceId IS NOT NULL
                            AND b.BookingDate = @Date
                            AND b.TenantId = @TenantId
                            AND b.Status > 0
                            AND b.BookingStatus IN (1, 2) -- Scheduled or Confirmed
                            AND (
                                (b.StartTime < @EndTime AND b.EndTime > @StartTime)
                            )
                    )
                ORDER BY r.Name";

            return await connection.QueryAsync<Resource>(sql, new 
            { 
                ServiceId = serviceId,
                TenantId = tenantId,
                Date = date.Date,
                StartTime = startTime.ToString(),
                EndTime = endTime.ToString()
            });
        }
    }
}