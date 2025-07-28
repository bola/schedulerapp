using WellnessSpa.Core.Entities.Bookings;
using WellnessSpa.Core.Entities.Enums;
using WellnessSpa.Core.Interfaces.Business;
using WellnessSpa.Data.Interfaces;

namespace WellnessSpa.Business.Services
{
    public class VisitService : IVisitService
    {
        private readonly IVisitRepository _visitRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly IClientRepository _clientRepository;

        public VisitService(
            IVisitRepository visitRepository,
            IBookingRepository bookingRepository,
            IClientRepository clientRepository)
        {
            _visitRepository = visitRepository;
            _bookingRepository = bookingRepository;
            _clientRepository = clientRepository;
        }

        public async Task<Visit> CreateVisitAsync(Visit visit)
        {
            visit.CreatedOn = DateTime.UtcNow;
            visit.ModifiedOn = DateTime.UtcNow;
            visit.Status = 1; // Active
            
            return await _visitRepository.CreateAsync(visit);
        }

        public async Task<Visit> CheckInClientAsync(int bookingId, int tenantId, string checkedInBy)
        {
            // Get the booking
            var booking = await _bookingRepository.GetByIdAsync(bookingId, tenantId);
            if (booking == null)
                throw new ArgumentException("Booking not found");

            // Check if visit already exists for this booking
            var existingVisit = await _visitRepository.GetByBookingIdAsync(tenantId, bookingId);
            if (existingVisit != null)
                throw new InvalidOperationException("Visit already exists for this booking");

            // Create visit from booking
            var visit = new Visit
            {
                TenantId = tenantId,
                BookingId = bookingId,
                ClientId = booking.ClientId,
                ServiceId = booking.ServiceId,
                StaffId = booking.StaffId,
                ResourceId = booking.ResourceId,
                ScheduledDate = booking.BookingDate,
                ScheduledStartTime = booking.StartTime,
                ScheduledEndTime = booking.EndTime,
                ActualStartTime = null,
                ActualEndTime = null,
                VisitStatus = VisitStatus.CheckedIn,
                PaymentStatus = PaymentStatus.Pending,
                CheckInTime = DateTime.UtcNow,
                Notes = $"Client checked in at {DateTime.UtcNow:HH:mm}",
                CreatedOn = DateTime.UtcNow,
                CreatedBy = checkedInBy,
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = checkedInBy,
                Status = 1
            };

            // Update booking status to confirmed
            booking.BookingStatus = BookingStatus.Confirmed;
            booking.ModifiedOn = DateTime.UtcNow;
            booking.ModifiedBy = checkedInBy;
            await _bookingRepository.UpdateAsync(booking);

            return await _visitRepository.CreateAsync(visit);
        }

        public async Task<Visit> CreateWalkInVisitAsync(Visit visit)
        {
            // Validate client exists
            var client = await _clientRepository.GetByIdAsync(visit.ClientId, visit.TenantId);
            if (client == null)
                throw new ArgumentException("Client not found");

            // Set visit properties for walk-in
            visit.BookingId = null; // No booking for walk-ins
            visit.VisitStatus = VisitStatus.CheckedIn;
            visit.PaymentStatus = PaymentStatus.Pending;
            visit.CheckInTime = DateTime.UtcNow;
            visit.ScheduledDate = DateTime.UtcNow.Date;
            visit.ScheduledStartTime = DateTime.UtcNow.ToString("HH:mm");
            visit.CreatedOn = DateTime.UtcNow;
            visit.ModifiedOn = DateTime.UtcNow;
            visit.Status = 1;

            if (string.IsNullOrEmpty(visit.Notes))
            {
                visit.Notes = $"Walk-in client checked in at {DateTime.UtcNow:HH:mm}";
            }

            return await _visitRepository.CreateAsync(visit);
        }

        public async Task<Visit?> GetVisitByIdAsync(int visitId, int tenantId)
        {
            return await _visitRepository.GetByIdAsync(visitId, tenantId);
        }

