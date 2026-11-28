using Microsoft.EntityFrameworkCore;
using SPMSAPI.Common;
using SPMSAPI.Data;
using SPMSAPI.Dto.Projects;
using SPMSAPI.GenericResponce;
using SPMSAPI.IServices;

namespace SPMSAPI.Services
{
    public class ProjectService : IProjectService
    {
        private readonly AppDbContext _context;
        private readonly CurrentUser _current;

        public ProjectService(AppDbContext context, CurrentUser current)
        {
            _context = context;
            _current = current;
        }

        private static ResProjectDto Map(Models.Project x) =>
            new()
            {
                ProjectId = x.ProjectID,
                ProjectTitle = x.ProjectTitle,
                Description = x.Description,
                StudentId = x.StudentID,
                StudentName = x.Student.FullName,
                FacultyId = x.FacultyID,
                FacultyName = x.Faculty.FullName,
                ProjectStatus = x.ProjectStatus,
                StatusName = x.Status.StatusName,
                AssignedDate = x.AssignedDate,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                TotalTasks = x.TotalTasks,
                CompletedTasks = x.CompletedTasks,
                ProgressPercentage = x.ProgressPercentage,
                IsDeleted = x.IsDeleted,
            };

        private IQueryable<Models.Project> Query() =>
            _context
                .Projects.Include(p => p.Student)
                .Include(p => p.Faculty)
                .Include(p => p.Status)
                .Where(p => !p.IsDeleted);

        private IQueryable<Models.Project> Visible(IQueryable<Models.Project> q) =>
            _current.IsAdmin ? q
            : _current.IsFaculty ? q.Where(p => p.FacultyID == _current.UserId)
            : q.Where(p => p.StudentID == _current.UserId);

        private async Task<bool> HasRole(int userId, string role) =>
            await _context.UserRoles.AnyAsync(x =>
                x.UserID == userId
                && !x.User.IsDeleted
                && !x.Role.IsDeleted
                && x.Role.RoleName == role
            );

        private async Task<bool> CanManage(Models.Project p) =>
            _current.IsAdmin || (_current.IsFaculty && p.FacultyID == _current.UserId);

