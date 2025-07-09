using Dapper;
using WellnessSpa.Core.Entities.Clients;
using WellnessSpa.Data.Interfaces;
using WellnessSpa.Data.Repositories.Base;
using WellnessSpa.Data.Repositories.Infrastructure;

namespace WellnessSpa.Data.Repositories
{
    public class ClientRepository : BaseRepository<Client>, IClientRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public ClientRepository(IDbConnectionFactory connectionFactory)
            : base(connectionFactory.GetConnectionString(), "Clients")
        {
            _connectionFactory = connectionFactory;
        }

        protected override string GetIdPropertyName() => "ClientId";

        public async Task<IEnumerable<Client>> GetAllAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Clients 
                WHERE TenantId = @TenantId AND Status > 0
                ORDER BY FirstName, LastName";

            return await connection.QueryAsync<Client>(sql, new { TenantId = tenantId });
        }

        public async Task<Client?> GetByEmailAsync(int tenantId, string email)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Clients 
                WHERE Email = @Email AND TenantId = @TenantId AND Status > 0";

            return await connection.QuerySingleOrDefaultAsync<Client>(sql, new { Email = email, TenantId = tenantId });
        }

        public async Task<Client?> GetByPhoneAsync(int tenantId, string phone)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Clients 
                WHERE Phone = @Phone AND TenantId = @TenantId AND Status > 0";

            return await connection.QuerySingleOrDefaultAsync<Client>(sql, new { Phone = phone, TenantId = tenantId });
        }

        public async Task<IEnumerable<Client>> GetActiveClientsAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Clients 
                WHERE TenantId = @TenantId AND Status > 0
                ORDER BY FirstName, LastName";

            return await connection.QueryAsync<Client>(sql, new { TenantId = tenantId });
        }

        public async Task<IEnumerable<Client>> SearchAsync(int tenantId, string searchTerm)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Clients 
                WHERE TenantId = @TenantId 
                AND Status > 0
                AND (
                    FirstName LIKE @SearchTerm OR 
                    LastName LIKE @SearchTerm OR 
                    Email LIKE @SearchTerm OR 
                    Phone LIKE @SearchTerm
                )
                ORDER BY FirstName, LastName";

            var searchPattern = $"%{searchTerm}%";
            return await connection.QueryAsync<Client>(sql, new { SearchTerm = searchPattern, TenantId = tenantId });
        }

        public async Task<IEnumerable<Client>> GetVipClientsAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Clients 
                WHERE TenantId = @TenantId 
                AND Status > 0 
                AND VIPStatus = 'VIP'
                ORDER BY FirstName, LastName";

            return await connection.QueryAsync<Client>(sql, new { TenantId = tenantId });
        }

        public async Task<IEnumerable<Client>> GetNewClientsAsync(int tenantId, int days = 30)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Clients 
                WHERE TenantId = @TenantId 
                AND Status > 0 
                AND CreatedOn >= DATEADD(day, -@Days, GETUTCDATE())
                ORDER BY CreatedOn DESC";

            return await connection.QueryAsync<Client>(sql, new { TenantId = tenantId, Days = days });
        }

        public async Task<IEnumerable<Client>> GetInactiveClientsAsync(int tenantId, int days = 90)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Clients 
                WHERE TenantId = @TenantId 
                AND Status > 0 
                AND (LastVisitDate IS NULL OR LastVisitDate <= DATEADD(day, -@Days, GETUTCDATE()))
                ORDER BY LastVisitDate DESC";

            return await connection.QueryAsync<Client>(sql, new { TenantId = tenantId, Days = days });
        }

        public async Task<ClientProfile?> GetClientProfileAsync(int tenantId, int clientId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM ClientProfiles 
                WHERE ClientId = @ClientId AND TenantId = @TenantId AND Status > 0";

            return await connection.QuerySingleOrDefaultAsync<ClientProfile>(sql, new { ClientId = clientId, TenantId = tenantId });
        }

        public async Task<bool> UpdateClientProfileAsync(ClientProfile profile)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                UPDATE ClientProfiles 
                SET DateOfBirth = @DateOfBirth,
                    Gender = @Gender,
                    Address = @Address,
                    City = @City,
                    Country = @Country,
                    EmergencyContactName = @EmergencyContactName,
                    EmergencyContactPhone = @EmergencyContactPhone,
                    MedicalConditions = @MedicalConditions,
                    Allergies = @Allergies,
                    Medications = @Medications,
                    Preferences = @Preferences,
                    Notes = @Notes,
                    ProfileImageUrl = @ProfileImageUrl,
                    ModifiedOn = @ModifiedOn,
                    ModifiedBy = @ModifiedBy
                WHERE ClientProfileId = @ClientProfileId AND TenantId = @TenantId";

            var rowsAffected = await connection.ExecuteAsync(sql, profile);
            return rowsAffected > 0;
        }

        public async Task<IEnumerable<ClientNote>> GetClientNotesAsync(int tenantId, int clientId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM ClientNotes 
                WHERE ClientId = @ClientId AND TenantId = @TenantId AND Status > 0
                ORDER BY CreatedOn DESC";

            return await connection.QueryAsync<ClientNote>(sql, new { ClientId = clientId, TenantId = tenantId });
        }

        public async Task<ClientNote> AddClientNoteAsync(ClientNote note)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                INSERT INTO ClientNotes 
                (ClientId, TenantId, NoteType, Note, IsPrivate, AlertFlag, Status, CreatedOn, CreatedBy, ModifiedOn, ModifiedBy)
                OUTPUT INSERTED.*
                VALUES 
                (@ClientId, @TenantId, @NoteType, @Note, @IsPrivate, @AlertFlag, @Status, @CreatedOn, @CreatedBy, @ModifiedOn, @ModifiedBy)";

            return await connection.QuerySingleAsync<ClientNote>(sql, note);
        }
    }
}