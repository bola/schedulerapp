using System;
using WellnessSpa.Core.Entities.Base;

namespace WellnessSpa.Core.Entities.Services
{
    public class Service : BaseEntity, ITenantEntity
    {
        public int ServiceId { get; set; }
        public int TenantId { get; set; }
        public int ServiceCategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Duration { get; set; } // In minutes
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public bool RequiresResource { get; set; } = true;
        public string ServiceType { get; set; } = string.Empty; // massage, facial, therapy, etc.
        public int DisplayOrder { get; set; } = 0;
        
        // Navigation properties
        public virtual Business.ServiceCategory? Category { get; set; }
        public virtual ICollection<Staff.StaffService>? StaffServices { get; set; }
        public virtual ICollection<ServiceResource>? ServiceResources { get; set; }
        public virtual ICollection<Bookings.Booking>? Bookings { get; set; }
    }
}