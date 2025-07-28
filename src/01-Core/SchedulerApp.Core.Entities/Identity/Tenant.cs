using System;
using WellnessSpa.Core.Entities.Base;

namespace WellnessSpa.Core.Entities.Identity
{
    public class Tenant : BaseEntity
    {
        public int TenantId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Domain { get; set; } = string.Empty;
        public string Plan { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public string TimeZone { get; set; } = "UTC";
        public string Currency { get; set; } = "NGN";
        public string LogoUrl { get; set; } = string.Empty;
        public string Settings { get; set; } = "{}"; // JSON configuration
        public DateTime? SubscriptionExpiryDate { get; set; }
        public bool IsActive { get; set; } = true;
    }
}