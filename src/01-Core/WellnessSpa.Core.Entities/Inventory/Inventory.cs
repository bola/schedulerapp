using System;
using WellnessSpa.Core.Entities.Base;

namespace WellnessSpa.Core.Entities.Inventory
{
    public class Inventory : BaseEntity
    {
        public int InventoryId { get; set; }
        public int ProductId { get; set; }
        public int CurrentStock { get; set; } = 0;
        public int MinStock { get; set; } = 0;
        public int MaxStock { get; set; } = 1000;
        public int ReorderLevel { get; set; } = 0;
        public int ReorderQuantity { get; set; } = 0;
        public DateTime LastStockUpdate { get; set; }
        public string Location { get; set; } = string.Empty; // Storage location
        public string Notes { get; set; } = string.Empty;
        
        // Navigation properties
        public virtual Product? Product { get; set; }
    }
}