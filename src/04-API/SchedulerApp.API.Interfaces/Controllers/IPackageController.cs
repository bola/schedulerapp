using Microsoft.AspNetCore.Mvc;
using WellnessSpa.API.Interfaces.Common;
using WellnessSpa.Core.Entities.Payments;

namespace WellnessSpa.API.Interfaces.Controllers
{
    public interface IPackageController
    {
        Task<ActionResult<IApiResult<Package>>> CreatePackageAsync(Package package);
        Task<ActionResult<IApiResult<Package>>> GetPackageAsync(int id);
        Task<ActionResult<IPaginatedResult<Package>>> GetPackagesAsync(int page = 1, int size = 10);
        Task<ActionResult<IApiResult<IEnumerable<Package>>>> GetActivePackagesAsync();
        Task<ActionResult<IApiResult<Package>>> UpdatePackageAsync(int id, Package package);
        Task<ActionResult<IApiResult>> DeletePackageAsync(int id);
        Task<ActionResult<IApiResult<IEnumerable<ClientPackage>>>> GetClientPackagesAsync(int clientId);
        Task<ActionResult<IApiResult<ClientPackage>>> PurchasePackageAsync(int clientId, int packageId);
        Task<ActionResult<IApiResult>> UsePackageCreditAsync(int clientPackageId);
        Task<ActionResult<IApiResult<IEnumerable<ClientPackage>>>> GetExpiringPackagesAsync(int days = 30);
        Task<ActionResult<IApiResult<IEnumerable<PackageUsage>>>> GetPackageUsageHistoryAsync(int clientPackageId);
        Task<ActionResult<IApiResult<int>>> GetAvailableCreditsAsync(int clientId, int serviceId);
    }
}