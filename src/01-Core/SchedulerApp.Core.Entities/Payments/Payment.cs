using System;
using WellnessSpa.Core.Entities.Base;
using WellnessSpa.Core.Entities.Enums;

namespace WellnessSpa.Core.Entities.Payments
{
    public class Payment : BaseEntity, ITenantEntity
    {
        public int PaymentId { get; set; }
        public int TenantId { get; set; }
        public int ClientId { get; set; }
        public int? BookingId { get; set; }
        public int? VisitId { get; set; }
        public decimal Amount { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public string PaymentType { get; set; } = string.Empty; // single_session, package, quick_sale
        public int? PackageId { get; set; }
        public string? TransactionId { get; set; }
        public string? ReferenceNumber { get; set; }
        public string PaymentReference { get; set; } = string.Empty;
        public DateTime PaymentDate { get; set; }
        public string Notes { get; set; } = string.Empty;
        public string? ReceiptUrl { get; set; }
        public decimal ProcessingFee { get; set; } = 0;
        public decimal NetAmount { get; set; }
        
        // Navigation properties
        public virtual Identity.Tenant? Tenant { get; set; }
        public virtual Clients.Client? Client { get; set; }
        public virtual Bookings.Booking? Booking { get; set; }
        public virtual Bookings.Visit? Visit { get; set; }
        public virtual Package? Package { get; set; }
    }
}