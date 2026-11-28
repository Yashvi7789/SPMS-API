using Microsoft.EntityFrameworkCore;
using SPMSAPI.Data;
using SPMSAPI.Dto.Priorities;
using SPMSAPI.GenericResponce;
using SPMSAPI.IServices;

namespace SPMSAPI.Services
{
    public class PriorityService : IPriorityService
    {
        private readonly AppDbContext _context;

        public PriorityService(AppDbContext context) => _context = context;

        private static ResPriorityDto Map(Models.Priority x) =>
            new()
            {
                PriorityId = x.PriorityID,
                PriorityName = x.PriorityName,
                PriorityCssClass = x.PriorityCssClass,
                IsDeleted = x.IsDeleted,
            };

        public async Task<(int, string, ResPriorityDto?)> Add(ReqPriorityDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.PriorityName))
                return (0, "Please fill priority details.", null);
            if (
                await _context.Priorities.AnyAsync(x =>
                    x.PriorityName.ToLower() == dto.PriorityName.Trim().ToLower() && !x.IsDeleted
                )
            )
                return (1, "Priority already exists.", null);
            var x = new Models.Priority
            {
                PriorityName = dto.PriorityName.Trim(),
                PriorityCssClass = dto.PriorityCssClass.Trim(),
            };
            _context.Priorities.Add(x);
            await _context.SaveChangesAsync();
            return (2, "Priority added successfully.", Map(x));
        }

        public async Task<(int, string, ResPriorityDto?)> Get(int id)
        {
            var x = await _context
                .Priorities.AsNoTracking()
                .FirstOrDefaultAsync(x => x.PriorityID == id && !x.IsDeleted);
            return x == null
                ? (1, "Priority not found.", null)
                : (2, "Priority fetched successfully.", Map(x));
        }

        public async Task<(int, string, PageResponce<ResPriorityDto>)> GetAll(
            ReqPriorityPaginationDto dto
        )
        {
            dto ??= new();
            dto.PageNumber = Math.Max(1, dto.PageNumber);
            dto.PageSize = Math.Clamp(dto.PageSize, 1, 100);
            var q = _context.Priorities.AsNoTracking().Where(x => !x.IsDeleted);
            if (!string.IsNullOrWhiteSpace(dto.Search))
                q = q.Where(x => x.PriorityName.Contains(dto.Search));
            var total = await q.CountAsync();
            var items = await q.OrderBy(x => x.PriorityID)
                .Skip((dto.PageNumber - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .Select(x => new ResPriorityDto
                {
                    PriorityId = x.PriorityID,
                    PriorityName = x.PriorityName,
                    PriorityCssClass = x.PriorityCssClass,
                    IsDeleted = x.IsDeleted,
                })
                .ToListAsync();
            return (
                2,
                "Priorities fetched successfully.",
                new PageResponce<ResPriorityDto>
                {
                    Items = items,
                    PageNumber = dto.PageNumber,
                    PageSize = dto.PageSize,
                    TotalRecords = total,
                    TotalPages = (int)Math.Ceiling(total / (double)dto.PageSize),
                }
            );
        }

        public async Task<(int, string, ResPriorityDto?)> Update(int id, ReqPriorityDto dto)
        {
            var x = await _context.Priorities.FirstOrDefaultAsync(x =>
                x.PriorityID == id && !x.IsDeleted
            );
            if (x == null)
                return (1, "Priority not found.", null);
            if (
                await _context.Priorities.AnyAsync(p =>
                    p.PriorityID != id
                    && !p.IsDeleted
                    && p.PriorityName.ToLower() == dto.PriorityName.Trim().ToLower()
                )
            )
                return (2, "Priority already exists.", null);
            x.PriorityName = dto.PriorityName.Trim();
            x.PriorityCssClass = dto.PriorityCssClass.Trim();
            x.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return (3, "Priority updated successfully.", Map(x));
        }

        public async Task<(int, string, ResPriorityDto?)> Delete(int id)
        {
            var x = await _context.Priorities.FirstOrDefaultAsync(x => x.PriorityID == id);
            if (x == null)
                return (0, "Priority not found.", null);
            if (x.IsDeleted)
                return (1, "Priority already deleted.", null);
            if (await _context.Tasks.AnyAsync(t => t.PriorityID == id && !t.IsDeleted))
                return (2, "Priority is in use and cannot be deleted.", null);
            x.IsDeleted = true;
            x.DeletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return (3, "Priority deleted successfully.", Map(x));
        }

        public async Task<(int, string, ResPriorityDto?)> Restore(int id)
        {
            var x = await _context.Priorities.FirstOrDefaultAsync(x => x.PriorityID == id);
            if (x == null)
                return (0, "Priority not found.", null);
            if (!x.IsDeleted)
                return (1, "Priority is already active.", null);
            x.IsDeleted = false;
            x.DeletedAt = null;
            await _context.SaveChangesAsync();
            return (2, "Priority restored successfully.", Map(x));
        }
    }
}
