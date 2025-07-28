using System;
using WellnessSpa.Core.Entities.Base;

namespace WellnessSpa.Core.Entities.Clients
{
    public class ClientProfile : BaseEntity, ITenantEntity
    {
        public int ClientProfileId { get; set; }
        public int TenantId { get; set; }
        public int ClientId { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string Preferences { get; set; } = "{}"; // JSON preferences
        public string MedicalInfo { get; set; } = "{}"; // JSON medical information
        public string EmergencyContact { get; set; } = string.Empty;
        public string EmergencyPhone { get; set; } = string.Empty;
        public string Allergies { get; set; } = string.Empty;
        public string SpecialRequirements { get; set; } = string.Empty;
        
        // Navigation properties
        public virtual Client? Client { get; set; }
    }
}