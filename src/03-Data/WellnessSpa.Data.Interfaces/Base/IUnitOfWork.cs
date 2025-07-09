namespace WellnessSpa.Data.Interfaces.Base
{
    public interface IUnitOfWork : IDisposable
    {
        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
        bool IsInTransaction { get; }
    }
}