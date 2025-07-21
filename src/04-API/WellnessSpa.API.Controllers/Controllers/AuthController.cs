using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WellnessSpa.API.Controllers.Base;
using WellnessSpa.API.Controllers.Common;
using WellnessSpa.API.Controllers.Services;
using WellnessSpa.API.Interfaces.Common;
using WellnessSpa.Core.Entities.Identity;
using WellnessSpa.Data.Interfaces;

namespace WellnessSpa.API.Controllers.Controllers
{
    [Route("api/v{version:apiVersion}/auth")]
    [AllowAnonymous]
    public class AuthController : BaseController
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;

        public AuthController(IUserRepository userRepository, IConfiguration configuration, ITenantContext tenantContext)
            : base(tenantContext)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public async Task<ActionResult<IApiResult<LoginResponse>>> LoginAsync(LoginRequest request)
        {
            try
            {
                // Default to tenant 1 for now
                var user = await _userRepository.GetByEmailAsync(1, request.Email);
                if (user == null || !VerifyPassword(request.Password, user.PasswordHash))
                {
                    return BadRequest(ApiResult<LoginResponse>.ErrorResult("Invalid email or password"));
                }

                // Check if user is active
                if (!user.IsActive)
                {
                    return BadRequest(ApiResult<LoginResponse>.ErrorResult("Account is inactive"));
                }

                // Generate JWT token
                var token = GenerateJwtToken(user);
                
                var response = new LoginResponse
                {
                    Token = token,
                    User = new UserInfo
                    {
                        Id = user.UserId,
                        Email = user.Email,
                        FirstName = user.Profile?.FirstName ?? "",
                        LastName = user.Profile?.LastName ?? "",
                        Role = user.Role.ToString(),
                        TenantId = user.TenantId
                    }
                };

                return Success(response, "Login successful");
            }
            catch (Exception ex)
            {
                return Error<LoginResponse>(ex.Message);
            }
        }

        [HttpPost("register")]
        public async Task<ActionResult<IApiResult<UserInfo>>> RegisterAsync(RegisterRequest request)
        {
            try
            {
                // Check if user already exists
                var existingUser = await _userRepository.GetByEmailAsync(1, request.Email);
                if (existingUser != null)
                {
                    return BadRequest(ApiResult<UserInfo>.ErrorResult("User with this email already exists"));
                }

                // Create new user
                var user = new User
                {
                    Email = request.Email,
                    PasswordHash = HashPassword(request.Password),
                    Role = Enum.Parse<WellnessSpa.Core.Entities.Enums.UserRole>(request.Role ?? "Client"),
                    TenantId = request.TenantId ?? 1, // Default tenant
                    IsActive = true,
                    CreatedOn = DateTime.UtcNow,
                    ModifiedOn = DateTime.UtcNow,
                    Status = 1
                };

                var createdUser = await _userRepository.CreateAsync(user);
                
                var userInfo = new UserInfo
                {
                    Id = createdUser.UserId,
                    Email = createdUser.Email,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    Role = createdUser.Role.ToString(),
                    TenantId = createdUser.TenantId
                };

                return Success(userInfo, "User registered successfully");
            }
            catch (Exception ex)
            {
                return Error<UserInfo>(ex.Message);
            }
        }

        [HttpPost("refresh")]
        [Authorize]
        public async Task<ActionResult<IApiResult<string>>> RefreshTokenAsync()
        {
            try
            {
                var userId = GetCurrentUserId();
                var user = await _userRepository.GetByIdAsync(userId, TenantId);
                
                if (user == null || !user.IsActive)
                {
                    return BadRequest(ApiResult<string>.ErrorResult("User not found or inactive"));
                }

                var token = GenerateJwtToken(user);
                return Success(token, "Token refreshed successfully");
            }
            catch (Exception ex)
            {
                return Error<string>(ex.Message);
            }
        }

        [HttpPost("logout")]
        [Authorize]
        public ActionResult<IApiResult> LogoutAsync()
        {
            // With JWT, logout is handled client-side by removing the token
            return Success("Logged out successfully");
        }

        [HttpGet("profile")]
        [Authorize]
        public async Task<ActionResult<IApiResult<UserInfo>>> GetProfileAsync()
        {
            try
            {
                var userId = GetCurrentUserId();
                var user = await _userRepository.GetByIdAsync(userId, TenantId);
                
                if (user == null)
                {
                    return NotFound(ApiResult<UserInfo>.ErrorResult("User not found"));
                }

                var userInfo = new UserInfo
                {
                    Id = user.UserId,
                    Email = user.Email,
                    FirstName = user.Profile?.FirstName ?? "",
                    LastName = user.Profile?.LastName ?? "",
                    Role = user.Role.ToString(),
                    TenantId = user.TenantId
                };

                return Success(userInfo);
            }
            catch (Exception ex)
            {
                return Error<UserInfo>(ex.Message);
            }
        }

        private string GenerateJwtToken(User user)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, $"{user.Profile?.FirstName ?? ""} {user.Profile?.LastName ?? ""}"),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                new Claim("tenant_id", user.TenantId.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToInt32(jwtSettings["ExpiryInMinutes"])),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private string HashPassword(string password)
        {
            // Use BCrypt for password hashing in production
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        private bool VerifyPassword(string password, string hashedPassword)
        {
            // Use BCrypt for password verification in production
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            return userIdClaim != null ? int.Parse(userIdClaim.Value) : 0;
        }

        [HttpPost("create-admin")]
        public async Task<ActionResult<IApiResult<UserInfo>>> CreateAdminUserAsync()
        {
            try
            {
                // Check if admin already exists
                var existingAdmin = await _userRepository.GetByEmailAsync(1, "admin@wellnessspa.com");
                if (existingAdmin != null)
                {
                    return BadRequest(ApiResult<UserInfo>.ErrorResult("Admin user already exists"));
                }

                // Create admin user
                var adminUser = new User
                {
                    Email = "admin@wellnessspa.com",
                    PasswordHash = HashPassword("admin123"),
                    Role = WellnessSpa.Core.Entities.Enums.UserRole.TenantAdmin,
                    TenantId = 1,
                    IsActive = true,
                    CreatedOn = DateTime.UtcNow,
                    ModifiedOn = DateTime.UtcNow,
                    Status = 1
                };

                var createdUser = await _userRepository.CreateAsync(adminUser);
                
                var userInfo = new UserInfo
                {
                    Id = createdUser.UserId,
                    Email = createdUser.Email,
                    FirstName = "Admin",
                    LastName = "User",
                    Role = createdUser.Role.ToString(),
                    TenantId = createdUser.TenantId
                };

                return Success(userInfo, "Admin user created successfully");
            }
            catch (Exception ex)
            {
                return Error<UserInfo>(ex.Message);
            }
        }
    }

    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class RegisterRequest
    {
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? Role { get; set; }
        public int? TenantId { get; set; }
    }

    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public UserInfo User { get; set; } = new();
    }

    public class UserInfo
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int TenantId { get; set; }
    }
}