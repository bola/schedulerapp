using Dapper;
using WellnessSpa.Core.Entities.Business;
using WellnessSpa.Data.Interfaces;
using WellnessSpa.Data.Repositories.Base;
using WellnessSpa.Data.Repositories.Infrastructure;

namespace WellnessSpa.Data.Repositories
{
    public class ServiceCategoryRepository : BaseRepository<ServiceCategory>, IServiceCategoryRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public ServiceCategoryRepository(IDbConnectionFactory connectionFactory)
            : base(connectionFactory.GetConnectionString(), "ServiceCategories")
        {
            _connectionFactory = connectionFactory;
        }

        protected override string GetIdPropertyName() => "ServiceCategoryId";

        public async Task<IEnumerable<ServiceCategory>> GetActiveAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT 
                    ServiceCategoryId,
                    TenantId,
                    Name,
                    Description,
                    ISNULL(ImageUrl, '') as ImageUrl,
                    DisplayOrder,
                    IsActive,
                    Status,
                    CreatedOn,
                    CreatedBy,
                    ModifiedOn,
                    ModifiedBy
                FROM ServiceCategories 
                WHERE TenantId = @TenantId AND Status > 0 AND IsActive = 1
                ORDER BY DisplayOrder, Name";

            var result = await connection.QueryAsync<ServiceCategory>(sql, new { TenantId = tenantId });
            return result;
        }

        public async Task<IEnumerable<ServiceCategory>> GetAllAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM ServiceCategories 
                WHERE TenantId = @TenantId AND Status > 0
                ORDER BY DisplayOrder, Name";

            return await connection.QueryAsync<ServiceCategory>(sql, new { TenantId = tenantId });
        }

        public async Task<IEnumerable<ServiceCategory>> GetByTenantIdAsync(int tenantId)
        {
            return await GetAllAsync(tenantId);
        }

        public async Task<ServiceCategory?> GetByNameAsync(int tenantId, string name)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM ServiceCategories 
                WHERE TenantId = @TenantId AND Name = @Name AND Status > 0";

            return await connection.QueryFirstOrDefaultAsync<ServiceCategory>(sql, new { TenantId = tenantId, Name = name });
        }

        public async Task<bool> ExistsAsync(int tenantId, string name)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT COUNT(*) FROM ServiceCategories 
                WHERE TenantId = @TenantId AND Name = @Name AND Status > 0";

            var count = await connection.QuerySingleAsync<int>(sql, new { TenantId = tenantId, Name = name });
            return count > 0;
        }

        public async Task<bool> ExistsAsync(int tenantId, string name, int excludeId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT COUNT(*) FROM ServiceCategories 
                WHERE TenantId = @TenantId AND Name = @Name AND ServiceCategoryId != @ExcludeId AND Status > 0";

            var count = await connection.QuerySingleAsync<int>(sql, new { TenantId = tenantId, Name = name, ExcludeId = excludeId });
            return count > 0;
        }
    }
}