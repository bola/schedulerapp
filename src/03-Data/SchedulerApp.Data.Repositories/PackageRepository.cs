using Dapper;
using WellnessSpa.Core.Entities.Payments;
using WellnessSpa.Data.Interfaces;
using WellnessSpa.Data.Repositories.Base;
using WellnessSpa.Data.Repositories.Infrastructure;

namespace WellnessSpa.Data.Repositories
{
    public class PackageRepository : BaseRepository<Package>, IPackageRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public PackageRepository(IDbConnectionFactory connectionFactory)
            : base(connectionFactory.GetConnectionString(), "Packages")
        {
            _connectionFactory = connectionFactory;
        }

        protected override string GetIdPropertyName() => "PackageId";

        public async Task<IEnumerable<Package>> GetAllAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT p.*, s.Name as ServiceName 
                FROM Packages p
                LEFT JOIN Services s ON p.ServiceId = s.ServiceId
                WHERE p.TenantId = @TenantId AND p.Status > 0 AND p.IsActive = 1
                ORDER BY p.Name";

            return await connection.QueryAsync<Package>(sql, new { TenantId = tenantId });
        }

        public async Task<IEnumerable<Package>> GetActivePackagesAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Packages 
                WHERE TenantId = @TenantId AND Status > 0 AND IsActive = 1
                ORDER BY Name";

            return await connection.QueryAsync<Package>(sql, new { TenantId = tenantId });
        }

        public async Task<IEnumerable<Package>> GetByServiceAsync(int serviceId, int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Packages 
                WHERE ServiceId = @ServiceId 
                    AND TenantId = @TenantId 
                    AND Status > 0 
                    AND IsActive = 1
                ORDER BY TotalPrice";

            return await connection.QueryAsync<Package>(sql, new { ServiceId = serviceId, TenantId = tenantId });
        }

        public async Task<IEnumerable<ClientPackage>> GetClientPackagesAsync(int tenantId, int clientId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT cp.*, p.Name as PackageName, p.Description as PackageDescription,
                       c.FirstName + ' ' + c.LastName as ClientName
                FROM ClientPackages cp
                INNER JOIN Packages p ON cp.PackageId = p.PackageId
                INNER JOIN Clients c ON cp.ClientId = c.ClientId
                WHERE cp.ClientId = @ClientId 
                    AND cp.TenantId = @TenantId 
                    AND cp.Status > 0
                ORDER BY cp.PurchaseDate DESC";

            return await connection.QueryAsync<ClientPackage>(sql, new { ClientId = clientId, TenantId = tenantId });
        }

        public async Task<IEnumerable<ClientPackage>> GetActiveClientPackagesAsync(int tenantId, int clientId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT cp.*, p.Name as PackageName, p.Description as PackageDescription
                FROM ClientPackages cp
                INNER JOIN Packages p ON cp.PackageId = p.PackageId
                WHERE cp.ClientId = @ClientId 
                    AND cp.TenantId = @TenantId 
                    AND cp.Status > 0
                    AND cp.IsActive = 1
                    AND cp.ExpiryDate > GETUTCDATE()
                    AND cp.RemainingCredits > 0
                ORDER BY cp.ExpiryDate";

            return await connection.QueryAsync<ClientPackage>(sql, new { ClientId = clientId, TenantId = tenantId });
        }

        public async Task<IEnumerable<ClientPackage>> GetExpiringPackagesAsync(int tenantId, int daysUntilExpiry = 30)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT cp.*, p.Name as PackageName, 
                       c.FirstName + ' ' + c.LastName as ClientName,
                       c.Email as ClientEmail, c.Phone as ClientPhone
                FROM ClientPackages cp
                INNER JOIN Packages p ON cp.PackageId = p.PackageId
                INNER JOIN Clients c ON cp.ClientId = c.ClientId
                WHERE cp.TenantId = @TenantId 
                    AND cp.Status > 0
                    AND cp.IsActive = 1
                    AND cp.RemainingCredits > 0
                    AND cp.ExpiryDate BETWEEN GETUTCDATE() AND DATEADD(day, @DaysUntilExpiry, GETUTCDATE())
                ORDER BY cp.ExpiryDate";

            return await connection.QueryAsync<ClientPackage>(sql, new { TenantId = tenantId, DaysUntilExpiry = daysUntilExpiry });
        }

        public async Task<ClientPackage?> GetClientPackageAsync(int tenantId, int clientPackageId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT cp.*, p.Name as PackageName, p.Description as PackageDescription
                FROM ClientPackages cp
                INNER JOIN Packages p ON cp.PackageId = p.PackageId
                WHERE cp.ClientPackageId = @ClientPackageId 
                    AND cp.TenantId = @TenantId 
                    AND cp.Status > 0";

            return await connection.QuerySingleOrDefaultAsync<ClientPackage>(sql, 
                new { ClientPackageId = clientPackageId, TenantId = tenantId });
        }

        public async Task<bool> UsePackageCreditAsync(int tenantId, int clientPackageId, int usedBy)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                UPDATE ClientPackages 
                SET UsedSessions = UsedSessions + 1,
                    RemainingCredits = RemainingCredits - 1,
                    ModifiedOn = GETUTCDATE(),
                    ModifiedBy = @UsedBy
                WHERE ClientPackageId = @ClientPackageId 
                    AND TenantId = @TenantId
                    AND RemainingCredits >= 1
                    AND Status > 0";

            var rowsAffected = await connection.ExecuteAsync(sql, new { 
                ClientPackageId = clientPackageId, 
                TenantId = tenantId,
                UsedBy = usedBy.ToString()
            });

            return rowsAffected > 0;
        }

        public async Task<bool> RestorePackageCreditAsync(int clientPackageId, int creditsToRestore, int tenantId, string modifiedBy)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                UPDATE ClientPackages 
                SET UsedSessions = UsedSessions - @CreditsToRestore,
                    RemainingCredits = RemainingCredits + @CreditsToRestore,
                    ModifiedOn = GETUTCDATE(),
                    ModifiedBy = @ModifiedBy
                WHERE ClientPackageId = @ClientPackageId 
                    AND TenantId = @TenantId
                    AND UsedSessions >= @CreditsToRestore
                    AND Status > 0";

            var rowsAffected = await connection.ExecuteAsync(sql, new { 
                ClientPackageId = clientPackageId, 
                CreditsToRestore = creditsToRestore, 
                TenantId = tenantId,
                ModifiedBy = modifiedBy
            });

            return rowsAffected > 0;
        }

        public async Task<ClientPackage> CreateClientPackageAsync(ClientPackage clientPackage)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                INSERT INTO ClientPackages 
                (ClientId, PackageId, TenantId, PurchaseDate, ExpiryDate, TotalSessions, UsedSessions, 
                 RemainingCredits, AmountPaid, IsActive, Status, CreatedOn, CreatedBy, ModifiedOn, ModifiedBy)
                OUTPUT INSERTED.*
                VALUES 
                (@ClientId, @PackageId, @TenantId, @PurchaseDate, @ExpiryDate, @TotalSessions, @UsedSessions,
                 @RemainingCredits, @AmountPaid, @IsActive, @Status, @CreatedOn, @CreatedBy, @ModifiedOn, @ModifiedBy)";

            return await connection.QuerySingleAsync<ClientPackage>(sql, clientPackage);
        }

        public async Task<IEnumerable<PackageUsage>> GetPackageUsageHistoryAsync(int tenantId, int clientPackageId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT pu.*, v.VisitDate, v.ServiceId, s.Name as ServiceName
                FROM PackageUsages pu
                LEFT JOIN Visits v ON pu.VisitId = v.VisitId
                LEFT JOIN Services s ON v.ServiceId = s.ServiceId
                WHERE pu.ClientPackageId = @ClientPackageId 
                    AND pu.TenantId = @TenantId 
                    AND pu.Status > 0
                ORDER BY pu.UsageDate DESC";

            return await connection.QueryAsync<PackageUsage>(sql, new { ClientPackageId = clientPackageId, TenantId = tenantId });
        }

        public async Task<PackageUsage> RecordPackageUsageAsync(PackageUsage usage)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                INSERT INTO PackageUsages 
                (ClientPackageId, VisitId, CreditsUsed, UsageDate, Notes, TenantId, Status, CreatedOn, CreatedBy, ModifiedOn, ModifiedBy)
                OUTPUT INSERTED.*
                VALUES 
                (@ClientPackageId, @VisitId, @CreditsUsed, @UsageDate, @Notes, @TenantId, @Status, @CreatedOn, @CreatedBy, @ModifiedOn, @ModifiedBy)";

            return await connection.QuerySingleAsync<PackageUsage>(sql, usage);
        }

        public async Task<int> GetAvailableCreditsAsync(int tenantId, int clientId, int serviceId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT ISNULL(SUM(cp.RemainingCredits), 0)
                FROM ClientPackages cp
                INNER JOIN Packages p ON cp.PackageId = p.PackageId
                WHERE cp.ClientId = @ClientId 
                    AND cp.TenantId = @TenantId 
                    AND p.ServiceId = @ServiceId
                    AND cp.Status > 0
                    AND cp.IsActive = 1
                    AND cp.ExpiryDate > GETUTCDATE()
                    AND cp.RemainingCredits > 0";

            return await connection.QuerySingleAsync<int>(sql, new { ClientId = clientId, TenantId = tenantId, ServiceId = serviceId });
        }
    }
}