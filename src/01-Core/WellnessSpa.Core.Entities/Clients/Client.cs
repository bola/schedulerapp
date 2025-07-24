using System;
using WellnessSpa.Core.Entities.Base;

namespace WellnessSpa.Core.Entities.Clients
{
    public class Client : BaseEntity, ITenantEntity
    {
        public int ClientId { get; set; }
        public int TenantId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string VIPStatus { get; set; } = "Regular"; // Regular, VIP, New
        public DateTime? LastVisitDate { get; set; }
        public int TotalVisits { get; set; } = 0;
        public decimal TotalSpent { get; set; } = 0;
        public bool IsActive { get; set; } = true;
        
        // Navigation properties
        public virtual ClientProfile? Profile { get; set; }
        public virtual ICollection<ClientNote>? Notes { get; set; }
        public virtual ICollection<ClientConsent>? Consents { get; set; }
        public virtual ICollection<Bookings.Booking>? Bookings { get; set; }
        public virtual ICollection<Bookings.Visit>? Visits { get; set; }
    }
}