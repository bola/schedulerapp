using WellnessSpa.Core.Entities.Clients;
using WellnessSpa.Core.Interfaces.Data.Base;

namespace WellnessSpa.Core.Interfaces.Data
{
    public interface IClientRepository : IRepository<Client>
    {
        Task<Client?> GetByEmailAsync(string email, int tenantId);
        Task<Client?> GetByPhoneAsync(string phone, int tenantId);
        Task<IEnumerable<Client>> SearchClientsAsync(string searchTerm, int tenantId);
        Task<IEnumerable<Client>> GetClientsByVIPStatusAsync(string vipStatus, int tenantId);
        Task<IEnumerable<Client>> GetRecentClientsAsync(int tenantId, int days = 30);
        Task<bool> UpdateClientStatsAsync(int clientId, int tenantId);
        Task<ClientProfile?> GetClientProfileAsync(int clientId);
        Task<IEnumerable<ClientNote>> GetClientNotesAsync(int clientId);
        Task<IEnumerable<ClientConsent>> GetClientConsentsAsync(int clientId);
    }
}