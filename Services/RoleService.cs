using Microsoft.EntityFrameworkCore;
using SPMSAPI.Data;
using SPMSAPI.Dto.Roles;
using SPMSAPI.GenericResponce;
using SPMSAPI.IServices;

namespace SPMSAPI.Services
{
    public class RoleService : IRoleService
    {
        private readonly AppDbContext _context;

        public RoleService(AppDbContext context) => _context = context;

        private static ResRoleDto Map(Models.Role x) =>
            new()
            {
                RoleId = x.RoleID,
                RoleName = x.RoleName,
                Description = x.Description,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt,
                IsDeleted = x.IsDeleted,
                DeletedAt = x.DeletedAt,
            };

        public async Task<(int, string, ResRoleDto?)> AddRole(ReqAddRoleDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.RoleName))
                return (0, "Please fill role details.", null);
            var name = dto.RoleName.Trim();
            if (
                await _context.Roles.AnyAsync(x =>
                    x.RoleName.ToLower() == name.ToLower() && !x.IsDeleted
                )
            )
                return (1, "Role name already exists.", null);
            var r = new Models.Role { RoleName = name, Description = dto.Description?.Trim() };
            _context.Roles.Add(r);
            await _context.SaveChangesAsync();
            return (2, "Role added successfully.", Map(r));
        }

        public async Task<(int, string, ResRoleDto?)> GetRole(int id)
        {
            if (id <= 0)
                return (0, "Invalid role id.", null);
            var r = await _context
                .Roles.AsNoTracking()
                .FirstOrDefaultAsync(x => x.RoleID == id && !x.IsDeleted);
            return r == null
                ? (1, "Role not found.", null)
                : (2, "Role fetched successfully.", Map(r));
        }

        public async Task<(int, string, PageResponce<ResRoleDto>)> GetAllRoles(
            ReqRolePaginationDto dto
        )
        {
            dto ??= new();
            dto.PageNumber = Math.Max(1, dto.PageNumber);
            dto.PageSize = Math.Clamp(dto.PageSize, 1, 100);
            var q = _context.Roles.AsNoTracking().Where(x => !x.IsDeleted);
            if (!string.IsNullOrWhiteSpace(dto.Search))
                q = q.Where(x =>
                    x.RoleName.Contains(dto.Search)
                    || (x.Description != null && x.Description.Contains(dto.Search))
                );
            q = dto.SortBy?.ToLower() switch
            {
                "rolename" when dto.SortOrder.ToLower() == "desc" => q.OrderByDescending(x =>
                    x.RoleName
                ),
                "rolename" => q.OrderBy(x => x.RoleName),
                "createdat" when dto.SortOrder.ToLower() == "desc" => q.OrderByDescending(x =>
                    x.CreatedAt
                ),
                "createdat" => q.OrderBy(x => x.CreatedAt),
                _ => q.OrderBy(x => x.RoleID),
            };
            var total = await q.CountAsync();
            var items = await q.Skip((dto.PageNumber - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .Select(x => new ResRoleDto
                {
                    RoleId = x.RoleID,
                    RoleName = x.RoleName,
                    Description = x.Description,
                    CreatedAt = x.CreatedAt,
                    UpdatedAt = x.UpdatedAt,
                    IsDeleted = x.IsDeleted,
                    DeletedAt = x.DeletedAt,
                })
                .ToListAsync();
            var page = new PageResponce<ResRoleDto>
            {
                Items = items,
                PageNumber = dto.PageNumber,
                PageSize = dto.PageSize,
                TotalRecords = total,
                TotalPages = (int)Math.Ceiling(total / (double)dto.PageSize),
            };
            return (2, "Roles fetched successfully.", page);
        }

        public async Task<(int, string, ResRoleDto?)> UpdateRole(int id, ReqUpdateRoleDto dto)
        {
            if (dto == null)
                return (0, "Please fill role details.", null);
            var r = await _context.Roles.FirstOrDefaultAsync(x => x.RoleID == id && !x.IsDeleted);
            if (r == null)
                return (1, "Role not found.", null);
            if (
                !string.IsNullOrWhiteSpace(dto.RoleName)
                && await _context.Roles.AnyAsync(x =>
                    x.RoleID != id
                    && !x.IsDeleted
                    && x.RoleName.ToLower() == dto.RoleName.Trim().ToLower()
                )
            )
                return (2, "Role name already exists.", null);
            if (!string.IsNullOrWhiteSpace(dto.RoleName))
                r.RoleName = dto.RoleName.Trim();
            if (dto.Description != null)
                r.Description = dto.Description.Trim();
            r.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return (3, "Role updated successfully.", Map(r));
        }

        public async Task<(int, string, ResRoleDto?)> SoftDeleteRole(int id)
        {
            var r = await _context.Roles.FirstOrDefaultAsync(x => x.RoleID == id);
            if (r == null)
                return (0, "Role not found.", null);
            if (r.IsDeleted)
                return (1, "Role is already deleted.", null);
            if (await _context.UserRoles.AnyAsync(x => x.RoleID == id && !x.User.IsDeleted))
            {
                return (1, "Role is assigned to active users and cannot be deleted.", null);
            }
            r.IsDeleted = true;
            r.DeletedAt = DateTime.UtcNow;
            r.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return (2, "Role deleted successfully.", Map(r));
        }

        public async Task<(int, string, ResRoleDto?)> RestoreRole(int id)
        {
            var r = await _context.Roles.FirstOrDefaultAsync(x => x.RoleID == id);
            if (r == null)
                return (0, "Role not found.", null);
            if (!r.IsDeleted)
                return (1, "Role is already active.", null);
            r.IsDeleted = false;
            r.DeletedAt = null;
            r.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return (2, "Role restored successfully.", Map(r));
        }

        public async Task<(int, string, ResRoleDto?)> HardDeleteRole(int id)
        {
            var r = await _context.Roles.FirstOrDefaultAsync(x => x.RoleID == id);
            if (r == null)
                return (0, "Role not found.", null);
            if (await _context.UserRoles.AnyAsync(x => x.RoleID == id))
                return (
                    2,
                    "Role cannot be permanently deleted because it is assigned to users.",
                    null
                );
            _context.Roles.Remove(r);
            await _context.SaveChangesAsync();
            return (3, "Role permanently deleted.", Map(r));
        }
    }
}
