using Microsoft.AspNetCore.Mvc;
using WellnessSpa.API.Controllers.Base;
using WellnessSpa.API.Controllers.Common;
using WellnessSpa.API.Controllers.Services;
using WellnessSpa.API.Interfaces.Common;
using WellnessSpa.API.Interfaces.Controllers;
using WellnessSpa.Core.Entities.Clients;
using WellnessSpa.Core.Interfaces.Business;

namespace WellnessSpa.API.Controllers.Controllers
{
    [Route("api/v{version:apiVersion}/clients")]
    public class ClientController : BaseController
    {
        private readonly IClientService _clientService;

        public ClientController(IClientService clientService, ITenantContext tenantContext) 
            : base(tenantContext)
        {
            _clientService = clientService;
        }

        [HttpPost]
        public async Task<ActionResult<IApiResult<Client>>> CreateClientAsync(Client client)
        {
            try
            {
                client.TenantId = TenantId;
                client.CreatedBy = UserId;
                var result = await _clientService.CreateClientAsync(client);
                return Success(result, "Client created successfully");
            }
            catch (Exception ex)
            {
                return Error<Client>(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<IApiResult<Client>>> GetClientAsync(int id)
        {
            try
            {
                var result = await _clientService.GetClientByIdAsync(id, TenantId);
                if (result == null)
                    return NotFound<Client>("Client not found");
                
                return Success(result);
            }
            catch (Exception ex)
            {
                return Error<Client>(ex.Message);
            }
        }

        [HttpGet]
        public async Task<ActionResult<IPaginatedResult<Client>>> GetClientsAsync(int page = 1, int size = 10)
        {
            try
            {
                var clients = await _clientService.GetAllClientsAsync(TenantId);
                var totalCount = clients.Count();
                var pagedClients = clients.Skip((page - 1) * size).Take(size);
                return Paginated(pagedClients, page, size, totalCount);
            }
            catch (Exception ex)
            {
                return BadRequest(PaginatedResult<Client>.ErrorResult(ex.Message));
            }
        }

        [HttpGet("search")]
        public async Task<ActionResult<IApiResult<IEnumerable<Client>>>> SearchClientsAsync([FromQuery] string searchTerm)
        {
            try
            {
                var result = await _clientService.SearchClientsAsync(searchTerm, TenantId);
                return Success(result);
            }
            catch (Exception ex)
            {
                return Error<IEnumerable<Client>>(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<IApiResult<Client>>> UpdateClientAsync(int id, Client client)
        {
            try
            {
                client.ClientId = id;
                client.TenantId = TenantId;
                client.ModifiedBy = UserId;
                var success = await _clientService.UpdateClientAsync(client);
                if (success) return Success(client, "Client updated successfully");
                return Error<Client>("Failed to update client");
            }
            catch (Exception ex)
            {
                return Error<Client>(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<IApiResult>> DeleteClientAsync(int id)
        {
            try
            {
                await _clientService.DeleteClientAsync(id, TenantId, UserId);
                return Success("Client deleted successfully");
            }
            catch (Exception ex)
            {
                return Error(ex.Message);
            }
        }

        [HttpGet("{id}/profile")]
        public async Task<ActionResult<IApiResult<ClientProfile>>> GetClientProfileAsync(int id)
        {
            try
            {
                var result = await _clientService.GetClientProfileAsync(id, TenantId);
                if (result == null)
                    return NotFound<ClientProfile>("Client profile not found");
                
                return Success(result);
            }
            catch (Exception ex)
            {
                return Error<ClientProfile>(ex.Message);
            }
        }

        [HttpPut("{id}/profile")]
        public async Task<ActionResult<IApiResult<ClientProfile>>> UpdateClientProfileAsync(int id, ClientProfile profile)
        {
            try
            {
                profile.ClientId = id;
                profile.TenantId = TenantId;
                profile.ModifiedBy = UserId;
                var success = await _clientService.UpdateClientProfileAsync(profile);
                if (success) return Success(profile, "Client profile updated successfully");
                return Error<ClientProfile>("Failed to update client profile");
            }
            catch (Exception ex)
            {
                return Error<ClientProfile>(ex.Message);
            }
        }

        [HttpGet("{id}/notes")]
        public async Task<ActionResult<IApiResult<IEnumerable<ClientNote>>>> GetClientNotesAsync(int id)
        {
            try
            {
                var result = await _clientService.GetClientNotesAsync(id, TenantId);
                return Success(result);
            }
            catch (Exception ex)
            {
                return Error<IEnumerable<ClientNote>>(ex.Message);
            }
        }

        [HttpPost("{id}/notes")]
        public async Task<ActionResult<IApiResult<ClientNote>>> AddClientNoteAsync(int id, ClientNote note)
        {
            try
            {
                note.ClientId = id;
                note.TenantId = TenantId;
                note.CreatedBy = UserId;
                var result = await _clientService.AddClientNoteAsync(note);
                return Success(result, "Client note added successfully");
            }
            catch (Exception ex)
            {
                return Error<ClientNote>(ex.Message);
            }
        }

        [HttpGet("vip")]
        public async Task<ActionResult<IApiResult<IEnumerable<Client>>>> GetVipClientsAsync()
        {
            try
            {
                var result = await _clientService.GetVipClientsAsync(TenantId);
                return Success(result);
            }
            catch (Exception ex)
            {
                return Error<IEnumerable<Client>>(ex.Message);
            }
        }

        [HttpGet("new")]
        public async Task<ActionResult<IApiResult<IEnumerable<Client>>>> GetNewClientsAsync([FromQuery] int days = 30)
        {
            try
            {
                var result = await _clientService.GetNewClientsAsync(TenantId, days);
                return Success(result);
            }
            catch (Exception ex)
            {
                return Error<IEnumerable<Client>>(ex.Message);
            }
        }
    }
}