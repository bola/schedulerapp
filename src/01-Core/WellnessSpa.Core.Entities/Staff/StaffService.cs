using WellnessSpa.Core.Entities.Base;

namespace WellnessSpa.Core.Entities.Staff
{
    public class StaffService : BaseEntity
    {
        public int StaffServiceId { get; set; }
        public int StaffId { get; set; }
        public int ServiceId { get; set; }
        public bool IsPrimary { get; set; } = false; // Primary provider for this service
        public decimal? CustomRate { get; set; } // Custom rate for this staff-service combination
        
        // Navigation properties
        public virtual Staff? Staff { get; set; }
        public virtual Services.Service? Service { get; set; }
    }
}