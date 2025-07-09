using WellnessSpa.Core.Entities.Services;
using WellnessSpa.Core.Interfaces.Business;
using WellnessSpa.Data.Interfaces;

namespace WellnessSpa.Business.Services
{
    public class ResourceService : IResourceService
    {
        private readonly IResourceRepository _resourceRepository;
        private readonly IBookingRepository _bookingRepository;

        public ResourceService(
            IResourceRepository resourceRepository,
            IBookingRepository bookingRepository)
        {
            _resourceRepository = resourceRepository;
            _bookingRepository = bookingRepository;
        }

        public async Task<Resource> CreateResourceAsync(Resource resource)
        {
            // Validate resource name is unique within tenant
            var existingResource = await _resourceRepository.GetByNameAsync(resource.TenantId, resource.Name);
            if (existingResource != null)
                throw new InvalidOperationException("Resource with this name already exists");

            resource.CreatedOn = DateTime.UtcNow;
            resource.ModifiedOn = DateTime.UtcNow;
            resource.Status = 1;

            return await _resourceRepository.CreateAsync(resource);
        }

        public async Task<Resource?> GetResourceByIdAsync(int resourceId, int tenantId)
        {
            return await _resourceRepository.GetByIdAsync(resourceId, tenantId);
        }

        public async Task<IEnumerable<Resource>> GetAllResourcesAsync(int tenantId)
        {
            return await _resourceRepository.GetAllAsync(tenantId);
        }

        public async Task<IEnumerable<Resource>> GetActiveResourcesAsync(int tenantId)
        {
            return await _resourceRepository.GetActiveResourcesAsync(tenantId);
        }

        public async Task<bool> UpdateResourceAsync(Resource resource)
        {
            resource.ModifiedOn = DateTime.UtcNow;
            return await _resourceRepository.UpdateAsync(resource);
        }

        public async Task<bool> DeactivateResourceAsync(int resourceId, int tenantId, string modifiedBy)
        {
            var resource = await _resourceRepository.GetByIdAsync(resourceId, tenantId);
            if (resource == null) return false;

            resource.IsActive = false;
            resource.ModifiedOn = DateTime.UtcNow;
            resource.ModifiedBy = modifiedBy;
            resource.Status = 0;

            return await _resourceRepository.UpdateAsync(resource);
        }

        public async Task<IEnumerable<Resource>> GetResourcesByServiceTypeAsync(string serviceType, int tenantId)
        {
            return await _resourceRepository.GetByServiceTypeAsync(tenantId, serviceType);
        }

        public async Task<IEnumerable<Resource>> GetAvailableResourcesAsync(DateTime date, string time, int tenantId)
        {
            var allResources = await _resourceRepository.GetActiveResourcesAsync(tenantId);
            var availableResources = new List<Resource>();

            foreach (var resource in allResources)
            {
                var isAvailable = await IsResourceAvailableAsync(resource.ResourceId, date, time, CalculateEndTime(time, 60), tenantId);
                if (isAvailable)
                {
                    availableResources.Add(resource);
                }
            }

            return availableResources;
        }

        public async Task<bool> IsResourceAvailableAsync(int resourceId, DateTime date, string startTime, string endTime, int tenantId)
        {
            // Check if resource exists and is active
            var resource = await _resourceRepository.GetByIdAsync(resourceId, tenantId);
            if (resource == null || !resource.IsActive)
                return false;

            // Check for existing bookings that conflict with this time slot
            var conflictingBookings = await _bookingRepository.GetByResourceIdAsync(tenantId, resourceId, date);
            
            foreach (var booking in conflictingBookings)
            {
                if (TimeSlotOverlaps(startTime, endTime, booking.StartTime, booking.EndTime))
                {
                    return false;
                }
            }

            // Check for maintenance blocks
            var maintenanceBlocks = await _resourceRepository.GetMaintenanceBlocksAsync(resourceId, date);
            
            foreach (var block in maintenanceBlocks)
            {
                if (TimeSlotOverlaps(startTime, endTime, block.StartTime, block.EndTime))
                {
                    return false;
                }
            }

            return true;
        }

        public async Task<bool> BlockResourceAsync(int resourceId, DateTime date, string startTime, string endTime, string reason, int tenantId, string createdBy)
        {
            var resource = await _resourceRepository.GetByIdAsync(resourceId, tenantId);
            if (resource == null) return false;

            // Check if resource is available for this time slot
            var isAvailable = await IsResourceAvailableAsync(resourceId, date, startTime, endTime, tenantId);
            if (!isAvailable)
                throw new InvalidOperationException("Resource is not available for the specified time slot");

            // Create maintenance block
            var maintenanceBlock = new ResourceAvailability
            {
                ResourceId = resourceId,
                Date = date,
                StartTime = startTime,
                EndTime = endTime,
                IsBlocked = true,
                BlockReason = reason,
                CreatedOn = DateTime.UtcNow,
                CreatedBy = createdBy,
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = createdBy,
                Status = 1
            };

            return await _resourceRepository.AddMaintenanceBlockAsync(maintenanceBlock);
        }

        public async Task<IEnumerable<ResourceAvailability>> GetResourceScheduleAsync(int resourceId, DateTime date)
        {
            return await _resourceRepository.GetResourceScheduleAsync(resourceId, date);
        }

        private bool TimeSlotOverlaps(string start1, string end1, string start2, string end2)
        {
            if (!TimeSpan.TryParse(start1, out var startTime1) || !TimeSpan.TryParse(end1, out var endTime1) ||
                !TimeSpan.TryParse(start2, out var startTime2) || !TimeSpan.TryParse(end2, out var endTime2))
            {
                return false;
            }

            return startTime1 < endTime2 && startTime2 < endTime1;
        }

        private string CalculateEndTime(string startTime, int durationMinutes)
        {
            if (TimeSpan.TryParse(startTime, out var start))
            {
                var end = start.Add(TimeSpan.FromMinutes(durationMinutes));
                return end.ToString(@"hh\:mm");
            }
            throw new ArgumentException("Invalid start time format");
        }
    }
}