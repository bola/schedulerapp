using System;
using WellnessSpa.Core.Entities.Base;
using WellnessSpa.Core.Entities.Identity;

namespace WellnessSpa.Core.Entities.Inventory
{
    public class Product : BaseEntity, ITenantEntity
    {
        public int ProductId { get; set; }
        public int TenantId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal CostPrice { get; set; } = 0;
        public decimal SellingPrice { get; set; }
        public int? SupplierId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public int MinStockLevel { get; set; } = 0;
        public int MaxStockLevel { get; set; } = 1000;
        public string Unit { get; set; } = "piece"; // piece, gram, ml, etc.
        public string? Barcode { get; set; }
        
        // Navigation properties
        public virtual Tenant? Tenant { get; set; }
        public virtual Supplier? Supplier { get; set; }
        public virtual Inventory? Inventory { get; set; }
        public virtual ICollection<StockMovement>? StockMovements { get; set; }
    }
}