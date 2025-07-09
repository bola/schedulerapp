using WellnessSpa.Core.Entities.Identity;
using WellnessSpa.Data.Interfaces.Base;

namespace WellnessSpa.Data.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetByEmailAsync(int tenantId, string email);
        Task<User?> GetByRefreshTokenAsync(string refreshToken);
        Task<IEnumerable<User>> GetByRoleAsync(int tenantId, int role);
        Task<bool> UpdatePasswordAsync(int tenantId, int userId, string passwordHash, string salt);
        Task<bool> UpdateRefreshTokenAsync(int tenantId, int userId, string refreshToken, DateTime expiryTime);
        Task<bool> UpdateLastLoginAsync(int tenantId, int userId, DateTime lastLogin);
        Task<bool> ConfirmEmailAsync(int tenantId, int userId);
        Task<bool> SetPasswordResetTokenAsync(int tenantId, int userId, string resetToken, DateTime expiry);
        Task<bool> ClearPasswordResetTokenAsync(int tenantId, int userId);
    }
}