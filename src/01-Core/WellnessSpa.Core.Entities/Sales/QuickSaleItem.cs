using System;
using WellnessSpa.Core.Entities.Base;

namespace WellnessSpa.Core.Entities.Sales
{
    public class QuickSaleItem : BaseEntity
    {
        public int SaleItemId { get; set; }
        public int SaleId { get; set; }
        public string ItemType { get; set; } = string.Empty; // service, product, package
        public int ItemId { get; set; } // ServiceId, ProductId, or PackageId
        public string ItemName { get; set; } = string.Empty;
        public int Quantity { get; set; } = 1;
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; } = 0;
        public decimal TotalPrice { get; set; }
        public string Notes { get; set; } = string.Empty;
        
        // Navigation properties
        public virtual QuickSale? QuickSale { get; set; }
    }
}