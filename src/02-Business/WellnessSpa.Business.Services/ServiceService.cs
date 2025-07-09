using WellnessSpa.Core.Entities.Services;
using WellnessSpa.Data.Interfaces;

namespace WellnessSpa.Business.Services
{
    public class ServiceManagementService
    {
        private readonly IServiceRepository _serviceRepository;

        public ServiceManagementService(IServiceRepository serviceRepository)
        {
            _serviceRepository = serviceRepository;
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
    }
}