using System;

namespace WellnessSpa.Business.DTOs;

public class StaffDto
{
    public int StaffId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public DateTime HireDate { get; set; } = DateTime.Now;
    public string Address { get; set; } = string.Empty;
    public string EmergencyContact { get; set; } = string.Empty;
    public string EmergencyContactPhone { get; set; } = string.Empty;
    public string Specialties { get; set; } = string.Empty;
    public string Certifications { get; set; } = string.Empty;
    public double Rating { get; set; }
    public int UtilizationRate { get; set; }
    public int TotalClients { get; set; }
    public decimal MonthlyRevenue { get; set; }
    public decimal HourlyRate { get; set; }
    public string WorkingHours { get; set; } = string.Empty;
    public bool IsAvailable { get; set; } = true;
    public string UnavailableReason { get; set; } = string.Empty;
    public string ProfileImageUrl { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public int TenantId { get; set; }
}