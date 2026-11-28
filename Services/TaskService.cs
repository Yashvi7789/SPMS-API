using Microsoft.EntityFrameworkCore;
using SPMSAPI.Common;
using SPMSAPI.Data;
using SPMSAPI.Dto.Tasks;
using SPMSAPI.GenericResponce;
using SPMSAPI.IServices;

namespace SPMSAPI.Services
{
    public class TaskService : ITaskService
    {
        private readonly AppDbContext _context;
        private readonly CurrentUser _current;

        public TaskService(AppDbContext context, CurrentUser current)
        {
            _context = context;
            _current = current;
        }

        private static ResTaskDto Map(Models.Task x) =>
            new()
            {
                TaskId = x.TaskID,
                AllocationId = x.AllocationID,
                ProjectId = x.Allocation.ProjectID,
                ProjectTitle = x.Allocation.Project.ProjectTitle,
                TaskTitle = x.TaskTitle,
                TaskDescription = x.TaskDescription,
                TaskStatus = x.TaskStatus,
                StatusName = x.Status.StatusName,
                PriorityId = x.PriorityID,
                PriorityName = x.Priority.PriorityName,
                AssignedScore = x.AssignedScore,
                EarnedScore = x.EarnedScore,
                ProgressPercentage = x.ProgressPercentage,
                StartDate = x.StartDate,
                DueDate = x.DueDate,
                CompletedDate = x.CompletedDate,
                FollowUpDate = x.FollowUpDate,
                FacultyRemarks = x.FacultyRemarks,
                StudentRemarks = x.StudentRemarks,
                IsDeleted = x.IsDeleted,
            };

        private IQueryable<Models.Task> Query() =>
            _context
                .Tasks.Include(t => t.Allocation)
                    .ThenInclude(a => a.Project)
                .Include(t => t.Allocation)
                    .ThenInclude(a => a.Student)
                .Include(t => t.Allocation)
                    .ThenInclude(a => a.Faculty)
                .Include(t => t.Status)
                .Include(t => t.Priority)
                .Where(t =>
                    !t.IsDeleted
                    && t.Allocation.IsActive
                    && !t.Allocation.IsDeleted
                    && !t.Allocation.Project.IsDeleted
                );

        private IQueryable<Models.Task> Visible(IQueryable<Models.Task> q) =>
            _current.IsAdmin ? q
            : _current.IsFaculty ? q.Where(t => t.Allocation.FacultyID == _current.UserId)
            : q.Where(t => t.Allocation.StudentID == _current.UserId);

        private async Task<bool> CanManage(Models.Task t) =>
            _current.IsAdmin || (_current.IsFaculty && t.Allocation.FacultyID == _current.UserId);

        private async Task<bool> ValidateRefs(ReqTaskDto dto) =>
            await _context.ProjectAllocations.AnyAsync(a =>
                a.AllocationID == dto.AllocationId
                && !a.IsDeleted
                && a.IsActive
                && !a.Project.IsDeleted
            )
            && await _context.Statuses.AnyAsync(s => s.StatusID == dto.TaskStatus && !s.IsDeleted)
            && await _context.Priorities.AnyAsync(p =>
                p.PriorityID == dto.PriorityId && !p.IsDeleted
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

        private void ApplyCompletionRule(Models.Task x)
        {
            if (x.Status.StatusName == "Completed")
            {
                x.ProgressPercentage = 100;
                if (!x.CompletedDate.HasValue)
                    x.CompletedDate = DateTime.UtcNow;
            }
            else if (x.CompletedDate.HasValue && x.ProgressPercentage < 100)
                x.CompletedDate = null;
        }

        public async Task<(int, string, ResTaskDto?)> Add(ReqTaskDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.TaskTitle))
                return (0, "Please fill task details.", null);
            if (dto.AssignedScore < 0 || dto.AssignedScore > 100)
                return (0, "Assigned score must be between 0 and 100.", null);
            if (
                dto.EarnedScore.HasValue
                && (dto.EarnedScore < 0 || dto.EarnedScore > dto.AssignedScore)
            )
                return (0, "Earned score cannot exceed assigned score.", null);
            if (dto.ProgressPercentage < 0 || dto.ProgressPercentage > 100)
                return (0, "Progress must be between 0 and 100.", null);
            if (dto.StartDate.HasValue && dto.DueDate.HasValue && dto.StartDate > dto.DueDate)
                return (0, "Due date cannot be before start date.", null);
            if (!await ValidateRefs(dto))
                return (1, "Invalid allocation, status or priority.", null);
            var allocation = await _context
                .ProjectAllocations.Include(a => a.Project)
                .Include(a => a.Faculty)
                .FirstOrDefaultAsync(a =>
                    a.AllocationID == dto.AllocationId
                    && !a.IsDeleted
                    && a.IsActive
                    && !a.Project.IsDeleted
                );
            if (allocation == null)
                return (1, "Allocation not found.", null);
            if (
                !_current.IsAdmin
                && (!_current.IsFaculty || allocation.FacultyID != _current.UserId)
            )
                return (4, "You are not allowed to add a task to this allocation.", null);
            if (
                await _context.Tasks.AnyAsync(t =>
                    t.AllocationID == dto.AllocationId
                    && !t.IsDeleted
                    && t.TaskTitle == dto.TaskTitle.Trim()
                )
            )
                return (2, "Task with same title already exists in this allocation.", null);
            var x = new Models.Task
            {
                AllocationID = dto.AllocationId,
                TaskTitle = dto.TaskTitle.Trim(),
                TaskDescription = dto.TaskDescription?.Trim(),
                TaskStatus = dto.TaskStatus,
                PriorityID = dto.PriorityId,
                AssignedScore = dto.AssignedScore,
                EarnedScore = dto.EarnedScore,
                ProgressPercentage = dto.ProgressPercentage,
                StartDate = dto.StartDate,
                DueDate = dto.DueDate,
                CompletedDate = dto.CompletedDate,
                FollowUpDate = dto.FollowUpDate,
                FacultyRemarks = dto.FacultyRemarks?.Trim(),
                StudentRemarks = dto.StudentRemarks?.Trim(),
            };
            _context.Tasks.Add(x);
            await _context.SaveChangesAsync();
            await _context.Entry(x).Reference(t => t.Status).LoadAsync();
            ApplyCompletionRule(x);
            await _context.SaveChangesAsync();
            await RecalculateProject(allocation.ProjectID);
            await _context.SaveChangesAsync();
            x = await Query().FirstAsync(t => t.TaskID == x.TaskID);
            return (3, "Task added successfully.", Map(x));
        }

