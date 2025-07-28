using System;
using WellnessSpa.Core.Entities.Base;

namespace WellnessSpa.Core.Entities.Staff
{
    public class Staff : BaseEntity, ITenantEntity
    {
        public int StaffId { get; set; }
        public int TenantId { get; set; }
        public int? UserId { get; set; } // Link to Users table for login
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;
        public string Specialties { get; set; } = "{}"; // JSON array of specialties
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public decimal HourlyRate { get; set; } = 0;
        public decimal CommissionRate { get; set; } = 0; // Percentage
        public DateTime HireDate { get; set; }
        
        // Navigation properties
        public virtual Identity.User? User { get; set; }
        public virtual ICollection<StaffAvailability>? Availability { get; set; }
        public virtual ICollection<StaffService>? StaffServices { get; set; }
        public virtual ICollection<Bookings.Booking>? Bookings { get; set; }
        public virtual ICollection<Clients.ClientNote>? ClientNotes { get; set; }
    }
}