using Microsoft.AspNetCore.Mvc;
using WellnessSpa.API.Interfaces.Common;
using WellnessSpa.Core.Entities.Services;

namespace WellnessSpa.API.Interfaces.Controllers
{
    public interface IServiceController
    {
        Task<ActionResult<IApiResult<Service>>> CreateServiceAsync(Service service);
        Task<ActionResult<IApiResult<Service>>> GetServiceAsync(int id);
        Task<ActionResult<IPaginatedResult<Service>>> GetServicesAsync(int page = 1, int size = 10);
        Task<ActionResult<IApiResult<IEnumerable<Service>>>> GetActiveServicesAsync();
        Task<ActionResult<IApiResult<IEnumerable<Service>>>> GetServicesByCategoryAsync(int categoryId);
        Task<ActionResult<IApiResult<IEnumerable<Service>>>> GetServicesByStaffAsync(int staffId);
        Task<ActionResult<IApiResult<IEnumerable<Service>>>> SearchServicesAsync(string searchTerm);
        Task<ActionResult<IApiResult<Service>>> UpdateServiceAsync(int id, Service service);
        Task<ActionResult<IApiResult>> DeleteServiceAsync(int id);
        Task<ActionResult<IApiResult<IEnumerable<ServiceResource>>>> GetServiceResourcesAsync(int id);
        Task<ActionResult<IApiResult>> AssignResourceToServiceAsync(int serviceId, int resourceId);
        Task<ActionResult<IApiResult>> RemoveResourceFromServiceAsync(int serviceId, int resourceId);
        Task<ActionResult<IApiResult<IEnumerable<Resource>>>> GetAvailableResourcesAsync(int serviceId, DateTime date, TimeSpan startTime, TimeSpan endTime);
    }
}