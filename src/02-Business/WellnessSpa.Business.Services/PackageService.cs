using WellnessSpa.Core.Entities.Enums;
using WellnessSpa.Core.Entities.Payments;
using WellnessSpa.Core.Interfaces.Business;
using WellnessSpa.Data.Interfaces;

namespace WellnessSpa.Business.Services
{
    public class PackageService : IPackageService
    {
        private readonly IPackageRepository _packageRepository;

        public PackageService(IPackageRepository packageRepository)
        {
            _packageRepository = packageRepository;
        }

        public async Task<Package> CreatePackageAsync(Package package)
        {
            package.CreatedOn = DateTime.UtcNow;
            package.ModifiedOn = DateTime.UtcNow;
            package.Status = 1;

            return await _packageRepository.CreateAsync(package);
        }

        public async Task<Package?> GetPackageByIdAsync(int packageId, int tenantId)
        {
            return await _packageRepository.GetByIdAsync(packageId, tenantId);
        }

        public async Task<IEnumerable<Package>> GetActivePackagesAsync(int tenantId)
        {
            return await _packageRepository.GetAllAsync(tenantId);
        }

        public async Task<ClientPackage> SellPackageToClientAsync(int clientId, int packageId, int paymentId, int tenantId, string createdBy)
        {
            // This would create a new ClientPackage record
            throw new NotImplementedException("Client package creation requires additional repository support");
        }

        public async Task<bool> UsePackageCreditAsync(int clientPackageId, int visitId, int creditsUsed, int tenantId, string modifiedBy)
        {
            return await _packageRepository.UsePackageCreditAsync(tenantId, clientPackageId, creditsUsed);
        }

        public async Task<IEnumerable<ClientPackage>> GetClientPackagesAsync(int clientId)
        {
            return await _packageRepository.GetClientPackagesAsync(0, clientId); // TODO: Get proper tenant ID
        }

        public async Task<bool> IsPackageValidAsync(int clientPackageId)
        {
            // Check if package exists and is not expired
            var packages = await _packageRepository.GetClientPackagesAsync(0, 0); // TODO: Implement proper lookup
            return packages.Any(p => p.ClientPackageId == clientPackageId);
        }

        public async Task<int> GetAvailableCreditsAsync(int clientPackageId)
        {
            return await _packageRepository.GetAvailableCreditsAsync(0, 0, 0); // TODO: Get proper parameters
        }

        public async Task<IEnumerable<ClientPackage>> GetExpiringPackagesAsync(int tenantId, int daysFromNow = 30)
        {
            var allPackages = await _packageRepository.GetClientPackagesAsync(tenantId, 0);
            var expiryDate = DateTime.UtcNow.AddDays(daysFromNow);
            return allPackages.Where(p => p.ExpiryDate <= expiryDate);
        }
    }
}