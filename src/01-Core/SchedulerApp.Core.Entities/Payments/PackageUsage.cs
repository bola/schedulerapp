using System;
using WellnessSpa.Core.Entities.Base;

namespace WellnessSpa.Core.Entities.Payments
{
    public class PackageUsage : BaseEntity
    {
        public int UsageId { get; set; }
        public int ClientPackageId { get; set; }
        public int VisitId { get; set; }
        public int CreditsUsed { get; set; } = 1;
        public DateTime UsageDate { get; set; }
        public string Notes { get; set; } = string.Empty;
        
        // Navigation properties
        public virtual ClientPackage? ClientPackage { get; set; }
        public virtual Bookings.Visit? Visit { get; set; }
    }
}