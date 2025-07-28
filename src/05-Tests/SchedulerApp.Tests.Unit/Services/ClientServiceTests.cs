using AutoFixture;
using AutoFixture.Xunit2;
using FluentAssertions;
using Moq;
using WellnessSpa.Business.Services;
using WellnessSpa.Core.Entities.Clients;
using WellnessSpa.Data.Interfaces;
using Xunit;

namespace WellnessSpa.Tests.Unit.Services
{
    public class ClientServiceTests
    {
        private readonly Mock<IClientRepository> _mockClientRepository;
        private readonly ClientService _clientService;
        private readonly IFixture _fixture;

        public ClientServiceTests()
        {
            _mockClientRepository = new Mock<IClientRepository>();
            _clientService = new ClientService(_mockClientRepository.Object);

            _fixture = new Fixture();
            _fixture.Behaviors.OfType<ThrowingRecursionBehavior>().ToList()
                .ForEach(b => _fixture.Behaviors.Remove(b));
            _fixture.Behaviors.Add(new OmitOnRecursionBehavior());
        }

        [Theory]
        [AutoData]
        public async Task CreateClientAsync_ValidClient_ReturnsClient(Client client)
        {
            // Arrange
            client.ClientId = 0; // New client
            var createdClient = _fixture.Build<Client>()
                .FromSeed(client)
                .With(c => c.ClientId, 1)
                .Create();

            _mockClientRepository.Setup(x => x.GetByEmailAsync(client.TenantId, client.Email))
                .ReturnsAsync((Client?)null);
            _mockClientRepository.Setup(x => x.CreateAsync(It.IsAny<Client>()))
                .ReturnsAsync(createdClient);

            // Act
            var result = await _clientService.CreateClientAsync(client);

            // Assert
            result.Should().NotBeNull();
            result.ClientId.Should().Be(createdClient.ClientId);
            result.Email.Should().Be(client.Email);
            result.FirstName.Should().Be(client.FirstName);
        }

        [Theory]
        [AutoData]
        public async Task CreateClientAsync_DuplicateEmail_ThrowsException(Client client)
        {
            // Arrange
            var existingClient = _fixture.Create<Client>();
            
            _mockClientRepository.Setup(x => x.GetByEmailAsync(client.TenantId, client.Email))
                .ReturnsAsync(existingClient);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => 
                _clientService.CreateClientAsync(client));
        }

        [Theory]
        [AutoData]
        public async Task GetClientAsync_ValidId_ReturnsClient(Client client)
        {
            // Arrange
            var tenantId = 1;
            client.TenantId = tenantId;

            _mockClientRepository.Setup(x => x.GetByIdAsync(client.ClientId, tenantId))
                .ReturnsAsync(client);

            // Act
            var result = await _clientService.GetClientAsync(client.ClientId, tenantId);

            // Assert
            result.Should().NotBeNull();
            result!.ClientId.Should().Be(client.ClientId);
            result.Email.Should().Be(client.Email);
        }

        [Theory]
        [AutoData]
        public async Task GetClientAsync_InvalidId_ReturnsNull(int clientId)
        {
            // Arrange
            var tenantId = 1;

            _mockClientRepository.Setup(x => x.GetByIdAsync(clientId, tenantId))
                .ReturnsAsync((Client?)null);

            // Act
            var result = await _clientService.GetClientAsync(clientId, tenantId);

            // Assert
            result.Should().BeNull();
        }

        [Theory]
        [AutoData]
        public async Task SearchClientsAsync_ValidSearchTerm_ReturnsClients(List<Client> clients, string searchTerm)
        {
            // Arrange
            var tenantId = 1;
            clients.ForEach(c => c.TenantId = tenantId);

            _mockClientRepository.Setup(x => x.SearchAsync(tenantId, searchTerm))
                .ReturnsAsync(clients);

            // Act
            var result = await _clientService.SearchClientsAsync(tenantId, searchTerm);

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(clients.Count);
        }

        [Theory]
        [AutoData]
        public async Task UpdateClientAsync_ValidClient_ReturnsUpdatedClient(Client client)
        {
            // Arrange
            var existingClient = _fixture.Build<Client>()
                .With(c => c.ClientId, client.ClientId)
                .With(c => c.TenantId, client.TenantId)
                .Create();

            _mockClientRepository.Setup(x => x.GetByIdAsync(client.ClientId, client.TenantId))
                .ReturnsAsync(existingClient);
            _mockClientRepository.Setup(x => x.UpdateAsync(It.IsAny<Client>()))
                .ReturnsAsync(true);
            _mockClientRepository.Setup(x => x.GetByIdAsync(client.ClientId, client.TenantId))
                .ReturnsAsync(client);

            // Act
            var result = await _clientService.UpdateClientAsync(client);

            // Assert
            result.Should().NotBeNull();
            result.ClientId.Should().Be(client.ClientId);
        }

        [Theory]
        [AutoData]
        public async Task UpdateClientAsync_ClientNotFound_ThrowsException(Client client)
        {
            // Arrange
            _mockClientRepository.Setup(x => x.GetByIdAsync(client.ClientId, client.TenantId))
                .ReturnsAsync((Client?)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => 
                _clientService.UpdateClientAsync(client));
        }

        [Theory]
        [AutoData]
        public async Task GetVipClientsAsync_HasVipClients_ReturnsClients(List<Client> vipClients)
        {
            // Arrange
            var tenantId = 1;
            vipClients.ForEach(c => c.TenantId = tenantId);

            _mockClientRepository.Setup(x => x.GetVipClientsAsync(tenantId))
                .ReturnsAsync(vipClients);

            // Act
            var result = await _clientService.GetVipClientsAsync(tenantId);

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(vipClients.Count);
        }

        [Theory]
        [AutoData]
        public async Task AddClientNoteAsync_ValidNote_ReturnsNote(ClientNote note)
        {
            // Arrange
            note.ClientNoteId = 0; // New note
            var createdNote = _fixture.Build<ClientNote>()
                .FromSeed(note)
                .With(n => n.ClientNoteId, 1)
                .Create();

            _mockClientRepository.Setup(x => x.AddClientNoteAsync(It.IsAny<ClientNote>()))
                .ReturnsAsync(createdNote);

            // Act
            var result = await _clientService.AddClientNoteAsync(note);

            // Assert
            result.Should().NotBeNull();
            result.ClientNoteId.Should().Be(createdNote.ClientNoteId);
            result.Note.Should().Be(note.Note);
        }

        [Theory]
        [AutoData]
        public async Task GetNewClientsAsync_ValidDays_ReturnsNewClients(List<Client> newClients, int days)
        {
            // Arrange
            var tenantId = 1;
            newClients.ForEach(c => c.TenantId = tenantId);

            _mockClientRepository.Setup(x => x.GetNewClientsAsync(tenantId, days))
                .ReturnsAsync(newClients);

            // Act
            var result = await _clientService.GetNewClientsAsync(tenantId, days);

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(newClients.Count);
        }
    }
}