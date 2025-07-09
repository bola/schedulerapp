using WellnessSpa.Core.Entities.Base;

namespace WellnessSpa.Data.Interfaces.Base
{
    public interface IRepository<TEntity> where TEntity : BaseEntity
    {
        Task<TEntity> CreateAsync(TEntity entity);
        Task<TEntity?> GetByIdAsync(int id, int tenantId);
        Task<IEnumerable<TEntity>> GetAllAsync(int tenantId);
        Task<IEnumerable<TEntity>> GetPagedAsync(int tenantId, int page, int size);
        Task<bool> UpdateAsync(TEntity entity);
        Task<bool> DeleteAsync(int id, int tenantId, string modifiedBy);
        Task<bool> SoftDeleteAsync(int id, int tenantId, string modifiedBy);
        Task<IEnumerable<TEntity>> FindAsync(Func<TEntity, bool> predicate, int tenantId);
        Task<bool> ExistsAsync(int id, int tenantId);
        Task<int> CountAsync(int tenantId);
    }
}