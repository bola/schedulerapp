using System;
using System.Collections.Generic;

namespace WellnessSpa.Business.DTOs;

public class ServiceDto
{
    public int ServiceId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Duration { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsPopular { get; set; } = false;
    public bool IsNew { get; set; } = false;
    public double Rating { get; set; }
    public int BookingsThisMonth { get; set; }
    public decimal MonthlyRevenue { get; set; }
    public int UtilizationRate { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string Requirements { get; set; } = string.Empty;
    public string Benefits { get; set; } = string.Empty;
    public string Contraindications { get; set; } = string.Empty;
    public int PreparationTime { get; set; }
    public int CleanupTime { get; set; }
    public List<string> StaffMembers { get; set; } = new();
    public List<string> RequiredResources { get; set; } = new();
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime? UpdatedDate { get; set; }
    public int TenantId { get; set; }
}