using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SPMSAPI.Data;
using SPMSAPI.Dto.Auth;
using SPMSAPI.Dto.Users;
using SPMSAPI.IServices;

namespace SPMSAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;
        private readonly PasswordHasher<string> _hasher = new();

        public AuthService(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public async Task<(int, string, LoginResponseDto?)> LoginUser(LoginDto dto)
        {
            if (
                dto == null
                || string.IsNullOrWhiteSpace(dto.Email)
                || string.IsNullOrWhiteSpace(dto.Password)
            )
                return (1, "Invalid email or password.", null);
            var email = dto.Email.Trim();
            var u = await _context
                .Users.Include(x => x.UserRoles)
                    .ThenInclude(x => x.Role)
                .FirstOrDefaultAsync(x => x.Email == email && !x.IsDeleted);
            if (u == null || !u.IsActive)
                return (1, "Invalid email or password.", null);
            var result = _hasher.VerifyHashedPassword(email, u.PasswordHash, dto.Password);
            if (result == PasswordVerificationResult.Failed)
                return (1, "Invalid email or password.", null);
            var roles = u
                .UserRoles.Where(x => !x.Role.IsDeleted)
                .Select(x => x.Role.RoleName)
                .Distinct()
                .ToList();
            if (roles.Count == 0)
                return (1, "User has no active role.", null);
            var minutes = _config.GetValue<int?>("Jwt:ExpiryMinutes") ?? 60;
            var expires = DateTime.UtcNow.AddMinutes(minutes);
            var key =
                _config["Jwt:Key"] ?? throw new InvalidOperationException("JWT key is missing.");
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, u.UserID.ToString()),
                new(ClaimTypes.NameIdentifier, u.UserID.ToString()),
                new(ClaimTypes.Name, u.FullName),
                new(ClaimTypes.Email, u.Email),
            };
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));
            var token = new JwtSecurityToken(
                _config["Jwt:Issuer"],
                _config["Jwt:Audience"],
                claims,
                expires: expires,
                signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                    SecurityAlgorithms.HmacSha256
                )
            );
            return (
                2,
                "Login successful.",
                new LoginResponseDto
                {
                    Token = new JwtSecurityTokenHandler().WriteToken(token),
                    UserId = u.UserID,
                    FullName = u.FullName,
                    Email = u.Email,
                    Roles = roles,
                    ExpiresAt = expires,
                }
            );
        }

        public async Task<(int, string, int?)> RegisterUser(RegisterDto dto)
        {
            if (dto == null)
                return (0, "Please fill all details.", null);
            var email = dto.Email.Trim();
            if (await _context.Users.AnyAsync(x => x.Email == email && !x.IsDeleted))
                return (0, "Email already exists.", null);
            var studentRole = await _context.Roles.FirstOrDefaultAsync(x =>
                x.RoleName == "Student" && !x.IsDeleted
            );
            if (studentRole == null)
                return (1, "Student role is not configured.", null);
            var u = new Models.User
            {
                FullName = dto.FullName.Trim(),
                UserCode = dto.UserCode?.Trim(),
                Email = email,
                PasswordHash = _hasher.HashPassword(email, dto.Password),
                MobileNumber = dto.MobileNumber.Trim(),
                ProfilePicturePath = dto.ProfilePicturePath?.Trim(),
                IsActive = true,
            };
            _context.Users.Add(u);
            await _context.SaveChangesAsync();
            _context.UserRoles.Add(
                new Models.UserRole { UserID = u.UserID, RoleID = studentRole.RoleID }
            );
            await _context.SaveChangesAsync();
            return (2, "User registered successfully as Student.", u.UserID);
        }
    }
}
