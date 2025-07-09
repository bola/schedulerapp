using System.Data;

namespace WellnessSpa.Data.Repositories.Infrastructure
{
    public interface IDbConnectionFactory
    {
        Task<IDbConnection> CreateConnectionAsync();
        string GetConnectionString();
    }
}