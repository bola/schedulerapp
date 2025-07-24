using WellnessSpa.Core.Entities.Base;

namespace WellnessSpa.Core.Entities.Identity
{
    public class UserRole : BaseEntity, ITenantEntity
    {
        public int RoleId { get; set; }
        public int TenantId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Permissions { get; set; } = "{}"; // JSON permissions
        public bool IsSystemRole { get; set; } = false;
        
        // Navigation properties
        public virtual Tenant? Tenant { get; set; }
    }
}