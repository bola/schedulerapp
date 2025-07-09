using Microsoft.AspNetCore.Mvc;
using WellnessSpa.API.Interfaces.Common;
using WellnessSpa.Core.Entities.Bookings;

namespace WellnessSpa.API.Interfaces.Controllers
{
    public interface IVisitController
    {
        Task<ActionResult<IApiResult<Visit>>> CreateVisitAsync(Visit visit);
        Task<ActionResult<IApiResult<Visit>>> GetVisitAsync(int id);
        Task<ActionResult<IPaginatedResult<Visit>>> GetVisitsAsync(int page = 1, int size = 10);
        Task<ActionResult<IApiResult<IEnumerable<Visit>>>> GetTodaysVisitsAsync();
        Task<ActionResult<IApiResult<IEnumerable<Visit>>>> GetActiveVisitsAsync();
        Task<ActionResult<IApiResult<IEnumerable<Visit>>>> GetVisitsByClientAsync(int clientId);
        Task<ActionResult<IApiResult<IEnumerable<Visit>>>> GetVisitsByStaffAsync(int staffId);
        Task<ActionResult<IApiResult<Visit>>> UpdateVisitAsync(int id, Visit visit);
        Task<ActionResult<IApiResult>> UpdateVisitStatusAsync(int id, int status);
        Task<ActionResult<IApiResult<Visit>>> CheckInVisitAsync(int bookingId);
        Task<ActionResult<IApiResult>> CompleteVisitAsync(int id);
        Task<ActionResult<IApiResult<IEnumerable<VisitNote>>>> GetVisitNotesAsync(int id);
        Task<ActionResult<IApiResult<VisitNote>>> AddVisitNoteAsync(int id, VisitNote note);
    }
}