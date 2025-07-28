using System;
using WellnessSpa.Core.Entities.Base;
using WellnessSpa.Core.Entities.Enums;

namespace WellnessSpa.Core.Entities.Bookings
{
    public class Visit : BaseEntity, ITenantEntity
    {
        public int VisitId { get; set; }
        public int TenantId { get; set; }
        public int? BookingId { get; set; } // Optional for walk-ins
        public int ClientId { get; set; }
        public int ServiceId { get; set; }
        public int StaffId { get; set; }
        public int? ResourceId { get; set; }
        public VisitStatus VisitStatus { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public DateTime ScheduledDate { get; set; }
        public string ScheduledStartTime { get; set; } = string.Empty;
        public string ScheduledEndTime { get; set; } = string.Empty;
        public DateTime? ActualStartTime { get; set; }
        public DateTime? ActualEndTime { get; set; }
        public string Notes { get; set; } = string.Empty;
        public PaymentStatus PaymentStatus { get; set; }
        public PaymentMethod? PaymentMethod { get; set; }
        public decimal ActualPrice { get; set; }
        public string? ReceiptUrl { get; set; } // For bank transfer receipts
        public string? ConfirmedBy { get; set; }
        public DateTime? ConfirmedAt { get; set; }
        public bool IsWalkIn { get; set; } = false;
        
        // Navigation properties
        public virtual Booking? Booking { get; set; }
        public virtual Clients.Client? Client { get; set; }
        public virtual Services.Service? Service { get; set; }
        public virtual Staff.Staff? Staff { get; set; }
        public virtual Services.Resource? Resource { get; set; }
        public virtual ICollection<VisitNote>? VisitNotes { get; set; }
        public virtual ICollection<VisitService>? VisitServices { get; set; }
    }
}