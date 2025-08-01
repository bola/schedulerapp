using System;
using WellnessSpa.Core.Entities.Base;

namespace WellnessSpa.Core.Entities.Staff
{
    public class StaffAvailability : BaseEntity
    {
        public int StaffAvailabilityId { get; set; }
        public int StaffId { get; set; }
        public int TenantId { get; set; }
        public int DayOfWeek { get; set; } // 0 = Sunday, 1 = Monday, etc.
        public string StartTime { get; set; } = string.Empty;
        public string EndTime { get; set; } = string.Empty;
        public bool IsAvailable { get; set; } = true;
        public DateTime? SpecificDate { get; set; } // For specific date overrides
        public string Notes { get; set; } = string.Empty;
        
        // Navigation properties
        public virtual Staff? Staff { get; set; }
    }
}