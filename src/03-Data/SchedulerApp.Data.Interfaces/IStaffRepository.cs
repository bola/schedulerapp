using WellnessSpa.Core.Entities.Staff;
using WellnessSpa.Data.Interfaces.Base;

namespace WellnessSpa.Data.Interfaces
{
    public interface IStaffRepository : IRepository<Staff>
    {
        Task<IEnumerable<Staff>> GetActiveStaffAsync(int tenantId);
        Task<IEnumerable<Staff>> GetByServiceIdAsync(int tenantId, int serviceId);
        Task<IEnumerable<StaffAvailability>> GetStaffAvailabilityAsync(int tenantId, int staffId);
        Task<bool> UpdateStaffAvailabilityAsync(StaffAvailability availability);
        Task<IEnumerable<Staff>> GetAvailableStaffAsync(int tenantId, DateTime date, TimeSpan startTime, TimeSpan endTime);
        Task<IEnumerable<StaffService>> GetStaffServicesAsync(int tenantId, int staffId);
        Task<bool> AssignServiceToStaffAsync(int tenantId, int staffId, int serviceId, string assignedBy);
        Task<bool> RemoveServiceFromStaffAsync(int tenantId, int staffId, int serviceId, string removedBy);
        Task<Staff?> GetByUserIdAsync(int tenantId, int userId);
    }
}