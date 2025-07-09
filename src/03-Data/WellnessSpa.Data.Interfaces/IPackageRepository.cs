using WellnessSpa.Core.Entities.Payments;
using WellnessSpa.Data.Interfaces.Base;

namespace WellnessSpa.Data.Interfaces
{
    public interface IPackageRepository : IRepository<Package>
    {
        Task<IEnumerable<Package>> GetActivePackagesAsync(int tenantId);
        Task<IEnumerable<ClientPackage>> GetClientPackagesAsync(int tenantId, int clientId);
        Task<IEnumerable<ClientPackage>> GetActiveClientPackagesAsync(int tenantId, int clientId);
        Task<ClientPackage?> GetClientPackageAsync(int tenantId, int clientPackageId);
        Task<bool> UsePackageCreditAsync(int tenantId, int clientPackageId, int usedBy);
        Task<IEnumerable<ClientPackage>> GetExpiringPackagesAsync(int tenantId, int days = 30);
        Task<IEnumerable<PackageUsage>> GetPackageUsageHistoryAsync(int tenantId, int clientPackageId);
        Task<PackageUsage> RecordPackageUsageAsync(PackageUsage usage);
        Task<int> GetAvailableCreditsAsync(int tenantId, int clientId, int serviceId);
    }
}