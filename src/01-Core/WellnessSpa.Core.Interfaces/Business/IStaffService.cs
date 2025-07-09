using WellnessSpa.Core.Entities.Staff;

namespace WellnessSpa.Core.Interfaces.Business
{
    public interface IStaffService
    {
        Task<Staff> CreateStaffAsync(Staff staff);
        Task<Staff?> GetStaffByIdAsync(int staffId, int tenantId);
        Task<IEnumerable<Staff>> GetAllStaffAsync(int tenantId);
        Task<IEnumerable<Staff>> GetActiveStaffAsync(int tenantId);
        Task<bool> UpdateStaffAsync(Staff staff);
        Task<bool> DeactivateStaffAsync(int staffId, int tenantId, string modifiedBy);
        Task<IEnumerable<StaffAvailability>> GetStaffAvailabilityAsync(int staffId);
        Task<bool> UpdateStaffAvailabilityAsync(int staffId, IEnumerable<StaffAvailability> availability);
        Task<IEnumerable<Staff>> GetStaffByServiceAsync(int serviceId, int tenantId);
        Task<bool> IsStaffAvailableAsync(int staffId, DateTime date, string time, int tenantId);
        Task<IEnumerable<Staff>> GetAvailableStaffAsync(DateTime date, string time, int tenantId);
    }
}