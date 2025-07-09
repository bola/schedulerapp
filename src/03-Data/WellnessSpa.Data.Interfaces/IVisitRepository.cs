using WellnessSpa.Core.Entities.Bookings;
using WellnessSpa.Data.Interfaces.Base;

namespace WellnessSpa.Data.Interfaces
{
    public interface IVisitRepository : IRepository<Visit>
    {
        Task<IEnumerable<Visit>> GetByClientIdAsync(int tenantId, int clientId);
        Task<IEnumerable<Visit>> GetByStaffIdAsync(int tenantId, int staffId);
        Task<IEnumerable<Visit>> GetByDateRangeAsync(int tenantId, DateTime startDate, DateTime endDate);
        Task<IEnumerable<Visit>> GetByStatusAsync(int tenantId, int status);
        Task<IEnumerable<Visit>> GetByDateAsync(int tenantId, DateTime date);
        Task<Visit?> GetByBookingIdAsync(int tenantId, int bookingId);
        Task<IEnumerable<Visit>> GetTodaysVisitsAsync(int tenantId);
        Task<IEnumerable<Visit>> GetActiveVisitsAsync(int tenantId);
        Task<IEnumerable<VisitNote>> GetVisitNotesAsync(int tenantId, int visitId);
        Task<IEnumerable<VisitNote>> GetVisitNotesAsync(int visitId);
        Task<VisitNote> AddVisitNoteAsync(VisitNote note);
        Task<IEnumerable<VisitService>> GetVisitServicesAsync(int tenantId, int visitId);
    }
}