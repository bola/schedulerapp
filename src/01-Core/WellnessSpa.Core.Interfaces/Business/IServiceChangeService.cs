using WellnessSpa.Core.Entities.Services;

namespace WellnessSpa.Core.Interfaces.Business
{
    public interface IServiceChangeService
    {
        Task<bool> UpgradeServiceAsync(int visitId, int newServiceId, int tenantId, string modifiedBy);
        Task<bool> DowngradeServiceAsync(int visitId, int newServiceId, int tenantId, string modifiedBy);
        Task<bool> AddServiceToVisitAsync(int visitId, int additionalServiceId, int tenantId, string modifiedBy);
        Task<bool> RemoveServiceFromVisitAsync(int visitId, int serviceId, int tenantId, string modifiedBy);
        Task<decimal> CalculateServiceChangeImpactAsync(int visitId, int newServiceId, int tenantId);
        Task<IEnumerable<Service>> GetAvailableServiceUpgradesAsync(int visitId, int tenantId);
        Task<IEnumerable<Service>> GetAvailableServiceDowngradesAsync(int visitId, int tenantId);
    }
}