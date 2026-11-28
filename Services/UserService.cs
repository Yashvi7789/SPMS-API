using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SPMSAPI.Data;
using SPMSAPI.Dto.Users;
using SPMSAPI.GenericResponce;
using SPMSAPI.IServices;

namespace SPMSAPI.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<string> _hasher = new();

        public UserService(AppDbContext context) => _context = context;

        private static ResUserDto Map(Models.User x) =>
            new()
            {
                UserId = x.UserID,
                FullName = x.FullName,
                UserCode = x.UserCode,
                Email = x.Email,
                MobileNumber = x.MobileNumber,
                ProfilePicturePath = x.ProfilePicturePath,
                IsActive = x.IsActive,
                IsDeleted = x.IsDeleted,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt,
                Roles = x
                    .UserRoles.Where(r => !r.Role.IsDeleted)
                    .Select(r => r.Role.RoleName)
                    .ToList(),
            };

        public async Task<(int, string, ResUserDto?)> AddUser(CreateUserDto dto)
        {
            if (dto == null)
                return (0, "Please fill user details.", null);
            var email = dto.Email.Trim();
            if (await _context.Users.AnyAsync(x => x.Email == email && !x.IsDeleted))
                return (2, "Email already exists.", null);
            var roleId = dto.RoleId;
            if (!await _context.Roles.AnyAsync(r => r.RoleID == roleId && !r.IsDeleted))
                return (1, "Role not found.", null);
            var u = new Models.User
            {
                FullName = dto.FullName.Trim(),
                UserCode = dto.UserCode?.Trim(),
                Email = email,
                PasswordHash = _hasher.HashPassword(email, dto.Password),
                MobileNumber = dto.MobileNumber.Trim(),
                ProfilePicturePath = dto.ProfilePicturePath?.Trim(),
                IsActive = dto.IsActive,
            };
            _context.Users.Add(u);
            await _context.SaveChangesAsync();
            _context.UserRoles.Add(new Models.UserRole { UserID = u.UserID, RoleID = roleId });
            await _context.SaveChangesAsync();
            u = await _context
                .Users.Include(x => x.UserRoles)
                    .ThenInclude(x => x.Role)
                .FirstAsync(x => x.UserID == u.UserID);
            return (3, "User added successfully.", Map(u));
        }

        public async Task<(int, string, ResUserDto?)> GetUser(int id)
        {
            var u = await _context
                .Users.Include(x => x.UserRoles)
                    .ThenInclude(x => x.Role)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.UserID == id && !x.IsDeleted);
            return u == null
                ? (1, "User not found.", null)
                : (3, "User fetched successfully.", Map(u));
        }

        public async Task<(int, string, PageResponce<ResUserDto>)> GetAllUsers(
            ReqUserPaginationDto dto
        )
        {
            dto ??= new();
            dto.PageNumber = Math.Max(1, dto.PageNumber);
            dto.PageSize = Math.Clamp(dto.PageSize, 1, 100);
            var q = _context
                .Users.Include(x => x.UserRoles)
                    .ThenInclude(x => x.Role)
                .AsNoTracking()
                .Where(x => !x.IsDeleted);
            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                var s = dto.Search.Trim();
                q = q.Where(x =>
                    x.FullName.Contains(s)
                    || x.Email.Contains(s)
                    || (x.UserCode != null && x.UserCode.Contains(s))
                );
            }
            q = (dto.SortBy?.Trim().ToLower(), dto.SortOrder.Trim().ToLower()) switch
            {
                ("fullname", "desc") => q.OrderByDescending(x => x.FullName),
                ("fullname", _) => q.OrderBy(x => x.FullName),
                ("createdat", "desc") => q.OrderByDescending(x => x.CreatedAt),
                ("createdat", _) => q.OrderBy(x => x.CreatedAt),
                _ => q.OrderBy(x => x.UserID),
            };
            var total = await q.CountAsync();
            var users = await q.Skip((dto.PageNumber - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToListAsync();
            var page = new PageResponce<ResUserDto>
            {
                Items = users.Select(Map).ToList(),
                PageNumber = dto.PageNumber,
                PageSize = dto.PageSize,
                TotalRecords = total,
                TotalPages = (int)Math.Ceiling(total / (double)dto.PageSize),
            };
            return (3, "Users fetched successfully.", page);
        }

        public async Task<(int, string, ResUserDto?)> UpdateUser(int id, UpdateUserDto dto)
        {
            if (dto == null)
                return (0, "Please fill user details.", null);
            var u = await _context
                .Users.Include(x => x.UserRoles)
                    .ThenInclude(x => x.Role)
                .FirstOrDefaultAsync(x => x.UserID == id && !x.IsDeleted);
            if (u == null)
                return (1, "User not found.", null);
            var email = dto.Email.Trim();
            if (
                !string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase)
                && await _context.Users.AnyAsync(x =>
                    x.UserID != id && !x.IsDeleted && x.Email == email
                )
            )
                return (2, "Email already exists.", null);
            u.FullName = dto.FullName.Trim();
            u.UserCode = dto.UserCode?.Trim();
            u.Email = email;
            u.MobileNumber = dto.MobileNumber.Trim();
            u.ProfilePicturePath = dto.ProfilePicturePath?.Trim();
            u.IsActive = dto.IsActive;
            u.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return (3, "User updated successfully.", Map(u));
        }

        public async Task<(int, string, ResUserDto?)> SoftDeleteUser(int id)
        {
            var u = await _context
                .Users.Include(x => x.UserRoles)
                    .ThenInclude(x => x.Role)
                .FirstOrDefaultAsync(x => x.UserID == id);
            if (u == null)
                return (0, "User not found.", null);
            if (u.IsDeleted)
                return (1, "User is already deleted.", null);
            u.IsDeleted = true;
            u.DeletedAt = DateTime.UtcNow;
            u.IsActive = false;
            u.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return (3, "User deleted successfully.", Map(u));
        }

        public async Task<(int, string, ResUserDto?)> RestoreUser(int id)
        {
            var u = await _context
                .Users.Include(x => x.UserRoles)
                    .ThenInclude(x => x.Role)
                .FirstOrDefaultAsync(x => x.UserID == id);
            if (u == null)
                return (0, "User not found.", null);
            if (!u.IsDeleted)
                return (1, "User is already active.", null);
            u.IsDeleted = false;
            u.IsActive = true;
            u.DeletedAt = null;
            u.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return (3, "User restored successfully.", Map(u));
        }
    }
}
