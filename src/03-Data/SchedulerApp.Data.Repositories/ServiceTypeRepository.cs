using Dapper;
using WellnessSpa.Core.Entities.Services;
using WellnessSpa.Data.Interfaces;
using WellnessSpa.Data.Repositories.Base;
using WellnessSpa.Data.Repositories.Infrastructure;

namespace WellnessSpa.Data.Repositories
{
    public class ServiceTypeRepository : BaseRepository<ServiceType>, IServiceTypeRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public ServiceTypeRepository(IDbConnectionFactory connectionFactory)
            : base(connectionFactory.GetConnectionString(), "ServiceTypes")
        {
            _connectionFactory = connectionFactory;
        }

        protected override string GetIdPropertyName() => "ServiceTypeId";

        public async Task<IEnumerable<ServiceType>> GetActiveAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT 
                    ServiceTypeId,
                    TenantId,
                    Name,
                    Description,
                    DisplayOrder,
                    IsActive,
                    Status,
                    CreatedOn,
                    CreatedBy,
                    ModifiedOn,
                    ModifiedBy
                FROM ServiceTypes 
                WHERE TenantId = @TenantId AND Status > 0 AND IsActive = 1
                ORDER BY DisplayOrder, Name";

            var result = await connection.QueryAsync<ServiceType>(sql, new { TenantId = tenantId });
            return result;
        }

        public async Task<IEnumerable<ServiceType>> GetAllAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM ServiceTypes 
                WHERE TenantId = @TenantId AND Status > 0
                ORDER BY DisplayOrder, Name";

            return await connection.QueryAsync<ServiceType>(sql, new { TenantId = tenantId });
        }

        public async Task<IEnumerable<ServiceType>> GetByTenantIdAsync(int tenantId)
        {
            return await GetAllAsync(tenantId);
        }

        public async Task<ServiceType?> GetByNameAsync(int tenantId, string name)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM ServiceTypes 
                WHERE TenantId = @TenantId AND Name = @Name AND Status > 0";

            return await connection.QueryFirstOrDefaultAsync<ServiceType>(sql, new { TenantId = tenantId, Name = name });
        }

        public async Task<bool> ExistsAsync(int tenantId, string name)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT COUNT(*) FROM ServiceTypes 
                WHERE TenantId = @TenantId AND Name = @Name AND Status > 0";

            var count = await connection.QuerySingleAsync<int>(sql, new { TenantId = tenantId, Name = name });
            return count > 0;
        }

        public async Task<bool> ExistsAsync(int tenantId, string name, int excludeId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT COUNT(*) FROM ServiceTypes 
                WHERE TenantId = @TenantId AND Name = @Name AND ServiceTypeId != @ExcludeId AND Status > 0";

            var count = await connection.QuerySingleAsync<int>(sql, new { TenantId = tenantId, Name = name, ExcludeId = excludeId });
            return count > 0;
        }
    }
}