using System;
using WellnessSpa.Core.Entities.Base;

namespace WellnessSpa.Core.Entities.Bookings
{
    public class VisitNote : BaseEntity
    {
        public int NoteId { get; set; }
        public int VisitId { get; set; }
        public string Note { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public int? StaffId { get; set; }
        public string NoteType { get; set; } = "General"; // General, Medical, Service, Payment
        
        // Navigation properties
        public virtual Visit? Visit { get; set; }
        public virtual Staff.Staff? Staff { get; set; }
    }
}