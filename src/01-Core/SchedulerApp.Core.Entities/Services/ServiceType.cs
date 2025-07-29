using System;
using WellnessSpa.Core.Entities.Base;

namespace WellnessSpa.Core.Entities.Services
{
    public class ServiceType : BaseEntity, ITenantEntity
    {
        public int ServiceTypeId { get; set; }
        public int TenantId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int DisplayOrder { get; set; } = 0;
        public bool IsActive { get; set; } = true;
        
        // Navigation properties
        public virtual ICollection<Service>? Services { get; set; }
    }
}