        public async Task<IEnumerable<Visit>> GetTodaysVisitsAsync(int tenantId)
        {
            return await _visitRepository.GetByDateAsync(tenantId, DateTime.UtcNow.Date);
        }

        public async Task<IEnumerable<Visit>> GetVisitsByStatusAsync(VisitStatus status, int tenantId)
        {
            return await _visitRepository.GetByStatusAsync(tenantId, (int)status);
        }

        public async Task<bool> StartServiceAsync(int visitId, int tenantId, string modifiedBy)
        {
            var visit = await _visitRepository.GetByIdAsync(visitId, tenantId);
            if (visit == null) return false;

            // Can only start service if checked in
            if (visit.VisitStatus != VisitStatus.CheckedIn)
                throw new InvalidOperationException("Service can only be started for checked-in visits");

            visit.VisitStatus = VisitStatus.InProgress;
            visit.ActualStartTime = DateTime.UtcNow;
            visit.ModifiedOn = DateTime.UtcNow;
            visit.ModifiedBy = modifiedBy;

            // Add service start note
            var startNote = new VisitNote
            {
                VisitId = visitId,
                NoteType = "Service Start",
                Content = $"Service started at {DateTime.UtcNow:HH:mm}",
                CreatedOn = DateTime.UtcNow,
                CreatedBy = modifiedBy,
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = modifiedBy,
                Status = 1
            };

            await _visitRepository.AddVisitNoteAsync(startNote);
            return await _visitRepository.UpdateAsync(visit);
        }

        public async Task<bool> CompleteServiceAsync(int visitId, string notes, int tenantId, string modifiedBy)
        {
            var visit = await _visitRepository.GetByIdAsync(visitId, tenantId);
            if (visit == null) return false;

            // Can only complete service if in progress
            if (visit.VisitStatus != VisitStatus.InProgress)
                throw new InvalidOperationException("Service can only be completed for in-progress visits");

            visit.VisitStatus = VisitStatus.Completed;
            visit.ActualEndTime = DateTime.UtcNow;
            visit.ModifiedOn = DateTime.UtcNow;
            visit.ModifiedBy = modifiedBy;

            // Add completion note
            var completionNote = new VisitNote
            {
                VisitId = visitId,
                NoteType = "Service Completion",
                Content = $"Service completed at {DateTime.UtcNow:HH:mm}. {notes}",
                CreatedOn = DateTime.UtcNow,
                CreatedBy = modifiedBy,
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = modifiedBy,
                Status = 1
            };

            await _visitRepository.AddVisitNoteAsync(completionNote);
            return await _visitRepository.UpdateAsync(visit);
        }

        public async Task<bool> MarkNoShowAsync(int visitId, int tenantId, string modifiedBy)
        {
            var visit = await _visitRepository.GetByIdAsync(visitId, tenantId);
            if (visit == null) return false;

            visit.VisitStatus = VisitStatus.NoShow;
            visit.ModifiedOn = DateTime.UtcNow;
            visit.ModifiedBy = modifiedBy;

            // Add no-show note
            var noShowNote = new VisitNote
            {
                VisitId = visitId,
                NoteType = "No Show",
                Content = $"Client marked as no-show at {DateTime.UtcNow:HH:mm}",
                CreatedOn = DateTime.UtcNow,
                CreatedBy = modifiedBy,
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = modifiedBy,
                Status = 1
            };

            await _visitRepository.AddVisitNoteAsync(noShowNote);
            return await _visitRepository.UpdateAsync(visit);
        }

