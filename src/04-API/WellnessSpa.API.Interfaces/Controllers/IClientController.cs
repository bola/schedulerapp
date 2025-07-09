using Microsoft.AspNetCore.Mvc;
using WellnessSpa.API.Interfaces.Common;
using WellnessSpa.Core.Entities.Clients;

namespace WellnessSpa.API.Interfaces.Controllers
{
    public interface IClientController
    {
        Task<ActionResult<IApiResult<Client>>> CreateClientAsync(Client client);
        Task<ActionResult<IApiResult<Client>>> GetClientAsync(int id);
        Task<ActionResult<IPaginatedResult<Client>>> GetClientsAsync(int page = 1, int size = 10);
        Task<ActionResult<IApiResult<IEnumerable<Client>>>> SearchClientsAsync(string searchTerm);
        Task<ActionResult<IApiResult<Client>>> UpdateClientAsync(int id, Client client);
        Task<ActionResult<IApiResult>> DeleteClientAsync(int id);
        Task<ActionResult<IApiResult<ClientProfile>>> GetClientProfileAsync(int id);
        Task<ActionResult<IApiResult<ClientProfile>>> UpdateClientProfileAsync(int id, ClientProfile profile);
        Task<ActionResult<IApiResult<IEnumerable<ClientNote>>>> GetClientNotesAsync(int id);
        Task<ActionResult<IApiResult<ClientNote>>> AddClientNoteAsync(int id, ClientNote note);
        Task<ActionResult<IApiResult<IEnumerable<Client>>>> GetVipClientsAsync();
        Task<ActionResult<IApiResult<IEnumerable<Client>>>> GetNewClientsAsync(int days = 30);
    }
}