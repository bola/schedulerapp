using WellnessSpa.Core.Entities.Clients;

namespace WellnessSpa.Core.Interfaces.Business
{
    public interface IClientService
    {
        Task<Client> CreateClientAsync(Client client);
        Task<Client?> GetClientByIdAsync(int clientId, int tenantId);
        Task<Client?> GetClientByEmailAsync(string email, int tenantId);
        Task<IEnumerable<Client>> GetAllClientsAsync(int tenantId);
        Task<IEnumerable<Client>> SearchClientsAsync(string searchTerm, int tenantId);
        Task<bool> UpdateClientAsync(Client client);
        Task<bool> DeleteClientAsync(int clientId, int tenantId, string modifiedBy);
        Task<ClientProfile?> GetClientProfileAsync(int clientId, int tenantId);
        Task<bool> UpdateClientProfileAsync(ClientProfile profile);
        Task<IEnumerable<ClientNote>> GetClientNotesAsync(int clientId, int tenantId);
        Task<ClientNote> AddClientNoteAsync(ClientNote note);
        Task<IEnumerable<Client>> GetVipClientsAsync(int tenantId);
        Task<IEnumerable<Client>> GetNewClientsAsync(int tenantId, int days = 30);
        Task<IEnumerable<Client>> GetInactiveClientsAsync(int tenantId, int days = 90);
    }
}