using System;
using WellnessSpa.Core.Entities.Base;
using WellnessSpa.Core.Entities.Enums;

namespace WellnessSpa.Core.Entities.Bookings
{
    public class AppointmentHistory : BaseEntity
    {
        public int HistoryId { get; set; }
        public int BookingId { get; set; }
        public string StatusChange { get; set; } = string.Empty;
        public BookingStatus? PreviousStatus { get; set; }
        public BookingStatus NewStatus { get; set; }
        public string ChangedBy { get; set; } = string.Empty;
        public string ChangeReason { get; set; } = string.Empty;
        public DateTime ChangeDate { get; set; }
        
        // Navigation properties
        public virtual Booking? Booking { get; set; }
    }
}