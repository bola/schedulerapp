using AutoFixture;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using WellnessSpa.Core.Entities.Clients;
using WellnessSpa.Tests.Integration.Infrastructure;
using Xunit;

namespace WellnessSpa.Tests.Integration.Controllers
{
    public class ClientControllerIntegrationTests : IClassFixture<TestWebApplicationFactory<Program>>
    {
        private readonly TestWebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;
        private readonly IFixture _fixture;
        private readonly JsonSerializerOptions _jsonOptions;

        public ClientControllerIntegrationTests(TestWebApplicationFactory<Program> factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
            _fixture = new Fixture();
            
            // Add test tenant header
            _client.DefaultRequestHeaders.Add("X-Tenant-Id", "1");
            
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
        }

        [Fact]
        public async Task CreateClient_ValidClient_ReturnsCreatedClient()
        {
            // Arrange
            var client = new Client
            {
                TenantId = 1,
                FirstName = "Alice",
                LastName = "Johnson",
                Email = "alice.johnson@example.com",
                Phone = "+1234567892",
                CreatedBy = "test-user"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/v1/clients", client);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResult<Client>>(content, _jsonOptions);

            result.Should().NotBeNull();
            result!.Success.Should().BeTrue();
            result.Data.Should().NotBeNull();
            result.Data!.FirstName.Should().Be("Alice");
            result.Data.LastName.Should().Be("Johnson");
            result.Data.Email.Should().Be("alice.johnson@example.com");
        }

        [Fact]
        public async Task CreateClient_DuplicateEmail_ReturnsBadRequest()
        {
            // Arrange
            var client = new Client
            {
                TenantId = 1,
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@example.com", // Same as existing test client
                Phone = "+1234567893",
                CreatedBy = "test-user"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/v1/clients", client);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResult<Client>>(content, _jsonOptions);

            result.Should().NotBeNull();
            result!.Success.Should().BeFalse();
            result.Message.Should().Contain("email");
        }

        [Fact]
        public async Task GetClient_ValidId_ReturnsClient()
        {
            // Act - Get the existing test client (ID: 1)
            var response = await _client.GetAsync("/api/v1/clients/1");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResult<Client>>(content, _jsonOptions);

            result.Should().NotBeNull();
            result!.Success.Should().BeTrue();
            result.Data.Should().NotBeNull();
            result.Data!.ClientId.Should().Be(1);
            result.Data.FirstName.Should().Be("John");
            result.Data.LastName.Should().Be("Doe");
        }

        [Fact]
        public async Task GetClient_InvalidId_ReturnsNotFound()
        {
            // Act
            var response = await _client.GetAsync("/api/v1/clients/999");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task GetClients_ReturnsPagedResults()
        {
            // Act
            var response = await _client.GetAsync("/api/v1/clients?page=1&size=10");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<PaginatedResult<Client>>(content, _jsonOptions);

            result.Should().NotBeNull();
            result!.Success.Should().BeTrue();
            result.Data.Should().NotBeNull();
            result.CurrentPage.Should().Be(1);
            result.PageSize.Should().Be(10);
            result.Data!.Should().HaveCountGreaterOrEqualTo(1); // At least the test client
        }

        [Fact]
        public async Task SearchClients_ValidSearchTerm_ReturnsMatchingClients()
        {
            // Act - Search for "John" which should match the test client
            var response = await _client.GetAsync("/api/v1/clients/search?searchTerm=John");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResult<IEnumerable<Client>>>(content, _jsonOptions);

            result.Should().NotBeNull();
            result!.Success.Should().BeTrue();
            result.Data.Should().NotBeNull();
            result.Data!.Should().HaveCountGreaterOrEqualTo(1);
            result.Data.First().FirstName.Should().Contain("John");
        }

        [Fact]
        public async Task UpdateClient_ValidClient_ReturnsUpdatedClient()
        {
            // Arrange - First create a client to update
            var createClient = new Client
            {
                TenantId = 1,
                FirstName = "Bob",
                LastName = "Wilson",
                Email = "bob.wilson@example.com",
                Phone = "+1234567894",
                CreatedBy = "test-user"
            };

            var createResponse = await _client.PostAsJsonAsync("/api/v1/clients", createClient);
            var createContent = await createResponse.Content.ReadAsStringAsync();
            var createResult = JsonSerializer.Deserialize<ApiResult<Client>>(createContent, _jsonOptions);
            var clientId = createResult!.Data!.ClientId;

            // Arrange - Update the client
            var updateClient = new Client
            {
                ClientId = clientId,
                TenantId = 1,
                FirstName = "Robert",
                LastName = "Wilson",
                Email = "bob.wilson@example.com",
                Phone = "+1234567894",
                ModifiedBy = "test-user"
            };

            // Act
            var response = await _client.PutAsJsonAsync($"/api/v1/clients/{clientId}", updateClient);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResult<Client>>(content, _jsonOptions);

            result.Should().NotBeNull();
            result!.Success.Should().BeTrue();
            result.Data.Should().NotBeNull();
            result.Data!.FirstName.Should().Be("Robert");
        }

        [Fact]
        public async Task DeleteClient_ValidId_DeletesClient()
        {
            // Arrange - First create a client to delete
            var createClient = new Client
            {
                TenantId = 1,
                FirstName = "Charlie",
                LastName = "Brown",
                Email = "charlie.brown@example.com",
                Phone = "+1234567895",
                CreatedBy = "test-user"
            };

            var createResponse = await _client.PostAsJsonAsync("/api/v1/clients", createClient);
            var createContent = await createResponse.Content.ReadAsStringAsync();
            var createResult = JsonSerializer.Deserialize<ApiResult<Client>>(createContent, _jsonOptions);
            var clientId = createResult!.Data!.ClientId;

            // Act
            var response = await _client.DeleteAsync($"/api/v1/clients/{clientId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResult>(content, _jsonOptions);

            result.Should().NotBeNull();
            result!.Success.Should().BeTrue();
            result.Message.Should().Contain("deleted successfully");
        }

        [Fact]
        public async Task AddClientNote_ValidNote_ReturnsCreatedNote()
        {
            // Arrange
            var note = new ClientNote
            {
                ClientId = 1,
                TenantId = 1,
                Note = "Client prefers morning appointments",
                NoteType = "General",
                CreatedBy = "test-user"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/v1/clients/1/notes", note);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResult<ClientNote>>(content, _jsonOptions);

            result.Should().NotBeNull();
            result!.Success.Should().BeTrue();
            result.Data.Should().NotBeNull();
            result.Data!.Note.Should().Be("Client prefers morning appointments");
            result.Data.ClientId.Should().Be(1);
        }

        [Fact]
        public async Task GetClientNotes_ValidClientId_ReturnsNotes()
        {
            // Arrange - First add a note
            var note = new ClientNote
            {
                ClientId = 1,
                TenantId = 1,
                Note = "Another test note",
                NoteType = "Medical",
                CreatedBy = "test-user"
            };

            await _client.PostAsJsonAsync("/api/v1/clients/1/notes", note);

            // Act
            var response = await _client.GetAsync("/api/v1/clients/1/notes");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResult<IEnumerable<ClientNote>>>(content, _jsonOptions);

            result.Should().NotBeNull();
            result!.Success.Should().BeTrue();
            result.Data.Should().NotBeNull();
            result.Data!.Should().HaveCountGreaterOrEqualTo(1);
        }
    }
}