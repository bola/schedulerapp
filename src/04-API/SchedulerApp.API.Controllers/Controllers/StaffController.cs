using Microsoft.AspNetCore.Mvc;
using WellnessSpa.API.Controllers.Base;
using WellnessSpa.API.Controllers.Common;
using WellnessSpa.API.Interfaces.Common;
using WellnessSpa.Core.Entities.Staff;
using WellnessSpa.Data.Interfaces;

namespace WellnessSpa.API.Controllers.Controllers
{
    [Route("api/v{version:apiVersion}/staff")]
    public class StaffController : BaseController
    {
        private readonly IStaffRepository _staffRepository;

        public StaffController(IStaffRepository staffRepository)
        {
            _staffRepository = staffRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IPaginatedResult<Staff>>> GetStaffAsync(int page = 1, int size = 10)
        {
            try
            {
                var staff = await _staffRepository.GetAllAsync(TenantId);
                var totalCount = staff.Count();
                var pagedStaff = staff.Skip((page - 1) * size).Take(size);
                return Paginated(pagedStaff, page, size, totalCount);
            }
            catch (Exception ex)
            {
                return BadRequest(PaginatedResult<Staff>.ErrorResult(ex.Message));
            }
        }

        [HttpGet("active")]
        public async Task<ActionResult<IApiResult<IEnumerable<Staff>>>> GetActiveStaffAsync()
        {
            try
            {
                var staff = await _staffRepository.GetActiveStaffAsync(TenantId);
                return Success(staff);
            }
            catch (Exception ex)
            {
                return Error<IEnumerable<Staff>>(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<IApiResult<Staff>>> GetStaffMemberAsync(int id)
        {
            try
            {
                var staffMember = await _staffRepository.GetByIdAsync(id, TenantId);
                if (staffMember == null)
                    return NotFound<Staff>("Staff member not found");
                
                return Success(staffMember);
            }
            catch (Exception ex)
            {
                return Error<Staff>(ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult<IApiResult<Staff>>> CreateStaffAsync(Staff staff)
        {
            try
            {
                staff.TenantId = TenantId;
                staff.CreatedBy = UserId;
                staff.ModifiedBy = UserId;
                staff.CreatedOn = DateTime.UtcNow;
                staff.ModifiedOn = DateTime.UtcNow;
                staff.Status = 1;

                var result = await _staffRepository.CreateAsync(staff);
                return Success(result, "Staff member created successfully");
            }
            catch (Exception ex)
            {
                return Error<Staff>(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<IApiResult<Staff>>> UpdateStaffAsync(int id, Staff staff)
        {
            try
            {
                staff.StaffId = id;
                staff.TenantId = TenantId;
                staff.ModifiedBy = UserId;
                staff.ModifiedOn = DateTime.UtcNow;

                var success = await _staffRepository.UpdateAsync(staff);
                if (success) 
                    return Success(staff, "Staff member updated successfully");
                
                return Error<Staff>("Failed to update staff member");
            }
            catch (Exception ex)
            {
                return Error<Staff>(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<IApiResult>> DeleteStaffAsync(int id)
        {
            try
            {
                await _staffRepository.DeleteAsync(id, TenantId, UserId);
                return Success("Staff member deleted successfully");
            }
            catch (Exception ex)
            {
                return Error(ex.Message);
            }
        }

        [HttpGet("service/{serviceId}")]
        public async Task<ActionResult<IApiResult<IEnumerable<Staff>>>> GetStaffByServiceAsync(int serviceId)
        {
            try
            {
                var staff = await _staffRepository.GetByServiceIdAsync(TenantId, serviceId);
                return Success(staff);
            }
            catch (Exception ex)
            {
                return Error<IEnumerable<Staff>>(ex.Message);
            }
        }

        [HttpGet("{id}/schedule")]
        public async Task<ActionResult<IApiResult<IEnumerable<StaffAvailability>>>> GetStaffScheduleAsync(int id)
        {
            try
            {
                var schedule = await _staffRepository.GetStaffAvailabilityAsync(TenantId, id);
                return Success(schedule);
            }
            catch (Exception ex)
            {
                return Error<IEnumerable<StaffAvailability>>(ex.Message);
            }
        }

        [HttpPut("{id}/schedule")]
        public async Task<ActionResult<IApiResult<StaffAvailability>>> UpdateStaffScheduleAsync(int id, StaffAvailability availability)
        {
            try
            {
                availability.StaffId = id;
                availability.TenantId = TenantId;
                availability.ModifiedBy = UserId;
                availability.ModifiedOn = DateTime.UtcNow;
                if (availability.CreatedBy == null)
                {
                    availability.CreatedBy = UserId;
                    availability.CreatedOn = DateTime.UtcNow;
                    availability.Status = 1;
                }

                var success = await _staffRepository.UpdateStaffAvailabilityAsync(availability);
                if (success)
                    return Success(availability, "Staff schedule updated successfully");
                
                return Error<StaffAvailability>("Failed to update staff schedule");
            }
            catch (Exception ex)
            {
                return Error<StaffAvailability>(ex.Message);
            }
        }

        [HttpGet("{id}/services")]
        public async Task<ActionResult<IApiResult<IEnumerable<StaffService>>>> GetStaffServicesAsync(int id)
        {
            try
            {
                var services = await _staffRepository.GetStaffServicesAsync(TenantId, id);
                return Success(services);
            }
            catch (Exception ex)
            {
                return Error<IEnumerable<StaffService>>(ex.Message);
            }
        }

        [HttpPost("{id}/services")]
        public async Task<ActionResult<IApiResult<bool>>> AssignServiceToStaffAsync(int id, [FromBody] int serviceId)
        {
            try
            {
                var success = await _staffRepository.AssignServiceToStaffAsync(TenantId, id, serviceId, UserId);
                if (success)
                    return Success(success, "Service assigned to staff member successfully");
                
                return Error<bool>("Failed to assign service to staff member");
            }
            catch (Exception ex)
            {
                return Error<bool>(ex.Message);
            }
        }

        [HttpDelete("{staffId}/services/{serviceId}")]
        public async Task<ActionResult<IApiResult>> RemoveServiceFromStaffAsync(int staffId, int serviceId)
        {
            try
            {
                var success = await _staffRepository.RemoveServiceFromStaffAsync(TenantId, staffId, serviceId, UserId);
                if (success)
                    return Success("Service removed from staff member successfully");
                
                return Error("Failed to remove service from staff member");
            }
            catch (Exception ex)
            {
                return Error(ex.Message);
            }
        }

        [HttpGet("search")]
        public async Task<ActionResult<IApiResult<IEnumerable<Staff>>>> SearchStaffAsync([FromQuery] string searchTerm)
        {
            try
            {
                // For now, return active staff filtered by name
                var allStaff = await _staffRepository.GetActiveStaffAsync(TenantId);
                var filteredStaff = allStaff.Where(s => 
                    s.FirstName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    s.LastName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    s.Email.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
                return Success(filteredStaff);
            }
            catch (Exception ex)
            {
                return Error<IEnumerable<Staff>>(ex.Message);
            }
        }

        [HttpPost("{id}/toggle-active")]
        public async Task<ActionResult<IApiResult<Staff>>> ToggleStaffActiveAsync(int id)
        {
            try
            {
                var staff = await _staffRepository.GetByIdAsync(id, TenantId);
                if (staff == null)
                    return NotFound<Staff>("Staff member not found");

                staff.IsActive = !staff.IsActive;
                staff.ModifiedBy = UserId;
                staff.ModifiedOn = DateTime.UtcNow;

                var success = await _staffRepository.UpdateAsync(staff);
                if (success)
                    return Success(staff, $"Staff member {(staff.IsActive ? "activated" : "deactivated")} successfully");
                
                return Error<Staff>("Failed to toggle staff status");
            }
            catch (Exception ex)
            {
                return Error<Staff>(ex.Message);
            }
        }

        [HttpGet("{id}/performance")]
        public async Task<ActionResult<IApiResult<object>>> GetStaffPerformanceAsync(int id, [FromQuery] string? startDate = null, [FromQuery] string? endDate = null)
        {
            try
            {
                var start = !string.IsNullOrEmpty(startDate) ? DateTime.Parse(startDate) : DateTime.Today.AddDays(-30);
                var end = !string.IsNullOrEmpty(endDate) ? DateTime.Parse(endDate) : DateTime.Today;

                // This would integrate with booking/visit repositories to get performance metrics
                var performance = new
                {
                    StaffId = id,
                    Period = new { Start = start, End = end },
                    TotalBookings = 0,
                    CompletedServices = 0,
                    Revenue = 0m,
                    AverageRating = 0.0,
                    ClientRetentionRate = 0.0
                };

                return Success<object>(performance);
            }
            catch (Exception ex)
            {
                return Error<object>(ex.Message);
            }
        }
    }
}