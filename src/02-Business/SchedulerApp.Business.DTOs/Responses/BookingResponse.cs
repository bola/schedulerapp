using WellnessSpa.Core.Entities.Enums;

namespace WellnessSpa.Business.DTOs.Responses
{
    public class BookingResponse
    {
        public int BookingId { get; set; }
        public int TenantId { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public string ClientEmail { get; set; } = string.Empty;
        public string ClientPhone { get; set; } = string.Empty;
        public int ServiceId { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public int StaffId { get; set; }
        public string StaffName { get; set; } = string.Empty;
        public int? ResourceId { get; set; }
        public string? ResourceName { get; set; }
        public DateTime BookingDate { get; set; }
        public string StartTime { get; set; } = string.Empty;
        public string EndTime { get; set; } = string.Empty;
        public BookingStatus BookingStatus { get; set; }
        public string BookingStatusText { get; set; } = string.Empty;
        public decimal ServicePrice { get; set; }
        public PaymentMethod? PaymentMethod { get; set; }
        public string? PaymentMethodText { get; set; }
        public int? PackageId { get; set; }
        public string? PackageName { get; set; }
        public string? Notes { get; set; }
        public bool IsAdvancePayment { get; set; }
        public decimal? AdvanceAmount { get; set; }
        public DateTime CreatedOn { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
    }
}