        public async Task<(int, string, ResProjectDto?)> Add(ReqProjectDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.ProjectTitle))
                return (0, "Please fill project details.", null);
            if (dto.StartDate > dto.EndDate)
                return (0, "Start date cannot be after end date.", null);
            if (!await HasRole(dto.StudentId, "Student"))
                return (1, "Valid student not found.", null);
            if (!await HasRole(dto.FacultyId, "Faculty"))
                return (1, "Valid faculty not found.", null);
            if (_current.IsFaculty && dto.FacultyId != _current.UserId)
                return (4, "Faculty can only create projects assigned to themselves.", null);
            if (
                !await _context.Statuses.AnyAsync(s =>
                    s.StatusID == dto.ProjectStatus && !s.IsDeleted
                )
            )
                return (1, "Status not found.", null);
            var x = new Models.Project
            {
                ProjectTitle = dto.ProjectTitle.Trim(),
                Description = dto.Description?.Trim(),
                StudentID = dto.StudentId,
                FacultyID = dto.FacultyId,
                ProjectStatus = dto.ProjectStatus,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
            };
            _context.Projects.Add(x);
            await _context.SaveChangesAsync();
            x = await Query().FirstAsync(p => p.ProjectID == x.ProjectID);
            return (3, "Project added successfully.", Map(x));
        }

        public async Task<(int, string, ResProjectDto?)> Get(int id)
        {
            var x = await Visible(Query().AsNoTracking())
                .FirstOrDefaultAsync(p => p.ProjectID == id);
            return x == null
                ? (1, "Project not found.", null)
                : (3, "Project fetched successfully.", Map(x));
        }

        public async Task<(int, string, PageResponce<ResProjectDto>)> GetAll(
            ReqProjectPaginationDto dto
        )
        {
            dto ??= new();
            dto.PageNumber = Math.Max(1, dto.PageNumber);
            dto.PageSize = Math.Clamp(dto.PageSize, 1, 100);
            var q = Visible(Query().AsNoTracking());
            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                var s = dto.Search.Trim();
                q = q.Where(p =>
                    p.ProjectTitle.Contains(s)
                    || (p.Description != null && p.Description.Contains(s))
                );
            }
            if (dto.StudentId.HasValue)
                q = q.Where(p => p.StudentID == dto.StudentId.Value);
            if (dto.FacultyId.HasValue)
                q = q.Where(p => p.FacultyID == dto.FacultyId.Value);
            if (dto.StatusId.HasValue)
                q = q.Where(p => p.ProjectStatus == dto.StatusId.Value);
            q = (dto.SortBy?.Trim().ToLower(), dto.SortOrder.Trim().ToLower()) switch
            {
                ("projecttitle", "desc") => q.OrderByDescending(p => p.ProjectTitle),
                ("projecttitle", _) => q.OrderBy(p => p.ProjectTitle),
                ("startdate", "desc") => q.OrderByDescending(p => p.StartDate),
                ("startdate", _) => q.OrderBy(p => p.StartDate),
                ("enddate", "desc") => q.OrderByDescending(p => p.EndDate),
                ("enddate", _) => q.OrderBy(p => p.EndDate),
                ("progresspercentage", "desc") => q.OrderByDescending(p => p.ProgressPercentage),
                ("progresspercentage", _) => q.OrderBy(p => p.ProgressPercentage),
                ("createdat", "desc") => q.OrderByDescending(p => p.CreatedAt),
                ("createdat", _) => q.OrderBy(p => p.CreatedAt),
                _ => q.OrderBy(p => p.ProjectID),
            };
            var total = await q.CountAsync();
            var items = await q.Skip((dto.PageNumber - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToListAsync();
            var page = new PageResponce<ResProjectDto>
            {
                Items = items.Select(Map).ToList(),
                PageNumber = dto.PageNumber,
                PageSize = dto.PageSize,
                TotalRecords = total,
                TotalPages = (int)Math.Ceiling(total / (double)dto.PageSize),
            };
            return (3, "Projects fetched successfully.", page);
        }

        public async Task<(int, string, ResProjectDto?)> Update(int id, ReqProjectDto dto)
        {
            if (dto == null)
                return (0, "Please fill project details.", null);
            var x = await Query().FirstOrDefaultAsync(p => p.ProjectID == id);
            if (x == null)
                return (1, "Project not found.", null);
            if (!await CanManage(x))
                return (4, "You are not allowed to modify this project.", null);
            if (dto.StartDate > dto.EndDate)
                return (0, "Start date cannot be after end date.", null);
            if (
                !await HasRole(dto.StudentId, "Student") || !await HasRole(dto.FacultyId, "Faculty")
            )
                return (1, "Invalid student or faculty.", null);
            if (_current.IsFaculty && dto.FacultyId != _current.UserId)
                return (4, "Faculty cannot transfer project ownership.", null);
            if (
                !await _context.Statuses.AnyAsync(s =>
                    s.StatusID == dto.ProjectStatus && !s.IsDeleted
                )
            )
                return (1, "Status not found.", null);
            x.ProjectTitle = dto.ProjectTitle.Trim();
            x.Description = dto.Description?.Trim();
            x.StudentID = dto.StudentId;
            x.FacultyID = dto.FacultyId;
            x.ProjectStatus = dto.ProjectStatus;
            x.StartDate = dto.StartDate;
            x.EndDate = dto.EndDate;
            x.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return (3, "Project updated successfully.", Map(x));
        }

        public async Task<(int, string, ResProjectDto?)> Delete(int id)
        {
            var x = await Query().FirstOrDefaultAsync(p => p.ProjectID == id);
            if (x == null)
                return (1, "Project not found.", null);
            if (!await CanManage(x))
                return (4, "You are not allowed to delete this project.", null);
            x.IsDeleted = true;
            x.DeletedAt = DateTime.UtcNow;
            x.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return (3, "Project deleted successfully.", Map(x));
        }

        public async Task<(int, string, ResProjectDto?)> Restore(int id)
        {
            var x = await _context
                .Projects.Include(p => p.Student)
                .Include(p => p.Faculty)
                .Include(p => p.Status)
                .FirstOrDefaultAsync(p => p.ProjectID == id);
            if (x == null)
                return (1, "Project not found.", null);
            if (!(_current.IsAdmin || (_current.IsFaculty && x.FacultyID == _current.UserId)))
                return (4, "You are not allowed to restore this project.", null);
            if (!x.IsDeleted)
                return (0, "Project is already active.", null);
            x.IsDeleted = false;
            x.DeletedAt = null;
            x.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return (3, "Project restored successfully.", Map(x));
        }
    }
}
