using Microsoft.EntityFrameworkCore;
using SPMSAPI.Common;
using SPMSAPI.Data;
using SPMSAPI.Dto.ProjectAllocations;
using SPMSAPI.GenericResponce;
using SPMSAPI.IServices;

namespace SPMSAPI.Services
{
    public class ProjectAllocationService : IProjectAllocationService
    {
        private readonly AppDbContext _context;
        private readonly CurrentUser _current;

        public ProjectAllocationService(AppDbContext context, CurrentUser current)
        {
            _context = context;
            _current = current;
        }

        private static ResProjectAllocationDto Map(Models.ProjectAllocation x) =>
            new()
            {
                AllocationId = x.AllocationID,
                ProjectId = x.ProjectID,
                ProjectTitle = x.Project.ProjectTitle,
                StudentId = x.StudentID,
                StudentName = x.Student.FullName,
                FacultyId = x.FacultyID,
                FacultyName = x.Faculty.FullName,
                AllocatedDate = x.AllocatedDate,
                IsActive = x.IsActive,
                IsDeleted = x.IsDeleted,
            };

        private IQueryable<Models.ProjectAllocation> Query() =>
            _context
                .ProjectAllocations.Include(a => a.Project)
                .Include(a => a.Student)
                .Include(a => a.Faculty)
                .Where(a => !a.IsDeleted);

        private IQueryable<Models.ProjectAllocation> Visible(
            IQueryable<Models.ProjectAllocation> q
        ) =>
            _current.IsAdmin ? q
            : _current.IsFaculty ? q.Where(a => a.FacultyID == _current.UserId)
            : q.Where(a => a.StudentID == _current.UserId);

        private async Task<bool> HasRole(int userId, string role) =>
            await _context.UserRoles.AnyAsync(x =>
                x.UserID == userId
                && !x.User.IsDeleted
                && !x.Role.IsDeleted
                && x.Role.RoleName == role
            );

        private async Task RecalculateProject(int projectId)
        {
            var p = await _context.Projects.FirstOrDefaultAsync(x =>
                x.ProjectID == projectId && !x.IsDeleted
            );
            if (p == null)
                return;
            var q = _context.Tasks.Where(t =>
                t.Allocation.ProjectID == projectId
                && !t.IsDeleted
                && !t.Allocation.IsDeleted
                && t.Allocation.IsActive
            );
            p.TotalTasks = await q.CountAsync();
            p.CompletedTasks = await q.CountAsync(t => t.Status.StatusName == "Completed");
            p.ProgressPercentage =
                p.TotalTasks == 0 ? 0 : Math.Round(p.CompletedTasks * 100m / p.TotalTasks, 2);
            p.UpdatedAt = DateTime.UtcNow;
        }

        public async Task<(int, string, ResProjectAllocationDto?)> Add(ReqProjectAllocationDto dto)
        {
            if (dto == null)
                return (0, "Please fill allocation details.", null);
            var p = await _context.Projects.FirstOrDefaultAsync(x =>
                x.ProjectID == dto.ProjectId && !x.IsDeleted
            );
            if (p == null)
                return (1, "Project not found.", null);
            if (_current.IsFaculty && p.FacultyID != _current.UserId)
                return (4, "You are not allowed to allocate this project.", null);
            if (
                !await HasRole(dto.StudentId, "Student") || !await HasRole(dto.FacultyId, "Faculty")
            )
                return (1, "Invalid student or faculty.", null);
            if (p.StudentID != dto.StudentId || p.FacultyID != dto.FacultyId)
                return (0, "Allocation student/faculty must match the project.", null);
            if (
                await _context.ProjectAllocations.AnyAsync(a =>
                    a.ProjectID == dto.ProjectId && !a.IsDeleted && a.IsActive
                )
            )
                return (2, "An active allocation already exists for this project.", null);
            var x = new Models.ProjectAllocation
            {
                ProjectID = dto.ProjectId,
                StudentID = dto.StudentId,
                FacultyID = dto.FacultyId,
                IsActive = dto.IsActive,
            };
            _context.ProjectAllocations.Add(x);
            await _context.SaveChangesAsync();
            x = await Query().FirstAsync(a => a.AllocationID == x.AllocationID);
            return (3, "Project allocated successfully.", Map(x));
        }

        public async Task<(int, string, ResProjectAllocationDto?)> Get(int id)
        {
            var x = await Visible(Query().AsNoTracking())
                .FirstOrDefaultAsync(a => a.AllocationID == id);
            return x == null
                ? (1, "Allocation not found.", null)
                : (3, "Allocation fetched successfully.", Map(x));
        }

