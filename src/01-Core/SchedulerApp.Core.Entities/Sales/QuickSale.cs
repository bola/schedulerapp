using System;
using WellnessSpa.Core.Entities.Base;
using WellnessSpa.Core.Entities.Enums;
using WellnessSpa.Core.Entities.Identity;

namespace WellnessSpa.Core.Entities.Sales
{
    public class QuickSale : BaseEntity, ITenantEntity
    {
        public int SaleId { get; set; }
        public int TenantId { get; set; }
        public int? ClientId { get; set; } // NULL for walk-in customers
        public decimal TotalAmount { get; set; }
        public decimal TaxAmount { get; set; } = 0;
        public decimal NetAmount { get; set; }
        public decimal SubTotal { get; set; }
        public decimal DiscountAmount { get; set; } = 0;
        public decimal AmountPaid { get; set; } = 0;
        public string SaleType { get; set; } = "Regular";
        public PaymentMethod PaymentMethod { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public DateTime SaleDate { get; set; }
        public string SoldBy { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public string ReceiptNumber { get; set; } = string.Empty;
        public string? TransactionId { get; set; }
        
        // Navigation properties
        public virtual Tenant? Tenant { get; set; }
        public virtual Clients.Client? Client { get; set; }
        public virtual ICollection<QuickSaleItem>? QuickSaleItems { get; set; }
    }
}