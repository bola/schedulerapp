using WellnessSpa.Core.Entities.Base;
using WellnessSpa.Core.Entities.Identity;

namespace WellnessSpa.Core.Entities.Business
{
    public class PaymentMethod : BaseEntity, ITenantEntity
    {
        public int PaymentMethodId { get; set; }
        public int TenantId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; // Cash, Card, Transfer, Gateway
        public string Configuration { get; set; } = "{}"; // JSON gateway config
        public bool IsActive { get; set; } = true;
        public bool IsDefault { get; set; } = false;
        public decimal ProcessingFee { get; set; } = 0;
        public string ProcessingFeeType { get; set; } = "Fixed"; // Fixed or Percentage
        
        // Navigation properties
        public virtual Tenant? Tenant { get; set; }
    }
}