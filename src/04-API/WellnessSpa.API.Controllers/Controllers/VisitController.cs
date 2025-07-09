using Microsoft.AspNetCore.Mvc;
using WellnessSpa.API.Controllers.Base;
using WellnessSpa.API.Controllers.Common;
using WellnessSpa.API.Interfaces.Common;
using WellnessSpa.API.Interfaces.Controllers;
using WellnessSpa.Core.Entities.Bookings;
using WellnessSpa.Core.Interfaces.Business;

namespace WellnessSpa.API.Controllers.Controllers
{
    [Route("api/v{version:apiVersion}/visits")]
    public class VisitController : BaseController
    {
        private readonly IVisitService _visitService;

        public VisitController(IVisitService visitService)
        {
            _visitService = visitService;
        }

        [HttpPost]
        public async Task<ActionResult<IApiResult<Visit>>> CreateVisitAsync(Visit visit)
        {
            try
            {
                visit.TenantId = TenantId;
                visit.CreatedBy = UserId;
                var result = await _visitService.CreateVisitAsync(visit);
                return Success(result, "Visit created successfully");
            }
            catch (Exception ex)
            {
                return Error<Visit>(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<IApiResult<Visit>>> GetVisitAsync(int id)
        {
            try
            {
                var result = await _visitService.GetVisitByIdAsync(id, TenantId);
                if (result == null)
                    return NotFound<Visit>("Visit not found");
                
                return Success(result);
            }
            catch (Exception ex)
            {
                return Error<Visit>(ex.Message);
            }
        }

        [HttpGet]
        public async Task<ActionResult<IPaginatedResult<Visit>>> GetVisitsAsync(int page = 1, int size = 10)
        {
            try
            {
                var (visits, totalCount) = await _visitService.GetVisitsAsync(TenantId, page, size);
                return Paginated(visits, page, size, totalCount);
            }
            catch (Exception ex)
            {
                return BadRequest(PaginatedResult<Visit>.ErrorResult(ex.Message));
            }
        }

        [HttpGet("today")]
        public async Task<ActionResult<IApiResult<IEnumerable<Visit>>>> GetTodaysVisitsAsync()
        {
            try
            {
                var result = await _visitService.GetTodaysVisitsAsync(TenantId);
                return Success(result);
            }
            catch (Exception ex)
            {
                return Error<IEnumerable<Visit>>(ex.Message);
            }
        }

        [HttpGet("active")]
        public async Task<ActionResult<IApiResult<IEnumerable<Visit>>>> GetActiveVisitsAsync()
        {
            try
            {
                var result = await _visitService.GetActiveVisitsAsync(TenantId);
                return Success(result);
            }
            catch (Exception ex)
            {
                return Error<IEnumerable<Visit>>(ex.Message);
            }
        }

        [HttpGet("client/{clientId}")]
        public async Task<ActionResult<IApiResult<IEnumerable<Visit>>>> GetVisitsByClientAsync(int clientId)
        {
            try
            {
                var result = await _visitService.GetVisitsByClientAsync(clientId, TenantId);
                return Success(result);
            }
            catch (Exception ex)
            {
                return Error<IEnumerable<Visit>>(ex.Message);
            }
        }

        [HttpGet("staff/{staffId}")]
        public async Task<ActionResult<IApiResult<IEnumerable<Visit>>>> GetVisitsByStaffAsync(int staffId)
        {
            try
            {
                var result = await _visitService.GetVisitsByStaffAsync(staffId, TenantId);
                return Success(result);
            }
            catch (Exception ex)
            {
                return Error<IEnumerable<Visit>>(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<IApiResult<Visit>>> UpdateVisitAsync(int id, Visit visit)
        {
            try
            {
                visit.VisitId = id;
                visit.TenantId = TenantId;
                visit.ModifiedBy = UserId;
                var result = await _visitService.UpdateVisitAsync(visit);
                return Success(result, "Visit updated successfully");
            }
            catch (Exception ex)
            {
                return Error<Visit>(ex.Message);
            }
        }

        [HttpPatch("{id}/status")]
        public async Task<ActionResult<IApiResult>> UpdateVisitStatusAsync(int id, [FromBody] int status)
        {
            try
            {
                await _visitService.UpdateVisitStatusAsync(id, (WellnessSpa.Core.Entities.Enums.VisitStatus)status, TenantId, UserId);
                return Success("Visit status updated successfully");
            }
            catch (Exception ex)
            {
                return Error(ex.Message);
            }
        }

        [HttpPost("check-in/{bookingId}")]
        public async Task<ActionResult<IApiResult<Visit>>> CheckInVisitAsync(int bookingId)
        {
            try
            {
                var result = await _visitService.CheckInClientAsync(bookingId, TenantId, UserId);
                return Success(result, "Client checked in successfully");
            }
            catch (Exception ex)
            {
                return Error<Visit>(ex.Message);
            }
        }

        [HttpPost("{id}/complete")]
        public async Task<ActionResult<IApiResult>> CompleteVisitAsync(int id)
        {
            try
            {
                var result = await _visitService.CompleteVisitAsync(id, "", TenantId, UserId);
                return Success("Visit completed successfully");
            }
            catch (Exception ex)
            {
                return Error(ex.Message);
            }
        }

        [HttpGet("{id}/notes")]
        public async Task<ActionResult<IApiResult<IEnumerable<VisitNote>>>> GetVisitNotesAsync(int id)
        {
            try
            {
                var result = await _visitService.GetVisitNotesAsync(id);
                return Success(result);
            }
            catch (Exception ex)
            {
                return Error<IEnumerable<VisitNote>>(ex.Message);
            }
        }

        [HttpPost("{id}/notes")]
        public async Task<ActionResult<IApiResult<VisitNote>>> AddVisitNoteAsync(int id, VisitNote note)
        {
            try
            {
                note.VisitId = id;
                note.CreatedBy = UserId;
                var result = await _visitService.AddVisitNoteAsync(note);
                return Success(result, "Visit note added successfully");
            }
            catch (Exception ex)
            {
                return Error<VisitNote>(ex.Message);
            }
        }

        [HttpPost("walk-in")]
        public async Task<ActionResult<IApiResult<Visit>>> CreateWalkInVisitAsync([FromBody] WalkInRequest request)
        {
            try
            {
                // Create Visit object from the request
                var visit = new Visit
                {
                    TenantId = TenantId,
                    CreatedBy = UserId,
                    ServiceId = request.ServiceId,
                    StaffId = request.StaffId,
                    // For walk-ins, we'll need to handle client creation separately
                    // or assume a default client ID for walk-ins
                };

                var result = await _visitService.CreateWalkInVisitAsync(visit);
                return Success(result, "Walk-in visit created successfully");
            }
            catch (Exception ex)
            {
                return Error<Visit>(ex.Message);
            }
        }

        [HttpPost("{id}/start")]
        public async Task<ActionResult<IApiResult>> StartServiceAsync(int id)
        {
            try
            {
                var result = await _visitService.StartServiceAsync(id, TenantId, UserId);
                return Success("Service started successfully");
            }
            catch (Exception ex)
            {
                return Error(ex.Message);
            }
        }

        [HttpPost("{id}/checkout")]
        public async Task<ActionResult<IApiResult>> CheckOutClientAsync(int id)
        {
            try
            {
                var result = await _visitService.CheckOutClientAsync(id, TenantId, UserId);
                return Success("Client checked out successfully");
            }
            catch (Exception ex)
            {
                return Error(ex.Message);
            }
        }
    }

    public class WalkInRequest
    {
        public string ClientName { get; set; } = string.Empty;
        public string ClientEmail { get; set; } = string.Empty;
        public string ClientPhone { get; set; } = string.Empty;
        public int ServiceId { get; set; }
        public int StaffId { get; set; }
    }
}