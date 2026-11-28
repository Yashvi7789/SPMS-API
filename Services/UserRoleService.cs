using Microsoft.EntityFrameworkCore;
using SPMSAPI.Data;
using SPMSAPI.Dto.UserRoles;
using SPMSAPI.GenericResponce;
using SPMSAPI.IServices;

namespace SPMSAPI.Services
{
    public class UserRoleService : IUserRoleService
    {
        private readonly AppDbContext _context;

        public UserRoleService(AppDbContext context) => _context = context;

        private static ResUserRoleDto Map(Models.UserRole x) =>
            new()
            {
                UserRoleId = x.UserRoleID,
                UserId = x.UserID,
                RoleId = x.RoleID,
                UserName = x.User.FullName,
                RoleName = x.Role.RoleName,
            };

        public async Task<(int, string, ResUserRoleDto?)> Assign(ReqAssignUserRoleDto dto)
        {
            if (dto == null)
                return (0, "Please fill user and role.", null);
            var u = await _context.Users.FirstOrDefaultAsync(x =>
                x.UserID == dto.UserId && !x.IsDeleted
            );
            var r = await _context.Roles.FirstOrDefaultAsync(x =>
                x.RoleID == dto.RoleId && !x.IsDeleted
            );
            if (u == null || r == null)
                return (1, "User or role not found.", null);
            if (
                await _context.UserRoles.AnyAsync(x =>
                    x.UserID == dto.UserId && x.RoleID == dto.RoleId
                )
            )
                return (2, "Role is already assigned to this user.", null);
            var ur = new Models.UserRole { UserID = dto.UserId, RoleID = dto.RoleId };
            _context.UserRoles.Add(ur);
            await _context.SaveChangesAsync();
            await _context.Entry(ur).Reference(x => x.User).LoadAsync();
            await _context.Entry(ur).Reference(x => x.Role).LoadAsync();
            return (3, "Role assigned successfully.", Map(ur));
        }

        public async Task<(int, string, ResUserRoleDto?)> Remove(int userId, int roleId)
        {
            var ur = await _context
                .UserRoles.Include(x => x.User)
                .Include(x => x.Role)
                .FirstOrDefaultAsync(x => x.UserID == userId && x.RoleID == roleId);
            if (ur == null)
                return (0, "User role assignment not found.", null);
            var activeRoleCount = await _context.UserRoles.CountAsync(x =>
                x.UserID == userId && !x.User.IsDeleted && !x.Role.IsDeleted
            );
            if (activeRoleCount <= 1)
                return (2, "User must have at least one active role.", null);
            var result = Map(ur);
            _context.UserRoles.Remove(ur);
            await _context.SaveChangesAsync();
            return (2, "Role removed successfully.", result);
        }

        public async Task<(int, string, List<ResUserRoleDto>)> GetByUser(int userId)
        {
            var items = await _context
                .UserRoles.Include(x => x.User)
                .Include(x => x.Role)
                .Where(x => x.UserID == userId && !x.User.IsDeleted && !x.Role.IsDeleted)
                .Select(x => new ResUserRoleDto
                {
                    UserRoleId = x.UserRoleID,
                    UserId = x.UserID,
                    RoleId = x.RoleID,
                    UserName = x.User.FullName,
                    RoleName = x.Role.RoleName,
                })
                .ToListAsync();
            return (2, "User roles fetched successfully.", items);
        }

        public async Task<(int, string, PageResponce<ResUserRoleDto>)> GetAll(
            int pageNumber,
            int pageSize
        )
        {
            pageNumber = Math.Max(1, pageNumber);
            pageSize = Math.Clamp(pageSize, 1, 100);
            var q = _context
                .UserRoles.Include(x => x.User)
                .Include(x => x.Role)
                .Where(x => !x.User.IsDeleted && !x.Role.IsDeleted);
            var total = await q.CountAsync();
            var items = await q.OrderBy(x => x.UserRoleID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new ResUserRoleDto
                {
                    UserRoleId = x.UserRoleID,
                    UserId = x.UserID,
                    RoleId = x.RoleID,
                    UserName = x.User.FullName,
                    RoleName = x.Role.RoleName,
                })
                .ToListAsync();
            return (
                2,
                "User roles fetched successfully.",
                new PageResponce<ResUserRoleDto>
                {
                    Items = items,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalRecords = total,
                    TotalPages = (int)Math.Ceiling(total / (double)pageSize),
                }
            );
        }
    }
}
