using System;
using WellnessSpa.Core.Entities.Base;

namespace WellnessSpa.Core.Entities.Identity
{
    public class UserSession : BaseEntity
    {
        public int SessionId { get; set; }
        public int UserId { get; set; }
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public string IpAddress { get; set; } = string.Empty;
        public string UserAgent { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime? LastActivityDate { get; set; }
        
        // Navigation properties
        public virtual User? User { get; set; }
    }
}