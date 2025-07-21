using WellnessSpa.Business.DTOs;
using WellnessSpa.Business.DTOs.Common;

namespace WellnessSpa.Admin.Blazor.Services;

public class SettingsService
{
    private readonly ApiService _apiService;

    public SettingsService(ApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<SettingsDto?> GetSettingsAsync()
    {
        return await _apiService.GetAsync<SettingsDto>("/settings");
    }

    public async Task<ApiResponse<SettingsDto>> UpdateSettingsAsync(SettingsDto settings)
    {
        return await _apiService.PutAsync<SettingsDto>("/settings", settings);
    }

    public async Task<NotificationSettingsDto?> GetNotificationSettingsAsync()
    {
        return await _apiService.GetAsync<NotificationSettingsDto>("/settings/notifications");
    }

    public async Task<ApiResponse<NotificationSettingsDto>> UpdateNotificationSettingsAsync(NotificationSettingsDto settings)
    {
        return await _apiService.PutAsync<NotificationSettingsDto>("/settings/notifications", settings);
    }

    public async Task<SecuritySettingsDto?> GetSecuritySettingsAsync()
    {
        return await _apiService.GetAsync<SecuritySettingsDto>("/settings/security");
    }

    public async Task<ApiResponse<SecuritySettingsDto>> UpdateSecuritySettingsAsync(SecuritySettingsDto settings)
    {
        return await _apiService.PutAsync<SecuritySettingsDto>("/settings/security", settings);
    }

    public async Task<BackupSettingsDto?> GetBackupSettingsAsync()
    {
        return await _apiService.GetAsync<BackupSettingsDto>("/settings/backup");
    }

    public async Task<ApiResponse<BackupSettingsDto>> UpdateBackupSettingsAsync(BackupSettingsDto settings)
    {
        return await _apiService.PutAsync<BackupSettingsDto>("/settings/backup", settings);
    }

    public async Task<ApiResponse<bool>> TestEmailSettingsAsync(string email)
    {
        return await _apiService.PostAsync<bool>("/settings/test-email", new { email });
    }

    public async Task<ApiResponse<bool>> TestSmsSettingsAsync(string phoneNumber)
    {
        return await _apiService.PostAsync<bool>("/settings/test-sms", new { phoneNumber });
    }

    public async Task<ApiResponse<bool>> CreateBackupAsync()
    {
        return await _apiService.PostAsync<bool>("/settings/backup/create", new { });
    }

    public async Task<ApiResponse<bool>> RestoreBackupAsync(string backupId)
    {
        return await _apiService.PostAsync<bool>("/settings/backup/restore", new { backupId });
    }

    public async Task<List<string>?> GetBackupHistoryAsync()
    {
        return await _apiService.GetAsync<List<string>>("/settings/backup/history");
    }

    public async Task<ApiResponse<bool>> ResetToDefaultsAsync()
    {
        return await _apiService.PostAsync<bool>("/settings/reset", new { });
    }

    public async Task<ApiResponse<bool>> ExportSettingsAsync()
    {
        return await _apiService.PostAsync<bool>("/settings/export", new { });
    }

    public async Task<ApiResponse<bool>> ImportSettingsAsync(string settingsData)
    {
        return await _apiService.PostAsync<bool>("/settings/import", new { settingsData });
    }

    public async Task<List<string>?> GetTimezonesAsync()
    {
        return await _apiService.GetAsync<List<string>>("/settings/timezones");
    }

    public async Task<List<string>?> GetLanguagesAsync()
    {
        return await _apiService.GetAsync<List<string>>("/settings/languages");
    }

    public async Task<List<string>?> GetCurrenciesAsync()
    {
        return await _apiService.GetAsync<List<string>>("/settings/currencies");
    }
}