using WellnessSpa.Core.Entities.Base;

namespace WellnessSpa.Core.Entities.Services
{
    public class ServiceResource : BaseEntity
    {
        public int ServiceResourceId { get; set; }
        public int ServiceId { get; set; }
        public int ResourceId { get; set; }
        public bool IsRequired { get; set; } = true;
        public bool IsPreferred { get; set; } = false;
        
        // Navigation properties
        public virtual Service? Service { get; set; }
        public virtual Resource? Resource { get; set; }
    }
}