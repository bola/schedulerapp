using System;
using WellnessSpa.Core.Entities.Base;

namespace WellnessSpa.Core.Entities.Clients
{
    public class ClientConsent : BaseEntity
    {
        public int ConsentId { get; set; }
        public int ClientId { get; set; }
        public string ConsentType { get; set; } = string.Empty; // Medical, Photography, Marketing, etc.
        public bool IsConsented { get; set; } = false;
        public DateTime ConsentDate { get; set; }
        public string ConsentDetails { get; set; } = string.Empty;
        public string WitnessStaffId { get; set; } = string.Empty;
        
        // Navigation properties
        public virtual Client? Client { get; set; }
    }
}