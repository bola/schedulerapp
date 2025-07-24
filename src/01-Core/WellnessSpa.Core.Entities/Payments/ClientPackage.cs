using System;
using WellnessSpa.Core.Entities.Base;

namespace WellnessSpa.Core.Entities.Payments
{
    public class ClientPackage : BaseEntity
    {
        public int ClientPackageId { get; set; }
        public int ClientId { get; set; }
        public int PackageId { get; set; }
        public int RemainingCredits { get; set; }
        public int TotalCredits { get; set; }
        public DateTime PurchaseDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool IsActive { get; set; } = true;
        public int? PaymentId { get; set; }
        
        // Navigation properties
        public virtual Clients.Client? Client { get; set; }
        public virtual Package? Package { get; set; }
        public virtual Payment? Payment { get; set; }
        public virtual ICollection<PackageUsage>? PackageUsages { get; set; }
    }
}