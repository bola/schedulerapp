using WellnessSpa.Business.DTOs;
using WellnessSpa.Business.DTOs.Common;

namespace WellnessSpa.Admin.Blazor.Services;

public class ClientService
{
    private readonly ApiService _apiService;

    public ClientService(ApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<List<ClientDto>> GetClientsAsync(int page = 1, int size = 100)
    {
        try
        {
            var response = await _apiService.GetAsync<PaginatedResponse<ClientDto>>($"/clients?page={page}&size={size}");
            return response?.Data?.ToList() ?? new List<ClientDto>();
        }
        catch
        {
            return new List<ClientDto>();
        }
    }

    public async Task<ClientDto?> GetClientAsync(int id)
    {
        return await _apiService.GetAsync<ClientDto>($"/clients/{id}");
    }

    public async Task<ApiResponse<ClientDto>> CreateClientAsync(ClientDto client)
    {
        return await _apiService.PostAsync<ClientDto>("/clients", client);
    }

    public async Task<ApiResponse<ClientDto>> UpdateClientAsync(int id, ClientDto client)
    {
        return await _apiService.PutAsync<ClientDto>($"/clients/{id}", client);
    }

    public async Task<ApiResponse<bool>> DeleteClientAsync(int id)
    {
        return await _apiService.DeleteAsync($"/clients/{id}");
    }

    public async Task<List<ClientDto>?> SearchClientsAsync(string searchTerm)
    {
        return await _apiService.GetAsync<List<ClientDto>>($"/clients/search?term={Uri.EscapeDataString(searchTerm)}");
    }

    public async Task<List<ClientDto>?> GetVipClientsAsync()
    {
        return await _apiService.GetAsync<List<ClientDto>>("/clients/vip");
    }

    public async Task<List<ClientDto>?> GetNewClientsAsync(int days = 30)
    {
        return await _apiService.GetAsync<List<ClientDto>>($"/clients/new?days={days}");
    }

    public async Task<List<ClientDto>?> GetInactiveClientsAsync(int days = 90)
    {
        return await _apiService.GetAsync<List<ClientDto>>($"/clients/inactive?days={days}");
    }
}