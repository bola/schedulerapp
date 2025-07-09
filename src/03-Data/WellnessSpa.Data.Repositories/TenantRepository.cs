using Dapper;
using WellnessSpa.Core.Entities.Identity;
using WellnessSpa.Data.Interfaces;
using WellnessSpa.Data.Repositories.Base;
using WellnessSpa.Data.Repositories.Infrastructure;

namespace WellnessSpa.Data.Repositories
{
    public class TenantRepository : BaseRepository<Tenant>, ITenantRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public TenantRepository(IDbConnectionFactory connectionFactory)
            : base(connectionFactory.GetConnectionString(), "Tenants")
        {
            _connectionFactory = connectionFactory;
        }

        protected override string GetIdPropertyName() => "TenantId";

        public async Task<IEnumerable<Tenant>> GetAllAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM [Tenants] 
                WHERE [Status] > 0
                ORDER BY [CreatedOn] DESC";

            return await connection.QueryAsync<Tenant>(sql);
        }

        public async Task<Tenant?> GetByDomainAsync(string domain)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            const string sql = @"
                SELECT * FROM [Tenants] 
                WHERE [Domain] = @Domain AND [Status] > 0";
            
            return await connection.QueryFirstOrDefaultAsync<Tenant>(sql, new { Domain = domain });
        }

        public async Task<IEnumerable<Tenant>> GetActiveTenantsAsync()
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            const string sql = @"
                SELECT * FROM [Tenants] 
                WHERE [IsActive] = 1 AND [Status] > 0
                ORDER BY [CreatedOn] DESC";
            
            return await connection.QueryAsync<Tenant>(sql);
        }

        public async Task<bool> IsDomainAvailableAsync(string domain)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            const string sql = @"
                SELECT COUNT(1) FROM [Tenants] 
                WHERE [Domain] = @Domain AND [Status] > 0";
            
            var count = await connection.QuerySingleAsync<int>(sql, new { Domain = domain });
            return count == 0;
        }

        public async Task<bool> UpdateSubscriptionAsync(int tenantId, string plan, DateTime? expiryDate)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            const string sql = @"
                UPDATE [Tenants] 
                SET [Plan] = @Plan, [SubscriptionExpiryDate] = @ExpiryDate, [ModifiedOn] = GETUTCDATE(), [ModifiedBy] = @ModifiedBy
                WHERE [TenantId] = @TenantId AND [Status] > 0";
            
            var result = await connection.ExecuteAsync(sql, new 
            { 
                TenantId = tenantId, 
                Plan = plan, 
                ExpiryDate = expiryDate,
                ModifiedBy = "system"
            });
            
            return result > 0;
        }

        public async Task<bool> UpdateSettingsAsync(int tenantId, string settings)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            const string sql = @"
                UPDATE [Tenants] 
                SET [Settings] = @Settings, [ModifiedOn] = GETUTCDATE(), [ModifiedBy] = @ModifiedBy
                WHERE [TenantId] = @TenantId AND [Status] > 0";
            
            var result = await connection.ExecuteAsync(sql, new 
            { 
                TenantId = tenantId, 
                Settings = settings,
                ModifiedBy = "system"
            });
            
            return result > 0;
        }

        public async Task<bool> DeactivateTenantAsync(int tenantId, string deactivatedBy)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            const string sql = @"
                UPDATE [Tenants] 
                SET [IsActive] = 0, [ModifiedOn] = GETUTCDATE(), [ModifiedBy] = @ModifiedBy
                WHERE [TenantId] = @TenantId AND [Status] > 0";
            
            var result = await connection.ExecuteAsync(sql, new 
            { 
                TenantId = tenantId,
                ModifiedBy = deactivatedBy
            });
            
            return result > 0;
        }

        public async Task<bool> ReactivateTenantAsync(int tenantId, string reactivatedBy)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            const string sql = @"
                UPDATE [Tenants] 
                SET [IsActive] = 1, [ModifiedOn] = GETUTCDATE(), [ModifiedBy] = @ModifiedBy
                WHERE [TenantId] = @TenantId AND [Status] > 0";
            
            var result = await connection.ExecuteAsync(sql, new 
            { 
                TenantId = tenantId,
                ModifiedBy = reactivatedBy
            });
            
            return result > 0;
        }
    }
}