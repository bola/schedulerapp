using Microsoft.AspNetCore.Mvc;
using WellnessSpa.API.Controllers.Base;
using WellnessSpa.API.Controllers.Common;
using WellnessSpa.API.Interfaces.Common;
using WellnessSpa.Core.Entities.Services;
using WellnessSpa.Core.Entities.Business;
using WellnessSpa.Data.Interfaces;

namespace WellnessSpa.API.Controllers.Controllers
{
    [Route("api/v{version:apiVersion}/services")]
    public class ServiceController : BaseController
    {
        private readonly IServiceRepository _serviceRepository;

        public ServiceController(IServiceRepository serviceRepository)
        {
            _serviceRepository = serviceRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IPaginatedResult<Service>>> GetServicesAsync(int page = 1, int size = 10)
        {
            try
            {
                var services = await _serviceRepository.GetAllAsync(TenantId);
                var totalCount = services.Count();
                var pagedServices = services.Skip((page - 1) * size).Take(size);
                return Paginated(pagedServices, page, size, totalCount);
            }
            catch (Exception ex)
            {
                return BadRequest(PaginatedResult<Service>.ErrorResult(ex.Message));
            }
        }

        [HttpGet("active")]
        public async Task<ActionResult<IApiResult<IEnumerable<Service>>>> GetActiveServicesAsync()
        {
            try
            {
                var services = await _serviceRepository.GetActiveServicesAsync(TenantId);
                return Success(services);
            }
            catch (Exception ex)
            {
                return Error<IEnumerable<Service>>(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<IApiResult<Service>>> GetServiceAsync(int id)
        {
            try
            {
                var service = await _serviceRepository.GetByIdAsync(id, TenantId);
                if (service == null)
                    return NotFound<Service>("Service not found");
                
                return Success(service);
            }
            catch (Exception ex)
            {
                return Error<Service>(ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult<IApiResult<Service>>> CreateServiceAsync(Service service)
        {
            try
            {
                service.TenantId = TenantId;
                service.CreatedBy = UserId;
                service.ModifiedBy = UserId;
                service.CreatedOn = DateTime.UtcNow;
                service.ModifiedOn = DateTime.UtcNow;
                service.Status = 1;

                var result = await _serviceRepository.CreateAsync(service);
                return Success(result, "Service created successfully");
            }
            catch (Exception ex)
            {
                return Error<Service>(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<IApiResult<Service>>> UpdateServiceAsync(int id, Service service)
        {
            try
            {
                service.ServiceId = id;
                service.TenantId = TenantId;
                service.ModifiedBy = UserId;
                service.ModifiedOn = DateTime.UtcNow;

                var success = await _serviceRepository.UpdateAsync(service);
                if (success) 
                    return Success(service, "Service updated successfully");
                
                return Error<Service>("Failed to update service");
            }
            catch (Exception ex)
            {
                return Error<Service>(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<IApiResult>> DeleteServiceAsync(int id)
        {
            try
            {
                await _serviceRepository.DeleteAsync(id, TenantId, UserId);
                return Success("Service deleted successfully");
            }
            catch (Exception ex)
            {
                return Error(ex.Message);
            }
        }

        [HttpGet("category/{categoryId}")]
        public async Task<ActionResult<IApiResult<IEnumerable<Service>>>> GetServicesByCategoryAsync(int categoryId)
        {
            try
            {
                var services = await _serviceRepository.GetByCategoryIdAsync(TenantId, categoryId);
                return Success(services);
            }
            catch (Exception ex)
            {
                return Error<IEnumerable<Service>>(ex.Message);
            }
        }

        [HttpGet("categories")]
        public async Task<ActionResult<IApiResult<IEnumerable<ServiceCategory>>>> GetServiceCategoriesAsync()
        {
            try
            {
                // This would need a service category repository
                // For now, return empty result
                var categories = new List<ServiceCategory>();
                return Success<IEnumerable<ServiceCategory>>(categories);
            }
            catch (Exception ex)
            {
                return Error<IEnumerable<ServiceCategory>>(ex.Message);
            }
        }

        [HttpPost("categories")]
        public async Task<ActionResult<IApiResult<ServiceCategory>>> CreateServiceCategoryAsync(ServiceCategory category)
        {
            try
            {
                category.TenantId = TenantId;
                category.CreatedBy = UserId;
                category.ModifiedBy = UserId;
                category.CreatedOn = DateTime.UtcNow;
                category.ModifiedOn = DateTime.UtcNow;
                category.Status = 1;

                // This would need a service category repository
                // For now, return the category as created
                return Success(category, "Service category created successfully");
            }
            catch (Exception ex)
            {
                return Error<ServiceCategory>(ex.Message);
            }
        }

        [HttpGet("search")]
        public async Task<ActionResult<IApiResult<IEnumerable<Service>>>> SearchServicesAsync([FromQuery] string searchTerm)
        {
            try
            {
                var services = await _serviceRepository.SearchServicesAsync(TenantId, searchTerm);
                return Success(services);
            }
            catch (Exception ex)
            {
                return Error<IEnumerable<Service>>(ex.Message);
            }
        }

        [HttpGet("popular")]
        public async Task<ActionResult<IApiResult<IEnumerable<Service>>>> GetPopularServicesAsync([FromQuery] int limit = 10)
        {
            try
            {
                // This would need analytics data
                // For now, return the first few services
                var services = await _serviceRepository.GetAllAsync(TenantId);
                var popularServices = services.Take(limit);
                return Success(popularServices);
            }
            catch (Exception ex)
            {
                return Error<IEnumerable<Service>>(ex.Message);
            }
        }

        [HttpPost("{id}/toggle-active")]
        public async Task<ActionResult<IApiResult<Service>>> ToggleServiceActiveAsync(int id)
        {
            try
            {
                var service = await _serviceRepository.GetByIdAsync(id, TenantId);
                if (service == null)
                    return NotFound<Service>("Service not found");

                service.IsActive = !service.IsActive;
                service.ModifiedBy = UserId;
                service.ModifiedOn = DateTime.UtcNow;

                var success = await _serviceRepository.UpdateAsync(service);
                if (success)
                    return Success(service, $"Service {(service.IsActive ? "activated" : "deactivated")} successfully");
                
                return Error<Service>("Failed to toggle service status");
            }
            catch (Exception ex)
            {
                return Error<Service>(ex.Message);
            }
        }
    }
}