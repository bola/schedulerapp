using WellnessSpa.Core.Entities.Payments;

namespace WellnessSpa.Core.Interfaces.Business
{
    public interface IPackageService
    {
        Task<Package> CreatePackageAsync(Package package);
        Task<Package?> GetPackageByIdAsync(int packageId, int tenantId);
        Task<IEnumerable<Package>> GetActivePackagesAsync(int tenantId);
        Task<ClientPackage> SellPackageToClientAsync(int clientId, int packageId, int paymentId, int tenantId, string createdBy);
        Task<bool> UsePackageCreditAsync(int clientPackageId, int visitId, int creditsUsed, int tenantId, string modifiedBy);
        Task<IEnumerable<ClientPackage>> GetClientPackagesAsync(int clientId);
        Task<bool> IsPackageValidAsync(int clientPackageId);
        Task<int> GetAvailableCreditsAsync(int clientPackageId);
        Task<IEnumerable<ClientPackage>> GetExpiringPackagesAsync(int tenantId, int daysFromNow = 30);
    }
}