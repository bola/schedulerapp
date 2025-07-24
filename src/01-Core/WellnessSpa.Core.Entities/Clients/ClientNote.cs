using System;
using WellnessSpa.Core.Entities.Base;

namespace WellnessSpa.Core.Entities.Clients
{
    public class ClientNote : BaseEntity, ITenantEntity
    {
        public int NoteId { get; set; }
        public int TenantId { get; set; }
        public int ClientId { get; set; }
        public string Note { get; set; } = string.Empty;
        public string NoteType { get; set; } = "General"; // General, Medical, Preference, Alert
        public int StaffId { get; set; }
        
        // Navigation properties
        public virtual Client? Client { get; set; }
        public virtual Staff.Staff? Staff { get; set; }
    }
}