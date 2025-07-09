using WellnessSpa.Core.Entities.Identity;
using WellnessSpa.Data.Interfaces.Base;

namespace WellnessSpa.Data.Interfaces
{
    public interface ITenantRepository : IRepository<Tenant>
    {
        Task<Tenant?> GetByDomainAsync(string domain);
        Task<IEnumerable<Tenant>> GetActiveTenantsAsync();
        Task<bool> IsDomainAvailableAsync(string domain);
        Task<bool> UpdateSubscriptionAsync(int tenantId, string plan, DateTime? expiryDate);
        Task<bool> UpdateSettingsAsync(int tenantId, string settings);
        Task<bool> DeactivateTenantAsync(int tenantId, string deactivatedBy);
        Task<bool> ReactivateTenantAsync(int tenantId, string reactivatedBy);
    }
}