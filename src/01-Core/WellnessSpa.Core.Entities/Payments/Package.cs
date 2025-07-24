using System;
using WellnessSpa.Core.Entities.Base;
using WellnessSpa.Core.Entities.Identity;

namespace WellnessSpa.Core.Entities.Payments
{
    public class Package : BaseEntity, ITenantEntity
    {
        public int PackageId { get; set; }
        public int TenantId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int TotalSessions { get; set; }
        public decimal Price { get; set; }
        public int ValidityDays { get; set; } = 365;
        public string ServiceIds { get; set; } = "[]"; // JSON array of compatible service IDs
        public decimal DiscountPercentage { get; set; } = 0;
        public bool IsActive { get; set; } = true;
        public bool IsUnlimited { get; set; } = false;
        public int DisplayOrder { get; set; } = 0;
        
        // Navigation properties
        public virtual Tenant? Tenant { get; set; }
        public virtual ICollection<ClientPackage>? ClientPackages { get; set; }
        public virtual ICollection<Payment>? Payments { get; set; }
    }
}