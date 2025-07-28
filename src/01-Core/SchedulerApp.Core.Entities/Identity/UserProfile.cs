using System;
using WellnessSpa.Core.Entities.Base;

namespace WellnessSpa.Core.Entities.Identity
{
    public class UserProfile : BaseEntity
    {
        public int UserProfileId { get; set; }
        public int UserId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string AvatarUrl { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;
        public string Preferences { get; set; } = "{}"; // JSON preferences
        
        // Navigation properties
        public virtual User? User { get; set; }
    }
}