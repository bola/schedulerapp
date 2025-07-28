using System;
using WellnessSpa.Core.Entities.Base;

namespace WellnessSpa.Core.Entities.Services
{
    public class ResourceAvailability : BaseEntity
    {
        public int AvailabilityId { get; set; }
        public int ResourceId { get; set; }
        public DateTime Date { get; set; }
        public string StartTime { get; set; } = string.Empty;
        public string EndTime { get; set; } = string.Empty;
        public bool IsBlocked { get; set; } = false;
        public string BlockReason { get; set; } = string.Empty; // Maintenance, Cleaning, etc.
        public int? BookingId { get; set; } // If blocked by a booking
        
        // Navigation properties
        public virtual Resource? Resource { get; set; }
        public virtual Bookings.Booking? Booking { get; set; }
    }
}