using WellnessSpa.Core.Entities.Base;
using WellnessSpa.Core.Entities.Identity;

namespace WellnessSpa.Core.Entities.Business
{
    public class NotificationTemplate : BaseEntity, ITenantEntity
    {
        public int TemplateId { get; set; }
        public int TenantId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; // Email, SMS, WhatsApp, Push
        public string TriggerEvent { get; set; } = string.Empty; // BookingConfirmed, PaymentReceived, etc.
        public string Subject { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public string Variables { get; set; } = "{}"; // JSON template variables
        public bool IsActive { get; set; } = true;
        public bool IsDefault { get; set; } = false;
        
        // Navigation properties
        public virtual Tenant? Tenant { get; set; }
    }
}