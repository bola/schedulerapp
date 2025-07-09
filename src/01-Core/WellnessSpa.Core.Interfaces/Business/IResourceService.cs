using WellnessSpa.Core.Entities.Services;

namespace WellnessSpa.Core.Interfaces.Business
{
    public interface IResourceService
    {
        Task<Resource> CreateResourceAsync(Resource resource);
        Task<Resource?> GetResourceByIdAsync(int resourceId, int tenantId);
        Task<IEnumerable<Resource>> GetAllResourcesAsync(int tenantId);
        Task<IEnumerable<Resource>> GetActiveResourcesAsync(int tenantId);
        Task<bool> UpdateResourceAsync(Resource resource);
        Task<bool> DeactivateResourceAsync(int resourceId, int tenantId, string modifiedBy);
        Task<IEnumerable<Resource>> GetResourcesByServiceTypeAsync(string serviceType, int tenantId);
        Task<IEnumerable<Resource>> GetAvailableResourcesAsync(DateTime date, string time, int tenantId);
        Task<bool> IsResourceAvailableAsync(int resourceId, DateTime date, string startTime, string endTime, int tenantId);
        Task<bool> BlockResourceAsync(int resourceId, DateTime date, string startTime, string endTime, string reason, int tenantId, string createdBy);
        Task<IEnumerable<ResourceAvailability>> GetResourceScheduleAsync(int resourceId, DateTime date);
    }
}