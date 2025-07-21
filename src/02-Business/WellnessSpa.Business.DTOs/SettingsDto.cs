using System;

namespace WellnessSpa.Business.DTOs;

public class SettingsDto
{
    public int SettingsId { get; set; }
    public string BusinessName { get; set; } = string.Empty;
    public string BusinessEmail { get; set; } = string.Empty;
    public string BusinessPhone { get; set; } = string.Empty;
    public string BusinessAddress { get; set; } = string.Empty;
    public string BusinessCity { get; set; } = string.Empty;
    public string BusinessState { get; set; } = string.Empty;
    public string BusinessCountry { get; set; } = string.Empty;
    public string BusinessPostalCode { get; set; } = string.Empty;
    public string BusinessWebsite { get; set; } = string.Empty;
    public string BusinessLogo { get; set; } = string.Empty;
    public string BusinessDescription { get; set; } = string.Empty;
    public string Currency { get; set; } = "NGN";
    public string Timezone { get; set; } = "Africa/Lagos";
    public string DateFormat { get; set; } = "dd/MM/yyyy";
    public string TimeFormat { get; set; } = "HH:mm";
    public string Language { get; set; } = "en";
    public bool TaxEnabled { get; set; } = false;
    public decimal TaxRate { get; set; } = 0;
    public string TaxNumber { get; set; } = string.Empty;
    public bool EmailNotifications { get; set; } = true;
    public bool SmsNotifications { get; set; } = true;
    public bool BookingConfirmations { get; set; } = true;
    public bool PaymentReminders { get; set; } = true;
    public bool MarketingEmails { get; set; } = false;
    public int SessionTimeout { get; set; } = 30;
    public bool TwoFactorAuth { get; set; } = false;
    public bool AutoBackup { get; set; } = true;
    public int BackupFrequency { get; set; } = 24;
    public string BackupLocation { get; set; } = "Cloud";
    public bool MaintenanceMode { get; set; } = false;
    public string MaintenanceMessage { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public string WebhookUrl { get; set; } = string.Empty;
    public bool AllowGuestBookings { get; set; } = true;
    public bool RequireEmailVerification { get; set; } = false;
    public int MinPasswordLength { get; set; } = 8;
    public bool RequireStrongPassword { get; set; } = true;
    public int MaxLoginAttempts { get; set; } = 5;
    public int LockoutDuration { get; set; } = 15;
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime? UpdatedDate { get; set; }
    public int TenantId { get; set; }
}

public class NotificationSettingsDto
{
    public bool EmailEnabled { get; set; } = true;
    public bool SmsEnabled { get; set; } = true;
    public bool BookingReminders { get; set; } = true;
    public bool PaymentReminders { get; set; } = true;
    public bool StaffNotifications { get; set; } = true;
    public bool ClientNotifications { get; set; } = true;
    public bool MarketingEmails { get; set; } = false;
    public bool SystemAlerts { get; set; } = true;
    public int ReminderHours { get; set; } = 24;
    public string EmailSignature { get; set; } = string.Empty;
    public string SmsSignature { get; set; } = string.Empty;
}

public class SecuritySettingsDto
{
    public bool TwoFactorEnabled { get; set; } = false;
    public int SessionTimeout { get; set; } = 30;
    public int MaxLoginAttempts { get; set; } = 5;
    public int LockoutDuration { get; set; } = 15;
    public bool RequireStrongPassword { get; set; } = true;
    public int MinPasswordLength { get; set; } = 8;
    public bool RequireEmailVerification { get; set; } = false;
    public bool AutoLogout { get; set; } = true;
    public bool AuditLogging { get; set; } = true;
    public bool IpRestriction { get; set; } = false;
    public string AllowedIpAddresses { get; set; } = string.Empty;
}

public class BackupSettingsDto
{
    public bool AutoBackupEnabled { get; set; } = true;
    public int BackupFrequency { get; set; } = 24;
    public string BackupLocation { get; set; } = "Cloud";
    public int RetentionDays { get; set; } = 30;
    public bool IncludeFiles { get; set; } = true;
    public bool IncludeDatabase { get; set; } = true;
    public bool EncryptBackups { get; set; } = true;
    public string BackupPath { get; set; } = string.Empty;
    public DateTime LastBackup { get; set; } = DateTime.Now;
    public string BackupStatus { get; set; } = "Success";
}