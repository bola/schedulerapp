using System;
using WellnessSpa.Core.Entities.Base;
using WellnessSpa.Core.Entities.Enums;

namespace WellnessSpa.Core.Entities.Bookings
{
    public class Booking : BaseEntity, ITenantEntity
    {
        public int BookingId { get; set; }
        public int TenantId { get; set; }
        public int ClientId { get; set; }
        public int ServiceId { get; set; }
        public int StaffId { get; set; }
        public int? ResourceId { get; set; }
        public DateTime BookingDate { get; set; }
        public string StartTime { get; set; } = string.Empty;
        public string EndTime { get; set; } = string.Empty;
        public BookingStatus BookingStatus { get; set; }
        public decimal ServicePrice { get; set; }
        public PaymentMethod? PaymentMethod { get; set; }
        public int? PackageId { get; set; }
        public string Notes { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
        public string ClientEmail { get; set; } = string.Empty;
        public string ClientPhone { get; set; } = string.Empty;
        public bool IsAdvancePayment { get; set; } = false;
        public decimal? AdvanceAmount { get; set; }
        
        // Navigation properties (will be populated by business layer)
        public virtual Clients.Client? Client { get; set; }
        public virtual Services.Service? Service { get; set; }
        public virtual Staff.Staff? Staff { get; set; }
        public virtual Services.Resource? Resource { get; set; }
        public virtual Visit? Visit { get; set; }
    }
}