using Microsoft.EntityFrameworkCore;
using SPMSAPI.Data;
using SPMSAPI.Dto.Statuses;
using SPMSAPI.GenericResponce;
using SPMSAPI.IServices;

namespace SPMSAPI.Services
{
    public class StatusService : IStatusService
    {
        private readonly AppDbContext _context;

        public StatusService(AppDbContext context) => _context = context;

        private static ResStatusDto Map(Models.Status x) =>
            new()
            {
                StatusId = x.StatusID,
                StatusName = x.StatusName,
                StatusCssClass = x.StatusCssClass,
                IsDeleted = x.IsDeleted,
            };

        public async Task<(int, string, ResStatusDto?)> Add(ReqStatusDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.StatusName))
                return (0, "Please fill status details.", null);
            if (
                await _context.Statuses.AnyAsync(x =>
                    x.StatusName.ToLower() == dto.StatusName.Trim().ToLower() && !x.IsDeleted
                )
            )
                return (1, "Status already exists.", null);
            var x = new Models.Status
            {
                StatusName = dto.StatusName.Trim(),
                StatusCssClass = dto.StatusCssClass.Trim(),
            };
            _context.Statuses.Add(x);
            await _context.SaveChangesAsync();
            return (2, "Status added successfully.", Map(x));
        }

        public async Task<(int, string, ResStatusDto?)> Get(int id)
        {
            var x = await _context
                .Statuses.AsNoTracking()
                .FirstOrDefaultAsync(x => x.StatusID == id && !x.IsDeleted);
            return x == null
                ? (1, "Status not found.", null)
                : (2, "Status fetched successfully.", Map(x));
        }

        public async Task<(int, string, PageResponce<ResStatusDto>)> GetAll(
            ReqStatusPaginationDto dto
        )
        {
            dto ??= new();
            dto.PageNumber = Math.Max(1, dto.PageNumber);
            dto.PageSize = Math.Clamp(dto.PageSize, 1, 100);
            var q = _context.Statuses.AsNoTracking().Where(x => !x.IsDeleted);
            if (!string.IsNullOrWhiteSpace(dto.Search))
                q = q.Where(x => x.StatusName.Contains(dto.Search));
            var total = await q.CountAsync();
            var items = await q.OrderBy(x => x.StatusID)
                .Skip((dto.PageNumber - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .Select(x => new ResStatusDto
                {
                    StatusId = x.StatusID,
                    StatusName = x.StatusName,
                    StatusCssClass = x.StatusCssClass,
                    IsDeleted = x.IsDeleted,
                })
                .ToListAsync();
            return (
                2,
                "Statuses fetched successfully.",
                new PageResponce<ResStatusDto>
                {
                    Items = items,
                    PageNumber = dto.PageNumber,
                    PageSize = dto.PageSize,
                    TotalRecords = total,
                    TotalPages = (int)Math.Ceiling(total / (double)dto.PageSize),
                }
            );
        }

        public async Task<(int, string, ResStatusDto?)> Update(int id, ReqStatusDto dto)
        {
            var x = await _context.Statuses.FirstOrDefaultAsync(x =>
                x.StatusID == id && !x.IsDeleted
            );
            if (x == null)
                return (1, "Status not found.", null);
            if (
                await _context.Statuses.AnyAsync(s =>
                    s.StatusID != id
                    && !s.IsDeleted
                    && s.StatusName.ToLower() == dto.StatusName.Trim().ToLower()
                )
            )
                return (2, "Status already exists.", null);
            x.StatusName = dto.StatusName.Trim();
            x.StatusCssClass = dto.StatusCssClass.Trim();
            x.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return (3, "Status updated successfully.", Map(x));
        }

        public async Task<(int, string, ResStatusDto?)> Delete(int id)
        {
            var x = await _context.Statuses.FirstOrDefaultAsync(x => x.StatusID == id);
            if (x == null)
                return (0, "Status not found.", null);
            if (x.IsDeleted)
                return (1, "Status already deleted.", null);
            if (
                await _context.Projects.AnyAsync(p => p.ProjectStatus == id && !p.IsDeleted)
                || await _context.Tasks.AnyAsync(t => t.TaskStatus == id && !t.IsDeleted)
            )
                return (2, "Status is in use and cannot be deleted.", null);
            x.IsDeleted = true;
            x.DeletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return (3, "Status deleted successfully.", Map(x));
        }

        public async Task<(int, string, ResStatusDto?)> Restore(int id)
        {
            var x = await _context.Statuses.FirstOrDefaultAsync(x => x.StatusID == id);
            if (x == null)
                return (0, "Status not found.", null);
            if (!x.IsDeleted)
                return (1, "Status is already active.", null);
            x.IsDeleted = false;
            x.DeletedAt = null;
            await _context.SaveChangesAsync();
            return (2, "Status restored successfully.", Map(x));
        }
    }
}