        public async Task<(int, string, PageResponce<ResProjectAllocationDto>)> GetAll(
            ReqProjectAllocationPaginationDto dto
        )
        {
            dto ??= new();
            dto.PageNumber = Math.Max(1, dto.PageNumber);
            dto.PageSize = Math.Clamp(dto.PageSize, 1, 100);
            var q = Visible(Query().AsNoTracking());
            if (dto.ProjectId.HasValue)
                q = q.Where(a => a.ProjectID == dto.ProjectId.Value);
            if (dto.StudentId.HasValue)
                q = q.Where(a => a.StudentID == dto.StudentId.Value);
            if (dto.FacultyId.HasValue)
                q = q.Where(a => a.FacultyID == dto.FacultyId.Value);
            var total = await q.CountAsync();
            var items = await q.OrderBy(a => a.AllocationID)
                .Skip((dto.PageNumber - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToListAsync();
            return (
                3,
                "Allocations fetched successfully.",
                new PageResponce<ResProjectAllocationDto>
                {
                    Items = items.Select(Map).ToList(),
                    PageNumber = dto.PageNumber,
                    PageSize = dto.PageSize,
                    TotalRecords = total,
                    TotalPages = (int)Math.Ceiling(total / (double)dto.PageSize),
                }
            );
        }

        public async Task<(int, string, ResProjectAllocationDto?)> Update(
            int id,
            ReqProjectAllocationDto dto
        )
        {
            if (dto == null)
                return (0, "Please fill allocation details.", null);
            var x = await Query().FirstOrDefaultAsync(a => a.AllocationID == id);
            if (x == null)
                return (1, "Allocation not found.", null);
            if (!_current.IsAdmin && x.FacultyID != _current.UserId)
                return (4, "You are not allowed to modify this allocation.", null);
            var p = await _context.Projects.FirstOrDefaultAsync(p =>
                p.ProjectID == dto.ProjectId && !p.IsDeleted
            );
            if (p == null)
                return (1, "Project not found.", null);
            if (p.StudentID != dto.StudentId || p.FacultyID != dto.FacultyId)
                return (0, "Allocation student/faculty must match the project.", null);
            if (
                !await HasRole(dto.StudentId, "Student") || !await HasRole(dto.FacultyId, "Faculty")
            )
                return (1, "Invalid student or faculty.", null);
            if (!_current.IsAdmin && dto.FacultyId != _current.UserId)
                return (4, "Faculty cannot transfer allocation ownership.", null);
            if (
                await _context.ProjectAllocations.AnyAsync(a =>
                    a.AllocationID != id
                    && a.ProjectID == dto.ProjectId
                    && !a.IsDeleted
                    && a.IsActive
                )
            )
                return (2, "An active allocation already exists for this project.", null);
            var oldProjectId = x.ProjectID;
            x.ProjectID = dto.ProjectId;
            x.StudentID = dto.StudentId;
            x.FacultyID = dto.FacultyId;
            x.IsActive = dto.IsActive;
            x.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            await RecalculateProject(oldProjectId);
            if (dto.ProjectId != oldProjectId)
                await RecalculateProject(dto.ProjectId);
            await _context.SaveChangesAsync();
            x = await Query().FirstAsync(a => a.AllocationID == id);
            return (3, "Allocation updated successfully.", Map(x));
        }

        public async Task<(int, string, ResProjectAllocationDto?)> Delete(int id)
        {
            var x = await Query().FirstOrDefaultAsync(a => a.AllocationID == id);
            if (x == null)
                return (1, "Allocation not found.", null);
            if (!_current.IsAdmin && x.FacultyID != _current.UserId)
                return (4, "You are not allowed to delete this allocation.", null);
            var projectId = x.ProjectID;
            x.IsDeleted = true;
            x.IsActive = false;
            x.DeletedAt = DateTime.UtcNow;
            x.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            await RecalculateProject(projectId);
            await _context.SaveChangesAsync();
            return (3, "Allocation deleted successfully.", Map(x));
        }

        public async Task<(int, string, ResProjectAllocationDto?)> Restore(int id)
        {
            var x = await _context
                .ProjectAllocations.Include(a => a.Project)
                .Include(a => a.Student)
                .Include(a => a.Faculty)
                .FirstOrDefaultAsync(a => a.AllocationID == id);
            if (x == null)
                return (1, "Allocation not found.", null);
            if (!_current.IsAdmin && x.FacultyID != _current.UserId)
                return (4, "You are not allowed to restore this allocation.", null);
            if (!x.IsDeleted)
                return (0, "Allocation is already active.", null);
            if (
                await _context.ProjectAllocations.AnyAsync(a =>
                    a.AllocationID != id && a.ProjectID == x.ProjectID && !a.IsDeleted && a.IsActive
                )
            )
                return (2, "Another active allocation already exists for this project.", null);
            x.IsDeleted = false;
            x.IsActive = true;
            x.DeletedAt = null;
            x.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            await RecalculateProject(x.ProjectID);
            await _context.SaveChangesAsync();
            return (3, "Allocation restored successfully.", Map(x));
        }
    }
}
