using WellnessSpa.Core.Entities.Services;
using WellnessSpa.Data.Interfaces.Base;

namespace WellnessSpa.Data.Interfaces
{
    public interface IServiceRepository : IRepository<Service>
    {
        Task<IEnumerable<Service>> GetActiveServicesAsync(int tenantId);
        Task<IEnumerable<Service>> GetByCategoryIdAsync(int tenantId, int categoryId);
        Task<IEnumerable<Service>> GetByStaffIdAsync(int tenantId, int staffId);
        Task<IEnumerable<Service>> GetByResourceIdAsync(int tenantId, int resourceId);
        Task<IEnumerable<Service>> SearchServicesAsync(int tenantId, string searchTerm);
        Task<IEnumerable<ServiceResource>> GetServiceResourcesAsync(int tenantId, int serviceId);
        Task<bool> AssignResourceToServiceAsync(int tenantId, int serviceId, int resourceId, string assignedBy);
        Task<bool> RemoveResourceFromServiceAsync(int tenantId, int serviceId, int resourceId, string removedBy);
        Task<IEnumerable<Resource>> GetAvailableResourcesAsync(int tenantId, int serviceId, DateTime date, TimeSpan startTime, TimeSpan endTime);
    }
}