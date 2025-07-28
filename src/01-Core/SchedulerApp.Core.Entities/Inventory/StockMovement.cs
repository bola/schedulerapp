using System;
using WellnessSpa.Core.Entities.Base;

namespace WellnessSpa.Core.Entities.Inventory
{
    public class StockMovement : BaseEntity
    {
        public int MovementId { get; set; }
        public int ProductId { get; set; }
        public string MovementType { get; set; } = string.Empty; // IN, OUT, ADJUSTMENT, SALE, RETURN, DAMAGE
        public int Quantity { get; set; }
        public int PreviousStock { get; set; }
        public int NewStock { get; set; }
        public string Reference { get; set; } = string.Empty; // Reference to related transaction
        public string Reason { get; set; } = string.Empty;
        public DateTime MovementDate { get; set; }
        public string ProcessedBy { get; set; } = string.Empty;
        public decimal? Cost { get; set; } // Cost per unit for this movement
        
        // Navigation properties
        public virtual Product? Product { get; set; }
    }
}