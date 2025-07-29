using WellnessSpa.Core.Entities.Services;
using WellnessSpa.Data.Interfaces.Base;

namespace WellnessSpa.Data.Interfaces
{
    public interface IServiceTypeRepository : IRepository<ServiceType>
    {
        Task<IEnumerable<ServiceType>> GetActiveAsync(int tenantId);
        Task<IEnumerable<ServiceType>> GetByTenantIdAsync(int tenantId);
        Task<ServiceType?> GetByNameAsync(int tenantId, string name);
        Task<bool> ExistsAsync(int tenantId, string name);
        Task<bool> ExistsAsync(int tenantId, string name, int excludeId);
    }
}