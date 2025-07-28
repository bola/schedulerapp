using WellnessSpa.Core.Entities.Staff;
using WellnessSpa.Core.Interfaces.Business;
using WellnessSpa.Data.Interfaces;

namespace WellnessSpa.Business.Services
{
    public class StaffService : IStaffService
    {
        private readonly IStaffRepository _staffRepository;

        public StaffService(IStaffRepository staffRepository)
        {
            _staffRepository = staffRepository;
        }

        public async Task<Staff> CreateStaffAsync(Staff staff)
        {
            staff.CreatedOn = DateTime.UtcNow;
            staff.ModifiedOn = DateTime.UtcNow;
            staff.Status = 1;

            return await _staffRepository.CreateAsync(staff);
        }

        public async Task<Staff?> GetStaffByIdAsync(int staffId, int tenantId)
        {
            return await _staffRepository.GetByIdAsync(staffId, tenantId);
        }

        public async Task<IEnumerable<Staff>> GetAllStaffAsync(int tenantId)
        {
            return await _staffRepository.GetAllAsync(tenantId);
        }

        public async Task<IEnumerable<Staff>> GetActiveStaffAsync(int tenantId)
        {
            return await _staffRepository.GetActiveStaffAsync(tenantId);
        }

        public async Task<bool> UpdateStaffAsync(Staff staff)
        {
            staff.ModifiedOn = DateTime.UtcNow;
            return await _staffRepository.UpdateAsync(staff);
        }

        public async Task<bool> DeactivateStaffAsync(int staffId, int tenantId, string modifiedBy)
        {
            var staff = await _staffRepository.GetByIdAsync(staffId, tenantId);
            if (staff == null) return false;

            staff.Status = 0;
            staff.ModifiedOn = DateTime.UtcNow;
            staff.ModifiedBy = modifiedBy;

            return await _staffRepository.UpdateAsync(staff);
        }

        public async Task<IEnumerable<StaffAvailability>> GetStaffAvailabilityAsync(int staffId)
        {
            // Get tenant ID from staff record or pass as parameter
            var staff = await _staffRepository.GetByIdAsync(staffId, 0); // TODO: Get proper tenant ID
            if (staff == null) return new List<StaffAvailability>();
            
            return await _staffRepository.GetStaffAvailabilityAsync(staff.TenantId, staffId);
        }

        public async Task<bool> UpdateStaffAvailabilityAsync(int staffId, IEnumerable<StaffAvailability> availability)
        {
            foreach (var avail in availability)
            {
                await _staffRepository.UpdateStaffAvailabilityAsync(avail);
            }
            return true;
        }

        public async Task<IEnumerable<Staff>> GetStaffByServiceAsync(int serviceId, int tenantId)
        {
            return await _staffRepository.GetByServiceIdAsync(tenantId, serviceId);
        }

        public async Task<bool> IsStaffAvailableAsync(int staffId, DateTime date, string time, int tenantId)
        {
            if (!TimeSpan.TryParse(time, out var timeSpan)) return false;
            
            var availableStaff = await _staffRepository.GetAvailableStaffAsync(tenantId, date, timeSpan, timeSpan.Add(TimeSpan.FromHours(1)));
            return availableStaff.Any(s => s.StaffId == staffId);
        }

        public async Task<IEnumerable<Staff>> GetAvailableStaffAsync(DateTime date, string time, int tenantId)
        {
            if (!TimeSpan.TryParse(time, out var timeSpan)) return new List<Staff>();
            
            return await _staffRepository.GetAvailableStaffAsync(tenantId, date, timeSpan, timeSpan.Add(TimeSpan.FromHours(1)));
        }
    }
}