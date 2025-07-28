using System;
using WellnessSpa.Core.Entities.Base;
using UserRoleEnum = WellnessSpa.Core.Entities.Enums.UserRole;

namespace WellnessSpa.Core.Entities.Identity
{
    public class User : BaseEntity, ITenantEntity
    {
        public int UserId { get; set; }
        public int TenantId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Salt { get; set; } = string.Empty;
        public UserRoleEnum Role { get; set; }
        public bool IsActive { get; set; } = true;
        public bool EmailConfirmed { get; set; } = false;
        public DateTime? LastLoginDate { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }
        public string? PasswordResetToken { get; set; }
        public DateTime? PasswordResetExpiry { get; set; }
        
        // Navigation properties
        public virtual Tenant? Tenant { get; set; }
        public virtual UserProfile? Profile { get; set; }
    }
}