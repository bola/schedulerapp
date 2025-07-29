using WellnessSpa.Core.Entities.Business;
using WellnessSpa.Data.Interfaces.Base;

namespace WellnessSpa.Data.Interfaces
{
    public interface IServiceCategoryRepository : IRepository<ServiceCategory>
    {
        Task<IEnumerable<ServiceCategory>> GetActiveAsync(int tenantId);
        Task<IEnumerable<ServiceCategory>> GetByTenantIdAsync(int tenantId);
        Task<ServiceCategory?> GetByNameAsync(int tenantId, string name);
        Task<bool> ExistsAsync(int tenantId, string name);
        Task<bool> ExistsAsync(int tenantId, string name, int excludeId);
    }
}