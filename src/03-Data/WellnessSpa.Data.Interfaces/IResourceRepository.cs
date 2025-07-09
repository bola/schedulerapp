using WellnessSpa.Core.Entities.Services;
using WellnessSpa.Data.Interfaces.Base;

namespace WellnessSpa.Data.Interfaces
{
    public interface IResourceRepository : IRepository<Resource>
    {
        Task<Resource?> GetByNameAsync(int tenantId, string name);
        Task<IEnumerable<Resource>> GetActiveResourcesAsync(int tenantId);
        Task<IEnumerable<Resource>> GetByServiceTypeAsync(int tenantId, string serviceType);
        Task<IEnumerable<ResourceAvailability>> GetResourceScheduleAsync(int resourceId, DateTime date);
        Task<IEnumerable<ResourceAvailability>> GetMaintenanceBlocksAsync(int resourceId, DateTime date);
        Task<bool> AddMaintenanceBlockAsync(ResourceAvailability maintenanceBlock);
        Task<bool> RemoveMaintenanceBlockAsync(int blockId);
    }
}