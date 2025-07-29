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
        private readonly IServiceCategoryRepository _serviceCategoryRepository;
        private readonly IServiceTypeRepository _serviceTypeRepository;

        public ServiceController(IServiceRepository serviceRepository, IServiceCategoryRepository serviceCategoryRepository, IServiceTypeRepository serviceTypeRepository)
        {
            _serviceRepository = serviceRepository;
            _serviceCategoryRepository = serviceCategoryRepository;
            _serviceTypeRepository = serviceTypeRepository;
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

        // ServiceType endpoints
        [HttpGet("service-types")]
        public async Task<ActionResult<IApiResult<IEnumerable<ServiceType>>>> GetServiceTypesAsync()
        {
            try
            {
                var serviceTypes = await _serviceTypeRepository.GetActiveAsync(TenantId);
                return Success<IEnumerable<ServiceType>>(serviceTypes);
            }
            catch (Exception ex)
            {
                return Error<IEnumerable<ServiceType>>(ex.Message);
            }
        }

        [HttpGet("service-types/{id:int}")]
        public async Task<ActionResult<IApiResult<ServiceType>>> GetServiceTypeAsync(int id)
        {
            try
            {
                var serviceType = await _serviceTypeRepository.GetByIdAsync(id, TenantId);
                if (serviceType == null)
                    return NotFound<ServiceType>("Service type not found");
                
                return Success(serviceType);
            }
            catch (Exception ex)
            {
                return Error<ServiceType>(ex.Message);
            }
        }

        [HttpPost("service-types")]
        public async Task<ActionResult<IApiResult<ServiceType>>> CreateServiceTypeAsync(ServiceType serviceType)
        {
            try
            {
                // Check if service type name already exists
                if (await _serviceTypeRepository.ExistsAsync(TenantId, serviceType.Name))
                {
                    return Error<ServiceType>("A service type with this name already exists");
                }

                serviceType.TenantId = TenantId;
                serviceType.CreatedBy = UserId;
                serviceType.ModifiedBy = UserId;
                serviceType.CreatedOn = DateTime.UtcNow;
                serviceType.ModifiedOn = DateTime.UtcNow;
                serviceType.Status = 1;

                var result = await _serviceTypeRepository.CreateAsync(serviceType);
                return Success(result, "Service type created successfully");
            }
            catch (Exception ex)
            {
                return Error<ServiceType>(ex.Message);
            }
        }

        [HttpPut("service-types/{id:int}")]
        public async Task<ActionResult<IApiResult<ServiceType>>> UpdateServiceTypeAsync(int id, ServiceType serviceType)
        {
            try
            {
                // Check if service type name already exists (excluding current service type)
                if (await _serviceTypeRepository.ExistsAsync(TenantId, serviceType.Name, id))
                {
                    return Error<ServiceType>("A service type with this name already exists");
                }

                serviceType.ServiceTypeId = id;
                serviceType.TenantId = TenantId;
                serviceType.ModifiedBy = UserId;
                serviceType.ModifiedOn = DateTime.UtcNow;

                var success = await _serviceTypeRepository.UpdateAsync(serviceType);
                if (success)
                    return Success(serviceType, "Service type updated successfully");
                
                return Error<ServiceType>("Failed to update service type");
            }
            catch (Exception ex)
            {
                return Error<ServiceType>(ex.Message);
            }
        }

        [HttpDelete("service-types/{id:int}")]
        public async Task<ActionResult<IApiResult>> DeleteServiceTypeAsync(int id)
        {
            try
            {
                await _serviceTypeRepository.DeleteAsync(id, TenantId, UserId);
                return Success("Service type deleted successfully");
            }
            catch (Exception ex)
            {
                return Error(ex.Message);
            }
        }

        [HttpGet("{id:int}")]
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

        [HttpPut("{id:int}")]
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

        [HttpDelete("{id:int}")]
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

        [HttpGet("category/{categoryId:int}")]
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
                var categories = await _serviceCategoryRepository.GetActiveAsync(TenantId);
                
                // Temporary debugging: Log the results
                Console.WriteLine($"TenantId: {TenantId}, Categories found: {categories?.Count() ?? 0}");
                
                return Success<IEnumerable<ServiceCategory>>(categories);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Categories API Error: {ex.Message}");
                return Error<IEnumerable<ServiceCategory>>(ex.Message);
            }
        }

        [HttpPost("categories")]
        public async Task<ActionResult<IApiResult<ServiceCategory>>> CreateServiceCategoryAsync(ServiceCategory category)
        {
            try
            {
                // Check if category name already exists
                if (await _serviceCategoryRepository.ExistsAsync(TenantId, category.Name))
                {
                    return Error<ServiceCategory>("A category with this name already exists");
                }

                category.TenantId = TenantId;
                category.CreatedBy = UserId;
                category.ModifiedBy = UserId;
                category.CreatedOn = DateTime.UtcNow;
                category.ModifiedOn = DateTime.UtcNow;
                category.Status = 1;

                var result = await _serviceCategoryRepository.CreateAsync(category);
                return Success(result, "Service category created successfully");
            }
            catch (Exception ex)
            {
                return Error<ServiceCategory>(ex.Message);
            }
        }

        [HttpPut("categories/{id:int}")]
        public async Task<ActionResult<IApiResult<ServiceCategory>>> UpdateServiceCategoryAsync(int id, ServiceCategory category)
        {
            try
            {
                // Check if category name already exists (excluding current category)
                if (await _serviceCategoryRepository.ExistsAsync(TenantId, category.Name, id))
                {
                    return Error<ServiceCategory>("A category with this name already exists");
                }

                category.ServiceCategoryId = id;
                category.TenantId = TenantId;
                category.ModifiedBy = UserId;
                category.ModifiedOn = DateTime.UtcNow;

                var success = await _serviceCategoryRepository.UpdateAsync(category);
                if (success)
                    return Success(category, "Service category updated successfully");
                
                return Error<ServiceCategory>("Failed to update service category");
            }
            catch (Exception ex)
            {
                return Error<ServiceCategory>(ex.Message);
            }
        }

        [HttpDelete("categories/{id:int}")]
        public async Task<ActionResult<IApiResult>> DeleteServiceCategoryAsync(int id)
        {
            try
            {
                await _serviceCategoryRepository.DeleteAsync(id, TenantId, UserId);
                return Success("Service category deleted successfully");
            }
            catch (Exception ex)
            {
                return Error(ex.Message);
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

        [HttpPost("{id:int}/toggle-active")]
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