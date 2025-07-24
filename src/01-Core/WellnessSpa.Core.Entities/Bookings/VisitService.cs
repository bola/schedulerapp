using System;
using WellnessSpa.Core.Entities.Base;

namespace WellnessSpa.Core.Entities.Bookings
{
    public class VisitService : BaseEntity
    {
        public int VisitServiceId { get; set; }
        public int VisitId { get; set; }
        public int ServiceId { get; set; }
        public decimal ActualPrice { get; set; }
        public int Duration { get; set; } // In minutes
        public string Notes { get; set; } = string.Empty;
        
        // Navigation properties
        public virtual Visit? Visit { get; set; }
        public virtual Services.Service? Service { get; set; }
    }
}