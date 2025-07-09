using Dapper;
using WellnessSpa.Core.Entities.Services;
using WellnessSpa.Data.Interfaces;
using WellnessSpa.Data.Repositories.Base;
using WellnessSpa.Data.Repositories.Infrastructure;

namespace WellnessSpa.Data.Repositories
{
    public class ResourceRepository : BaseRepository<Resource>, IResourceRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public ResourceRepository(IDbConnectionFactory connectionFactory) : base(connectionFactory.GetConnectionString(), "Resources")
        {
            _connectionFactory = connectionFactory;
        }

        protected override string GetIdPropertyName() => "ResourceId";

        public async Task<IEnumerable<Resource>> GetAllAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            var sql = @"
                SELECT * FROM Resources 
                WHERE TenantId = @TenantId AND Status = 1
                ORDER BY Name";
            
            return await connection.QueryAsync<Resource>(sql, new { TenantId = tenantId });
        }

        public async Task<Resource?> GetByNameAsync(int tenantId, string name)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            var sql = @"
                SELECT * FROM Resources 
                WHERE TenantId = @TenantId AND Name = @Name AND Status = 1";
            
            return await connection.QueryFirstOrDefaultAsync<Resource>(sql, new { TenantId = tenantId, Name = name });
        }

        public async Task<IEnumerable<Resource>> GetActiveResourcesAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            var sql = @"
                SELECT * FROM Resources 
                WHERE TenantId = @TenantId AND IsActive = 1 AND Status = 1
                ORDER BY Name";
            
            return await connection.QueryAsync<Resource>(sql, new { TenantId = tenantId });
        }

        public async Task<IEnumerable<Resource>> GetByServiceTypeAsync(int tenantId, string serviceType)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            var sql = @"
                SELECT r.* FROM Resources r
                INNER JOIN ServiceResources sr ON r.ResourceId = sr.ResourceId
                INNER JOIN Services s ON sr.ServiceId = s.ServiceId
                WHERE r.TenantId = @TenantId AND s.ServiceType = @ServiceType 
                AND r.IsActive = 1 AND r.Status = 1
                ORDER BY r.Name";
            
            return await connection.QueryAsync<Resource>(sql, new { TenantId = tenantId, ServiceType = serviceType });
        }

        public async Task<IEnumerable<ResourceAvailability>> GetResourceScheduleAsync(int resourceId, DateTime date)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            var sql = @"
                SELECT * FROM ResourceAvailability 
                WHERE ResourceId = @ResourceId AND Date = @Date 
                AND Status = 1
                ORDER BY StartTime";
            
            return await connection.QueryAsync<ResourceAvailability>(sql, new { ResourceId = resourceId, Date = date.Date });
        }

        public async Task<IEnumerable<ResourceAvailability>> GetMaintenanceBlocksAsync(int resourceId, DateTime date)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            var sql = @"
                SELECT * FROM ResourceAvailability 
                WHERE ResourceId = @ResourceId AND Date = @Date 
                AND IsBlocked = 1 AND Status = 1
                ORDER BY StartTime";
            
            return await connection.QueryAsync<ResourceAvailability>(sql, new { ResourceId = resourceId, Date = date.Date });
        }

        public async Task<bool> AddMaintenanceBlockAsync(ResourceAvailability maintenanceBlock)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            var sql = @"
                INSERT INTO ResourceAvailability 
                (ResourceId, Date, StartTime, EndTime, IsBlocked, BlockReason, CreatedOn, CreatedBy, ModifiedOn, ModifiedBy, Status)
                VALUES 
                (@ResourceId, @Date, @StartTime, @EndTime, @IsBlocked, @BlockReason, @CreatedOn, @CreatedBy, @ModifiedOn, @ModifiedBy, @Status)";
            
            var result = await connection.ExecuteAsync(sql, maintenanceBlock);
            return result > 0;
        }

        public async Task<bool> RemoveMaintenanceBlockAsync(int blockId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            var sql = @"
                UPDATE ResourceAvailability 
                SET Status = 0, ModifiedOn = @ModifiedOn 
                WHERE AvailabilityId = @BlockId";
            
            var result = await connection.ExecuteAsync(sql, new { BlockId = blockId, ModifiedOn = DateTime.UtcNow });
            return result > 0;
        }
    }
}