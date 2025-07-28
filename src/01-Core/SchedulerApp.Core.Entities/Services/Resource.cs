using System;
using WellnessSpa.Core.Entities.Base;

namespace WellnessSpa.Core.Entities.Services
{
    public class Resource : BaseEntity, ITenantEntity
    {
        public int ResourceId { get; set; }
        public int TenantId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; // Room, Equipment, Space
        public string ServiceTypes { get; set; } = string.Empty; // JSON array of compatible service types
        public int Capacity { get; set; } = 1;
        public bool IsActive { get; set; } = true;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Equipment { get; set; } = "{}"; // JSON equipment list
        
        // Navigation properties
        public virtual ICollection<ServiceResource>? ServiceResources { get; set; }
        public virtual ICollection<ResourceAvailability>? Availability { get; set; }
        public virtual ICollection<Bookings.Booking>? Bookings { get; set; }
    }
}