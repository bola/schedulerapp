using WellnessSpa.Core.Entities.Clients;
using WellnessSpa.Core.Interfaces.Business;
using WellnessSpa.Data.Interfaces;

namespace WellnessSpa.Business.Services
{
    public class ClientService : IClientService
    {
        private readonly IClientRepository _clientRepository;

        public ClientService(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
        }

        public async Task<Client> CreateClientAsync(Client client)
        {
            // Check if client with same email already exists
            var existingClient = await _clientRepository.GetByEmailAsync(client.TenantId, client.Email);
            if (existingClient != null)
                throw new InvalidOperationException("Client with this email already exists");

            client.CreatedOn = DateTime.UtcNow;
            client.ModifiedOn = DateTime.UtcNow;
            client.Status = 1;

            return await _clientRepository.CreateAsync(client);
        }

        public async Task<Client?> GetClientByIdAsync(int clientId, int tenantId)
        {
            return await _clientRepository.GetByIdAsync(clientId, tenantId);
        }

        public async Task<Client?> GetClientByEmailAsync(string email, int tenantId)
        {
            return await _clientRepository.GetByEmailAsync(tenantId, email);
        }

        public async Task<Client?> GetClientByPhoneAsync(string phone, int tenantId)
        {
            return await _clientRepository.GetByPhoneAsync(tenantId, phone);
        }

        public async Task<IEnumerable<Client>> GetActiveClientsAsync(int tenantId)
        {
            return await _clientRepository.GetAllAsync(tenantId);
        }

        public async Task<IEnumerable<Client>> GetAllClientsAsync(int tenantId)
        {
            return await _clientRepository.GetAllAsync(tenantId);
        }

        public async Task<IEnumerable<Client>> SearchClientsAsync(string searchTerm, int tenantId)
        {
            return await _clientRepository.SearchAsync(tenantId, searchTerm);
        }

        public async Task<bool> UpdateClientAsync(Client client)
        {
            // Fetch existing client to preserve audit fields
            var existingClient = await _clientRepository.GetByIdAsync(client.ClientId, client.TenantId);
            if (existingClient == null) return false;

            // Preserve audit fields from existing client
            client.Status = existingClient.Status;
            client.CreatedOn = existingClient.CreatedOn;
            client.CreatedBy = existingClient.CreatedBy;
            
            // Set modification fields
            client.ModifiedOn = DateTime.UtcNow;
            
            return await _clientRepository.UpdateAsync(client);
        }

        public async Task<bool> DeleteClientAsync(int clientId, int tenantId, string modifiedBy)
        {
            var client = await _clientRepository.GetByIdAsync(clientId, tenantId);
            if (client == null) return false;

            client.Status = 0;
            client.ModifiedOn = DateTime.UtcNow;
            client.ModifiedBy = modifiedBy;

            return await _clientRepository.UpdateAsync(client);
        }

        public async Task<ClientProfile?> GetClientProfileAsync(int clientId, int tenantId)
        {
            return await _clientRepository.GetClientProfileAsync(tenantId, clientId);
        }

        public async Task<bool> UpdateClientProfileAsync(ClientProfile profile)
        {
            return await _clientRepository.UpdateClientProfileAsync(profile);
        }

        public async Task<ClientNote> AddClientNoteAsync(ClientNote note)
        {
            note.CreatedOn = DateTime.UtcNow;
            note.ModifiedOn = DateTime.UtcNow;
            note.Status = 1;

            return await _clientRepository.AddClientNoteAsync(note);
        }

        public async Task<IEnumerable<ClientNote>> GetClientNotesAsync(int clientId, int tenantId)
        {
            return await _clientRepository.GetClientNotesAsync(tenantId, clientId);
        }

        public async Task<IEnumerable<Client>> GetVipClientsAsync(int tenantId)
        {
            return await _clientRepository.GetVipClientsAsync(tenantId);
        }

        public async Task<IEnumerable<Client>> GetNewClientsAsync(int tenantId, int days = 30)
        {
            return await _clientRepository.GetNewClientsAsync(tenantId, days);
        }

        public async Task<IEnumerable<Client>> GetInactiveClientsAsync(int tenantId, int days = 90)
        {
            return await _clientRepository.GetInactiveClientsAsync(tenantId, days);
        }


        public async Task<Client> GetOrCreateClientAsync(string name, string email, string phone, int tenantId, string createdBy)
        {
            // Try to find existing client by email first
            var existingClient = await _clientRepository.GetByEmailAsync(tenantId, email);
            if (existingClient != null)
            {
                return existingClient;
            }

            // Try to find by phone
            existingClient = await _clientRepository.GetByPhoneAsync(tenantId, phone);
            if (existingClient != null)
            {
                return existingClient;
            }

            // Create new client
            var newClient = new Client
            {
                TenantId = tenantId,
                FirstName = GetFirstName(name),
                LastName = GetLastName(name),
                Email = email,
                Phone = phone,
                CreatedOn = DateTime.UtcNow,
                CreatedBy = createdBy,
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = createdBy,
                Status = 1
            };

            return await _clientRepository.CreateAsync(newClient);
        }

        private string GetFirstName(string fullName)
        {
            var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return parts.Length > 0 ? parts[0] : "";
        }

        private string GetLastName(string fullName)
        {
            var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return parts.Length > 1 ? string.Join(" ", parts.Skip(1)) : "";
        }
    }
}