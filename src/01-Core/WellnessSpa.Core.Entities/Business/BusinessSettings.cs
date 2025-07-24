using WellnessSpa.Core.Entities.Base;
using WellnessSpa.Core.Entities.Identity;

namespace WellnessSpa.Core.Entities.Business
{
    public class BusinessSettings : BaseEntity, ITenantEntity
    {
        public int BusinessSettingsId { get; set; }
        public int TenantId { get; set; }
        public string BusinessName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Website { get; set; } = string.Empty;
        public string OperatingHours { get; set; } = "{}"; // JSON operating hours
        public string TaxSettings { get; set; } = "{}"; // JSON tax configuration
        public string BookingSettings { get; set; } = "{}"; // JSON booking rules
        public string NotificationSettings { get; set; } = "{}"; // JSON notification preferences
        public string LogoUrl { get; set; } = string.Empty;
        public string ThemeSettings { get; set; } = "{}"; // JSON theme customization
        
        // Navigation properties
        public virtual Tenant? Tenant { get; set; }
    }
}