        public async Task<bool> UpdatePaymentStatusAsync(int visitId, PaymentStatus paymentStatus, int tenantId, string modifiedBy)
        {
            var visit = await _visitRepository.GetByIdAsync(visitId, tenantId);
            if (visit == null) return false;

            visit.PaymentStatus = paymentStatus;
            visit.ModifiedOn = DateTime.UtcNow;
            visit.ModifiedBy = modifiedBy;

            // Add payment status note
            var paymentNote = new VisitNote
            {
                VisitId = visitId,
                NoteType = "Payment Status",
                Content = $"Payment status updated to {paymentStatus} at {DateTime.UtcNow:HH:mm}",
                CreatedOn = DateTime.UtcNow,
                CreatedBy = modifiedBy,
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = modifiedBy,
                Status = 1
            };

            await _visitRepository.AddVisitNoteAsync(paymentNote);
            return await _visitRepository.UpdateAsync(visit);
        }

        public async Task<VisitNote> AddVisitNoteAsync(VisitNote note)
        {
            note.CreatedOn = DateTime.UtcNow;
            note.ModifiedOn = DateTime.UtcNow;
            note.Status = 1;

            return await _visitRepository.AddVisitNoteAsync(note);
        }

        public async Task<IEnumerable<VisitNote>> GetVisitNotesAsync(int visitId)
        {
            return await _visitRepository.GetVisitNotesAsync(visitId);
        }

        public async Task<bool> UpdateVisitStatusAsync(int visitId, VisitStatus newStatus, int tenantId, string modifiedBy, string? notes = null)
        {
            var visit = await _visitRepository.GetByIdAsync(visitId, tenantId);
            if (visit == null) return false;

            var oldStatus = visit.VisitStatus;
            
            // Validate status transitions
            if (!IsValidStatusTransition(oldStatus, newStatus))
                throw new InvalidOperationException($"Invalid status transition from {oldStatus} to {newStatus}");

            visit.VisitStatus = newStatus;
            visit.ModifiedOn = DateTime.UtcNow;
            visit.ModifiedBy = modifiedBy;

            // Update specific time fields based on status
            switch (newStatus)
            {
                case VisitStatus.InProgress:
                    visit.ActualStartTime = DateTime.UtcNow;
                    break;
                case VisitStatus.Completed:
                    visit.ActualEndTime = DateTime.UtcNow;
                    break;
            }

            // Add status change note
            var statusNote = new VisitNote
            {
                VisitId = visitId,
                NoteType = "Status Change",
                Content = $"Status changed from {oldStatus} to {newStatus} at {DateTime.UtcNow:HH:mm}. {notes}",
                CreatedOn = DateTime.UtcNow,
                CreatedBy = modifiedBy,
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = modifiedBy,
                Status = 1
            };

            await _visitRepository.AddVisitNoteAsync(statusNote);
            return await _visitRepository.UpdateAsync(visit);
        }

        public async Task<bool> AddServiceDeliveryNoteAsync(int visitId, string serviceNote, int tenantId, string createdBy)
        {
            var visit = await _visitRepository.GetByIdAsync(visitId, tenantId);
            if (visit == null) return false;

            var deliveryNote = new VisitNote
            {
                VisitId = visitId,
                NoteType = "Service Delivery",
                Content = serviceNote,
                CreatedOn = DateTime.UtcNow,
                CreatedBy = createdBy,
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = createdBy,
                Status = 1
            };

            await _visitRepository.AddVisitNoteAsync(deliveryNote);
            return true;
        }

        public async Task<IEnumerable<Visit>> GetVisitsByClientAsync(int clientId, int tenantId)
        {
            return await _visitRepository.GetByClientIdAsync(tenantId, clientId);
        }

        public async Task<IEnumerable<Visit>> GetVisitsByStaffAsync(int staffId, int tenantId)
        {
            return await _visitRepository.GetByStaffIdAsync(tenantId, staffId);
        }

        public async Task<IEnumerable<Visit>> GetVisitsForDateRangeAsync(DateTime startDate, DateTime endDate, int tenantId)
        {
            return await _visitRepository.GetByDateRangeAsync(tenantId, startDate, endDate);
        }

        public async Task<IEnumerable<Visit>> GetActiveVisitsAsync(int tenantId)
        {
            return await _visitRepository.GetActiveVisitsAsync(tenantId);
        }

