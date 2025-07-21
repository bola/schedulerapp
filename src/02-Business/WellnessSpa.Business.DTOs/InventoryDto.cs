using System;

namespace WellnessSpa.Business.DTOs;

public class InventoryDto
{
    public int InventoryId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int CurrentStock { get; set; }
    public int MinimumStock { get; set; }
    public int MaximumStock { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal CostPrice { get; set; }
    public decimal RetailPrice { get; set; }
    public string Unit { get; set; } = string.Empty;
    public string Supplier { get; set; } = string.Empty;
    public DateTime LastRestocked { get; set; } = DateTime.Now;
    public DateTime ExpiryDate { get; set; }
    public string Location { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
    public bool IsLowStock { get; set; }
    public bool IsExpired { get; set; }
    public bool IsOutOfStock { get; set; }
    public int SoldThisMonth { get; set; }
    public decimal RevenueThisMonth { get; set; }
    public decimal ProfitMargin { get; set; }
    public double TurnoverRate { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string Barcode { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime? UpdatedDate { get; set; }
    public int TenantId { get; set; }
}