using System;
using WellnessSpa.Core.Entities.Base;
using WellnessSpa.Core.Entities.Identity;

namespace WellnessSpa.Core.Entities.Payments
{
    public class Refund : BaseEntity, ITenantEntity
    {
        public int RefundId { get; set; }
        public int TenantId { get; set; }
        public int OriginalPaymentId { get; set; }
        public decimal Amount { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string RefundMethod { get; set; } = string.Empty; // Same as original, Cash, Transfer
        public DateTime RefundDate { get; set; }
        public string ProcessedBy { get; set; } = string.Empty;
        public string RefundStatus { get; set; } = "Pending"; // Pending, Completed, Failed
        public string Notes { get; set; } = string.Empty;
        public string? TransactionId { get; set; }
        
        // Navigation properties
        public virtual Tenant? Tenant { get; set; }
        public virtual Payment? OriginalPayment { get; set; }
    }
}