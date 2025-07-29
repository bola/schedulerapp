using WellnessSpa.Core.Entities.Services;
using WellnessSpa.Data.Interfaces;

namespace WellnessSpa.Business.Services
{
    public class ServiceManagementService
    {
        private readonly IServiceRepository _serviceRepository;
        private readonly IServiceTypeRepository _serviceTypeRepository;

        public ServiceManagementService(IServiceRepository serviceRepository, IServiceTypeRepository serviceTypeRepository)
        {
            _serviceRepository = serviceRepository;
            _serviceTypeRepository = serviceTypeRepository;
        }

        public async Task<Service> CreateServiceAsync(Service service)
        {
            service.CreatedOn = DateTime.UtcNow;
            service.ModifiedOn = DateTime.UtcNow;
            service.Status = 1;

            return await _serviceRepository.CreateAsync(service);
        }

        public async Task<Service?> GetServiceByIdAsync(int serviceId, int tenantId)
        {
            return await _serviceRepository.GetByIdAsync(serviceId, tenantId);
        }

        public async Task<IEnumerable<Service>> GetActiveServicesAsync(int tenantId)
        {
            return await _serviceRepository.GetAllAsync(tenantId);
        }

        public async Task<IEnumerable<Service>> GetServicesByCategoryAsync(int categoryId, int tenantId)
        {
            return await _serviceRepository.GetByCategoryIdAsync(tenantId, categoryId);
        }

        public async Task<bool> UpdateServiceAsync(Service service)
        {
            service.ModifiedOn = DateTime.UtcNow;
            return await _serviceRepository.UpdateAsync(service);
        }

        public async Task<bool> DeactivateServiceAsync(int serviceId, int tenantId, string modifiedBy)
        {
            var service = await _serviceRepository.GetByIdAsync(serviceId, tenantId);
            if (service == null) return false;

            service.Status = 0;
            service.ModifiedOn = DateTime.UtcNow;
            service.ModifiedBy = modifiedBy;

            return await _serviceRepository.UpdateAsync(service);
        }


        public async Task<decimal> CalculateServicePrice(int serviceId, int? packageId, int tenantId)
        {
            var service = await _serviceRepository.GetByIdAsync(serviceId, tenantId);
            if (service == null)
                throw new ArgumentException("Service not found");

            // If using a package, the price might be different or covered
            if (packageId.HasValue)
            {
                // Package pricing logic would go here
                // For now, return the regular price
                return service.Price;
            }

            return service.Price;
        }

        public async Task<int> GetServiceDurationAsync(int serviceId, int tenantId)
        {
            var service = await _serviceRepository.GetByIdAsync(serviceId, tenantId);
            return service?.Duration ?? 60; // Default 60 minutes
        }

        public async Task<bool> IsServiceRequiresResourceAsync(int serviceId, int tenantId)
        {
            var service = await _serviceRepository.GetByIdAsync(serviceId, tenantId);
            return service?.RequiresResource ?? false;
        }

        // ServiceType Methods
        public async Task<IEnumerable<ServiceType>> GetActiveServiceTypesAsync(int tenantId)
        {
            return await _serviceTypeRepository.GetActiveAsync(tenantId);
        }

        public async Task<IEnumerable<ServiceType>> GetAllServiceTypesAsync(int tenantId)
        {
            return await _serviceTypeRepository.GetAllAsync(tenantId);
        }

        public async Task<ServiceType?> GetServiceTypeByIdAsync(int serviceTypeId, int tenantId)
        {
            return await _serviceTypeRepository.GetByIdAsync(serviceTypeId, tenantId);
        }

        public async Task<ServiceType?> GetServiceTypeByNameAsync(int tenantId, string name)
        {
            return await _serviceTypeRepository.GetByNameAsync(tenantId, name);
        }

        public async Task<ServiceType> CreateServiceTypeAsync(ServiceType serviceType)
        {
            serviceType.CreatedOn = DateTime.UtcNow;
            serviceType.ModifiedOn = DateTime.UtcNow;
            serviceType.Status = 1;

            return await _serviceTypeRepository.CreateAsync(serviceType);
        }

        public async Task<bool> UpdateServiceTypeAsync(ServiceType serviceType)
        {
            serviceType.ModifiedOn = DateTime.UtcNow;
            return await _serviceTypeRepository.UpdateAsync(serviceType);
        }

        public async Task<bool> ServiceTypeExistsAsync(int tenantId, string name)
        {
            return await _serviceTypeRepository.ExistsAsync(tenantId, name);
        }

        public async Task<bool> ServiceTypeExistsAsync(int tenantId, string name, int excludeId)
        {
            return await _serviceTypeRepository.ExistsAsync(tenantId, name, excludeId);
        }
    }
}