using System.ComponentModel.DataAnnotations;

namespace WellnessSpa.Business.DTOs.Requests
{
    public class CreateBookingRequest
    {
        [Required]
        public int ClientId { get; set; }

        [Required]
        public int ServiceId { get; set; }

        [Required]
        public int StaffId { get; set; }

        public int? ResourceId { get; set; }

        [Required]
        public DateTime BookingDate { get; set; }

        [Required]
        public string StartTime { get; set; } = string.Empty;

        [Required]
        public string EndTime { get; set; } = string.Empty;

        [Required]
        public decimal ServicePrice { get; set; }

        public int? PaymentMethod { get; set; }

        public int? PackageId { get; set; }

        public string? Notes { get; set; }

        [Required]
        public string ClientName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string ClientEmail { get; set; } = string.Empty;

        [Required]
        public string ClientPhone { get; set; } = string.Empty;

        public bool IsAdvancePayment { get; set; } = false;

        public decimal? AdvanceAmount { get; set; }
    }
}