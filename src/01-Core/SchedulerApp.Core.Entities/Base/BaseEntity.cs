using System;

namespace WellnessSpa.Core.Entities.Base
{
    public abstract class BaseEntity
    {
        public int Status { get; set; }
        public DateTime CreatedOn { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime ModifiedOn { get; set; }
        public string ModifiedBy { get; set; } = string.Empty;
    }
}