        public async Task<(int, string, ResTaskDto?)> Get(int id)
        {
            var x = await Visible(Query().AsNoTracking()).FirstOrDefaultAsync(t => t.TaskID == id);
            return x == null
                ? (1, "Task not found.", null)
                : (3, "Task fetched successfully.", Map(x));
        }

        public async Task<(int, string, PageResponce<ResTaskDto>)> GetAll(ReqTaskPaginationDto dto)
        {
            dto ??= new();
            dto.PageNumber = Math.Max(1, dto.PageNumber);
            dto.PageSize = Math.Clamp(dto.PageSize, 1, 100);
            var q = Visible(Query().AsNoTracking());
            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                var s = dto.Search.Trim();
                q = q.Where(t =>
                    t.TaskTitle.Contains(s)
                    || (t.TaskDescription != null && t.TaskDescription.Contains(s))
                );
            }
            if (dto.AllocationId.HasValue)
                q = q.Where(t => t.AllocationID == dto.AllocationId.Value);
            if (dto.StatusId.HasValue)
                q = q.Where(t => t.TaskStatus == dto.StatusId.Value);
            if (dto.PriorityId.HasValue)
                q = q.Where(t => t.PriorityID == dto.PriorityId.Value);
            q = (dto.SortBy?.Trim().ToLower(), dto.SortOrder.Trim().ToLower()) switch
            {
                ("tasktitle", "desc") => q.OrderByDescending(t => t.TaskTitle),
                ("tasktitle", _) => q.OrderBy(t => t.TaskTitle),
                ("duedate", "desc") => q.OrderByDescending(t => t.DueDate),
                ("duedate", _) => q.OrderBy(t => t.DueDate),
                ("progresspercentage", "desc") => q.OrderByDescending(t => t.ProgressPercentage),
                ("progresspercentage", _) => q.OrderBy(t => t.ProgressPercentage),
                _ => q.OrderBy(t => t.TaskID),
            };
            var total = await q.CountAsync();
            var items = await q.Skip((dto.PageNumber - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToListAsync();
            return (
                3,
                "Tasks fetched successfully.",
                new PageResponce<ResTaskDto>
                {
                    Items = items.Select(Map).ToList(),
                    PageNumber = dto.PageNumber,
                    PageSize = dto.PageSize,
                    TotalRecords = total,
                    TotalPages = (int)Math.Ceiling(total / (double)dto.PageSize),
                }
            );
        }

        public async Task<(int, string, ResTaskDto?)> Update(int id, ReqTaskDto dto)
        {
            if (dto == null)
                return (0, "Please fill task details.", null);
            var x = await Query().FirstOrDefaultAsync(t => t.TaskID == id);
            if (x == null)
                return (1, "Task not found.", null);
            if (!await CanManage(x))
                return (4, "You are not allowed to modify this task.", null);
            if (
                dto.AssignedScore < 0
                || dto.AssignedScore > 100
                || dto.EarnedScore < 0
                || dto.EarnedScore > dto.AssignedScore
            )
                return (0, "Invalid score values.", null);
            if (dto.ProgressPercentage < 0 || dto.ProgressPercentage > 100)
                return (0, "Progress must be between 0 and 100.", null);
            if (dto.StartDate.HasValue && dto.DueDate.HasValue && dto.StartDate > dto.DueDate)
                return (0, "Due date cannot be before start date.", null);
            if (!await ValidateRefs(dto))
                return (1, "Invalid allocation, status or priority.", null);
            var allocation = await _context
                .ProjectAllocations.Include(a => a.Project)
                .FirstOrDefaultAsync(a =>
                    a.AllocationID == dto.AllocationId
                    && !a.IsDeleted
                    && a.IsActive
                    && !a.Project.IsDeleted
                );
            if (allocation == null)
                return (1, "Allocation not found.", null);
            if (!_current.IsAdmin && allocation.FacultyID != _current.UserId)
                return (4, "Faculty cannot move a task to another faculty allocation.", null);
            if (
                await _context.Tasks.AnyAsync(t =>
                    t.TaskID != id
                    && t.AllocationID == dto.AllocationId
                    && !t.IsDeleted
                    && t.TaskTitle == dto.TaskTitle.Trim()
                )
            )
                return (2, "Task with same title already exists in this allocation.", null);
            var oldProject = x.Allocation.ProjectID;
            x.AllocationID = dto.AllocationId;
            x.TaskTitle = dto.TaskTitle.Trim();
            x.TaskDescription = dto.TaskDescription?.Trim();
            x.TaskStatus = dto.TaskStatus;
            x.PriorityID = dto.PriorityId;
            x.AssignedScore = dto.AssignedScore;
            x.EarnedScore = dto.EarnedScore;
            x.ProgressPercentage = dto.ProgressPercentage;
            x.StartDate = dto.StartDate;
            x.DueDate = dto.DueDate;
            x.CompletedDate = dto.CompletedDate;
            x.FollowUpDate = dto.FollowUpDate;
            x.FacultyRemarks = dto.FacultyRemarks?.Trim();
            x.StudentRemarks = dto.StudentRemarks?.Trim();
            x.UpdatedAt = DateTime.UtcNow;
            await _context.Entry(x).Reference(t => t.Status).LoadAsync();
            ApplyCompletionRule(x);
            await _context.SaveChangesAsync();
            await RecalculateProject(oldProject);
            if (allocation.ProjectID != oldProject)
                await RecalculateProject(allocation.ProjectID);
            await _context.SaveChangesAsync();
            x = await Query().FirstAsync(t => t.TaskID == id);
            return (3, "Task updated successfully.", Map(x));
        }

        public async Task<(int, string, ResTaskDto?)> Delete(int id)
        {
            var x = await Query().FirstOrDefaultAsync(t => t.TaskID == id);
            if (x == null)
                return (1, "Task not found.", null);
            if (!await CanManage(x))
                return (4, "You are not allowed to delete this task.", null);
            var project = x.Allocation.ProjectID;
            x.IsDeleted = true;
            x.DeletedAt = DateTime.UtcNow;
            x.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            await RecalculateProject(project);
            await _context.SaveChangesAsync();
            return (3, "Task deleted successfully.", Map(x));
        }

        public async Task<(int, string, ResTaskDto?)> Restore(int id)
        {
            var x = await _context
                .Tasks.Include(t => t.Allocation)
                    .ThenInclude(a => a.Project)
                .Include(t => t.Status)
                .Include(t => t.Priority)
                .FirstOrDefaultAsync(t => t.TaskID == id);
            if (x == null)
                return (1, "Task not found.", null);
            if (
                !_current.IsAdmin
                && (!_current.IsFaculty || x.Allocation.FacultyID != _current.UserId)
            )
                return (4, "You are not allowed to restore this task.", null);
            if (!x.IsDeleted)
                return (0, "Task is already active.", null);
            if (x.Allocation.IsDeleted || !x.Allocation.IsActive || x.Allocation.Project.IsDeleted)
                return (0, "The parent allocation/project is not active.", null);
            x.IsDeleted = false;
            x.DeletedAt = null;
            x.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            await RecalculateProject(x.Allocation.ProjectID);
            await _context.SaveChangesAsync();
            x = await Query().FirstAsync(t => t.TaskID == id);
            return (3, "Task restored successfully.", Map(x));
        }
    }
}
