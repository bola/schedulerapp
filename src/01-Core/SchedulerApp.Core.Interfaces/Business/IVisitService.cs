using WellnessSpa.Core.Entities.Bookings;
using WellnessSpa.Core.Entities.Enums;

namespace WellnessSpa.Core.Interfaces.Business
{
    public interface IVisitService
    {
        Task<Visit> CreateVisitAsync(Visit visit);
        Task<Visit> CheckInClientAsync(int bookingId, int tenantId, string checkedInBy);
        Task<Visit> CreateWalkInVisitAsync(Visit visit);
        Task<Visit?> GetVisitByIdAsync(int visitId, int tenantId);
        Task<(IEnumerable<Visit> visits, int totalCount)> GetVisitsAsync(int tenantId, int page, int size);
        Task<IEnumerable<Visit>> GetTodaysVisitsAsync(int tenantId);
        Task<IEnumerable<Visit>> GetActiveVisitsAsync(int tenantId);
        Task<IEnumerable<Visit>> GetVisitsByStatusAsync(VisitStatus status, int tenantId);
        Task<IEnumerable<Visit>> GetVisitsByClientAsync(int clientId, int tenantId);
        Task<IEnumerable<Visit>> GetVisitsByStaffAsync(int staffId, int tenantId);
        Task<Visit> UpdateVisitAsync(Visit visit);
        Task<bool> UpdateVisitStatusAsync(int visitId, VisitStatus status, int tenantId, string modifiedBy);
        Task<bool> CompleteVisitAsync(int visitId, string notes, int tenantId, string modifiedBy);
        Task<bool> CheckOutClientAsync(int visitId, int tenantId, string modifiedBy);
        Task<bool> StartServiceAsync(int visitId, int tenantId, string modifiedBy);
        Task<bool> CompleteServiceAsync(int visitId, string notes, int tenantId, string modifiedBy);
        Task<bool> MarkNoShowAsync(int visitId, int tenantId, string modifiedBy);
        Task<bool> UpdatePaymentStatusAsync(int visitId, PaymentStatus paymentStatus, int tenantId, string modifiedBy);
        Task<VisitNote> AddVisitNoteAsync(VisitNote note);
        Task<IEnumerable<VisitNote>> GetVisitNotesAsync(int visitId);
    }
}