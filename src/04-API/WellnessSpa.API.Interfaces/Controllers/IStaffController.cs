using Microsoft.AspNetCore.Mvc;
using WellnessSpa.API.Interfaces.Common;
using WellnessSpa.Core.Entities.Staff;

namespace WellnessSpa.API.Interfaces.Controllers
{
    public interface IStaffController
    {
        Task<ActionResult<IApiResult<Staff>>> CreateStaffAsync(Staff staff);
        Task<ActionResult<IApiResult<Staff>>> GetStaffAsync(int id);
        Task<ActionResult<IPaginatedResult<Staff>>> GetStaffAsync(int page = 1, int size = 10);
        Task<ActionResult<IApiResult<IEnumerable<Staff>>>> GetActiveStaffAsync();
        Task<ActionResult<IApiResult<IEnumerable<Staff>>>> GetStaffByServiceAsync(int serviceId);
        Task<ActionResult<IApiResult<Staff>>> UpdateStaffAsync(int id, Staff staff);
        Task<ActionResult<IApiResult>> DeleteStaffAsync(int id);
        Task<ActionResult<IApiResult<IEnumerable<StaffAvailability>>>> GetStaffAvailabilityAsync(int id);
        Task<ActionResult<IApiResult<StaffAvailability>>> UpdateStaffAvailabilityAsync(int id, StaffAvailability availability);
        Task<ActionResult<IApiResult<IEnumerable<StaffService>>>> GetStaffServicesAsync(int id);
        Task<ActionResult<IApiResult>> AssignServiceToStaffAsync(int staffId, int serviceId);
        Task<ActionResult<IApiResult>> RemoveServiceFromStaffAsync(int staffId, int serviceId);
        Task<ActionResult<IApiResult<IEnumerable<Staff>>>> GetAvailableStaffAsync(DateTime date, TimeSpan startTime, TimeSpan endTime);
    }
}