        public async Task<bool> CheckOutClientAsync(int visitId, int tenantId, string modifiedBy, string? notes = null)
        {
            var visit = await _visitRepository.GetByIdAsync(visitId, tenantId);
            if (visit == null) return false;

            // Can only check out completed visits
            if (visit.VisitStatus != VisitStatus.Completed)
                throw new InvalidOperationException("Only completed visits can be checked out");

            visit.CheckOutTime = DateTime.UtcNow;
            visit.ModifiedOn = DateTime.UtcNow;
            visit.ModifiedBy = modifiedBy;

            // Add checkout note
            var checkoutNote = new VisitNote
            {
                VisitId = visitId,
                NoteType = "Check Out",
                Content = $"Client checked out at {DateTime.UtcNow:HH:mm}. {notes}",
                CreatedOn = DateTime.UtcNow,
                CreatedBy = modifiedBy,
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = modifiedBy,
                Status = 1
            };

            await _visitRepository.AddVisitNoteAsync(checkoutNote);
            return await _visitRepository.UpdateAsync(visit);
        }

        public async Task<(IEnumerable<Visit> visits, int totalCount)> GetVisitsAsync(int tenantId, int page, int size)
        {
            var allVisits = await _visitRepository.GetAllAsync(tenantId);
            var totalCount = allVisits.Count();
            var pagedVisits = allVisits.Skip((page - 1) * size).Take(size);
            return (pagedVisits, totalCount);
        }

        public async Task<Visit> UpdateVisitAsync(Visit visit)
        {
            visit.ModifiedOn = DateTime.UtcNow;
            await _visitRepository.UpdateAsync(visit);
            return visit;
        }

        public async Task<bool> CompleteVisitAsync(int visitId, string notes, int tenantId, string modifiedBy)
        {
            var visit = await _visitRepository.GetByIdAsync(visitId, tenantId);
            if (visit == null) return false;

            visit.VisitStatus = VisitStatus.Completed;
            visit.CheckOutTime = DateTime.UtcNow;
            visit.ModifiedOn = DateTime.UtcNow;
            visit.ModifiedBy = modifiedBy;

            // Add completion note
            if (!string.IsNullOrEmpty(notes))
            {
                var note = new VisitNote
                {
                    VisitId = visitId,
                    NoteType = "Completion",
                    Content = notes,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = modifiedBy,
                    ModifiedOn = DateTime.UtcNow,
                    ModifiedBy = modifiedBy,
                    Status = 1
                };
                await _visitRepository.AddVisitNoteAsync(note);
            }

            return await _visitRepository.UpdateAsync(visit);
        }

        public async Task<bool> CheckOutClientAsync(int visitId, int tenantId, string modifiedBy)
        {
            return await CheckOutClientAsync(visitId, tenantId, modifiedBy, null);
        }

        public async Task<bool> UpdateVisitStatusAsync(int visitId, VisitStatus status, int tenantId, string modifiedBy)
        {
            return await UpdateVisitStatusAsync(visitId, status, tenantId, modifiedBy, null);
        }

        private bool IsValidStatusTransition(VisitStatus currentStatus, VisitStatus newStatus)
        {
            return currentStatus switch
            {
                VisitStatus.Scheduled => newStatus is VisitStatus.CheckedIn or VisitStatus.NoShow or VisitStatus.Cancelled,
                VisitStatus.CheckedIn => newStatus is VisitStatus.InProgress or VisitStatus.NoShow or VisitStatus.Cancelled,
                VisitStatus.InProgress => newStatus is VisitStatus.Completed or VisitStatus.Cancelled,
                VisitStatus.Completed => newStatus is VisitStatus.Cancelled,
                VisitStatus.NoShow => newStatus is VisitStatus.Cancelled,
                VisitStatus.Cancelled => false, // Cannot transition from cancelled
                _ => false
            };
        }
    }
}