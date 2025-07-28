using System;
using WellnessSpa.Core.Entities.Base;
using WellnessSpa.Core.Entities.Identity;

namespace WellnessSpa.Core.Entities.Inventory
{
    public class Supplier : BaseEntity, ITenantEntity
    {
        public int SupplierId { get; set; }
        public int TenantId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ContactPerson { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string PaymentTerms { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public decimal? Rating { get; set; } // 1.00 to 5.00
        
        // Navigation properties
        public virtual Tenant? Tenant { get; set; }
        public virtual ICollection<Product>? Products { get; set; }
    }
}