using Dapper;
using WellnessSpa.Core.Entities.Identity;
using WellnessSpa.Data.Interfaces;
using WellnessSpa.Data.Repositories.Base;
using WellnessSpa.Data.Repositories.Infrastructure;

namespace WellnessSpa.Data.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public UserRepository(IDbConnectionFactory connectionFactory)
            : base(connectionFactory.GetConnectionString(), "Users")
        {
            _connectionFactory = connectionFactory;
        }

        protected override string GetIdPropertyName() => "UserId";

        public async Task<IEnumerable<User>> GetAllAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Users 
                WHERE TenantId = @TenantId AND Status > 0
                ORDER BY CreatedOn DESC";

            return await connection.QueryAsync<User>(sql, new { TenantId = tenantId });
        }

        public async Task<User?> GetByEmailAsync(int tenantId, string email)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            const string sql = @"
                SELECT * FROM Users 
                WHERE TenantId = @TenantId AND Email = @Email AND Status > 0";
            
            return await connection.QueryFirstOrDefaultAsync<User>(sql, new { TenantId = tenantId, Email = email });
        }

        public async Task<User?> GetByRefreshTokenAsync(string refreshToken)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            const string sql = @"
                SELECT * FROM Users 
                WHERE RefreshToken = @RefreshToken AND RefreshTokenExpiryTime > GETUTCDATE() AND Status > 0";
            
            return await connection.QueryFirstOrDefaultAsync<User>(sql, new { RefreshToken = refreshToken });
        }

        public async Task<IEnumerable<User>> GetByRoleAsync(int tenantId, int role)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            const string sql = @"
                SELECT * FROM Users 
                WHERE TenantId = @TenantId AND Role = @Role AND Status > 0
                ORDER BY CreatedOn DESC";
            
            return await connection.QueryAsync<User>(sql, new { TenantId = tenantId, Role = role });
        }

        public async Task<bool> UpdatePasswordAsync(int tenantId, int userId, string passwordHash, string salt)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            const string sql = @"
                UPDATE Users 
                SET PasswordHash = @PasswordHash, Salt = @Salt, ModifiedOn = GETUTCDATE(), ModifiedBy = @ModifiedBy
                WHERE TenantId = @TenantId AND UserId = @UserId AND Status > 0";
            
            var result = await connection.ExecuteAsync(sql, new 
            { 
                TenantId = tenantId, 
                UserId = userId, 
                PasswordHash = passwordHash, 
                Salt = salt,
                ModifiedBy = "system"
            });
            
            return result > 0;
        }

        public async Task<bool> UpdateRefreshTokenAsync(int tenantId, int userId, string refreshToken, DateTime expiryTime)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            const string sql = @"
                UPDATE Users 
                SET RefreshToken = @RefreshToken, RefreshTokenExpiryTime = @ExpiryTime, ModifiedOn = GETUTCDATE(), ModifiedBy = @ModifiedBy
                WHERE TenantId = @TenantId AND UserId = @UserId AND Status > 0";
            
            var result = await connection.ExecuteAsync(sql, new 
            { 
                TenantId = tenantId, 
                UserId = userId, 
                RefreshToken = refreshToken, 
                ExpiryTime = expiryTime,
                ModifiedBy = "system"
            });
            
            return result > 0;
        }

        public async Task<bool> UpdateLastLoginAsync(int tenantId, int userId, DateTime lastLogin)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            const string sql = @"
                UPDATE Users 
                SET LastLoginDate = @LastLogin, ModifiedOn = GETUTCDATE(), ModifiedBy = @ModifiedBy
                WHERE TenantId = @TenantId AND UserId = @UserId AND Status > 0";
            
            var result = await connection.ExecuteAsync(sql, new 
            { 
                TenantId = tenantId, 
                UserId = userId, 
                LastLogin = lastLogin,
                ModifiedBy = "system"
            });
            
            return result > 0;
        }

        public async Task<bool> ConfirmEmailAsync(int tenantId, int userId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            const string sql = @"
                UPDATE Users 
                SET EmailConfirmed = 1, ModifiedOn = GETUTCDATE(), ModifiedBy = @ModifiedBy
                WHERE TenantId = @TenantId AND UserId = @UserId AND Status > 0";
            
            var result = await connection.ExecuteAsync(sql, new 
            { 
                TenantId = tenantId, 
                UserId = userId,
                ModifiedBy = "system"
            });
            
            return result > 0;
        }

        public async Task<bool> SetPasswordResetTokenAsync(int tenantId, int userId, string resetToken, DateTime expiry)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            const string sql = @"
                UPDATE Users 
                SET PasswordResetToken = @ResetToken, PasswordResetExpiry = @Expiry, ModifiedOn = GETUTCDATE(), ModifiedBy = @ModifiedBy
                WHERE TenantId = @TenantId AND UserId = @UserId AND Status > 0";
            
            var result = await connection.ExecuteAsync(sql, new 
            { 
                TenantId = tenantId, 
                UserId = userId, 
                ResetToken = resetToken, 
                Expiry = expiry,
                ModifiedBy = "system"
            });
            
            return result > 0;
        }

        public async Task<bool> ClearPasswordResetTokenAsync(int tenantId, int userId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            const string sql = @"
                UPDATE Users 
                SET PasswordResetToken = NULL, PasswordResetExpiry = NULL, ModifiedOn = GETUTCDATE(), ModifiedBy = @ModifiedBy
                WHERE TenantId = @TenantId AND UserId = @UserId AND Status > 0";
            
            var result = await connection.ExecuteAsync(sql, new 
            { 
                TenantId = tenantId, 
                UserId = userId,
                ModifiedBy = "system"
            });
            
            return result > 0;
        }
    }
}