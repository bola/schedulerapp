using WellnessSpa.Core.Entities.Clients;
using WellnessSpa.Data.Interfaces.Base;

namespace WellnessSpa.Data.Interfaces
{
    public interface IClientRepository : IRepository<Client>
    {
        Task<Client?> GetByEmailAsync(int tenantId, string email);
        Task<Client?> GetByPhoneAsync(int tenantId, string phone);
        Task<IEnumerable<Client>> SearchAsync(int tenantId, string searchTerm);
        Task<IEnumerable<Client>> GetVipClientsAsync(int tenantId);
        Task<IEnumerable<Client>> GetNewClientsAsync(int tenantId, int days = 30);
        Task<IEnumerable<Client>> GetInactiveClientsAsync(int tenantId, int days = 90);
        Task<ClientProfile?> GetClientProfileAsync(int tenantId, int clientId);
        Task<bool> UpdateClientProfileAsync(ClientProfile profile);
        Task<IEnumerable<ClientNote>> GetClientNotesAsync(int tenantId, int clientId);
        Task<ClientNote> AddClientNoteAsync(ClientNote note);
    }
}