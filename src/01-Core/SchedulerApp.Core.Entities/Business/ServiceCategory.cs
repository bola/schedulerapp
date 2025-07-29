using WellnessSpa.Core.Entities.Base;
using WellnessSpa.Core.Entities.Identity;

namespace WellnessSpa.Core.Entities.Business
{
    public class ServiceCategory : BaseEntity, ITenantEntity
    {
        public int ServiceCategoryId { get; set; }
        public int TenantId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
        
        // Navigation properties
        public virtual Tenant? Tenant { get; set; }
    }
}