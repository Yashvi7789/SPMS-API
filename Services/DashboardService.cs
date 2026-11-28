using Microsoft.EntityFrameworkCore;
using SPMSAPI.Data;
using SPMSAPI.Dto.Dashboard;
using SPMSAPI.IServices;

namespace SPMSAPI.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly AppDbContext _context;

        public DashboardService(AppDbContext context) => _context = context;

        public async Task<AdminDashboardDto> Admin()
        {
            var today = DateTime.UtcNow.Date;
            var next7Days = today.AddDays(7);
            var monthNames = new[]
            {
                "",
                "January",
                "February",
                "March",
                "April",
                "May",
                "June",
                "July",
                "August",
                "September",
                "October",
                "November",
                "December",
            };

            var activeUsers = _context.Users.Where(u => !u.IsDeleted);
            var activeProjects = _context
                .Projects.Include(p => p.Student)
                .Include(p => p.Faculty)
                .Include(p => p.Status)
                .Where(p => !p.IsDeleted);
            var activeTasks = _context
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
                    && !t.Allocation.IsDeleted
                    && t.Allocation.IsActive
                    && !t.Allocation.Project.IsDeleted
                );

            var totalTasks = await activeTasks.CountAsync();
            var completedTasks = await activeTasks.CountAsync(t =>
                t.Status.StatusName == "Completed"
            );

            var result = new AdminDashboardDto
            {
                TotalUsers = await activeUsers.CountAsync(),
                TotalStudents = await activeUsers.CountAsync(u =>
                    u.UserRoles.Any(ur => !ur.Role.IsDeleted && ur.Role.RoleName == "Student")
                ),
                TotalFaculty = await activeUsers.CountAsync(u =>
                    u.UserRoles.Any(ur => !ur.Role.IsDeleted && ur.Role.RoleName == "Faculty")
                ),
                TotalProjects = await activeProjects.CountAsync(),
                ActiveProjects = await activeProjects.CountAsync(p =>
                    p.Status.StatusName != "Completed"
                ),
                CompletedProjects = await activeProjects.CountAsync(p =>
                    p.Status.StatusName == "Completed"
                ),
                TotalTasks = totalTasks,
                CompletedTasks = completedTasks,
                PendingTasks = totalTasks - completedTasks,
                OverallProgress =
                    totalTasks == 0 ? 0 : Math.Round(completedTasks * 100m / totalTasks, 2),
                TotalStudentsRegistered = await activeUsers.CountAsync(u =>
                    u.UserRoles.Any(ur => !ur.Role.IsDeleted && ur.Role.RoleName == "Student")
                ),
                TotalProjectsAvailable = await activeProjects.CountAsync(),
            };

            // 1. Total students registered.
            // 2. Total faculty members guiding projects.
            // 3. Total projects available.
            result.TotalFacultyGuidingProjects = await activeProjects
                .Select(p => p.FacultyID)
                .Distinct()
                .CountAsync();

            // 4. Task count by status.
            result.TasksByStatus = await activeTasks
                .GroupBy(t => t.Status.StatusName)
                .Select(g => new TaskStatusCountDto { Status = g.Key, Tasks = g.Count() })
                .OrderByDescending(x => x.Tasks)
                .ThenBy(x => x.Status)
                .ToListAsync();

            // 5. Task count by priority.
            result.TasksByPriority = await activeTasks
                .GroupBy(t => t.Priority.PriorityName)
                .Select(g => new TaskPriorityCountDto { Priority = g.Key, Tasks = g.Count() })
                .OrderByDescending(x => x.Tasks)
                .ThenBy(x => x.Priority)
                .ToListAsync();

            // 6. Projects assigned to each faculty.
            result.ProjectsByFaculty = await activeProjects
                .GroupBy(p => new { p.FacultyID, Faculty = p.Faculty.FullName })
                .Select(g => new FacultyProjectCountDto
                {
                    FacultyId = g.Key.FacultyID,
                    Faculty = g.Key.Faculty,
                    Projects = g.Count(),
                })
                .OrderByDescending(x => x.Projects)
                .ThenBy(x => x.Faculty)
                .ToListAsync();

            // 7. Tasks assigned to each student.
            result.TasksByStudent = await activeTasks
                .GroupBy(t => new
                {
                    StudentId = t.Allocation.StudentID,
                    Student = t.Allocation.Student.FullName,
                })
                .Select(g => new StudentTaskCountDto
                {
                    StudentId = g.Key.StudentId,
                    Student = g.Key.Student,
                    Tasks = g.Count(),
                })
                .OrderByDescending(x => x.Tasks)
                .ThenBy(x => x.Student)
                .ToListAsync();

            // 8. Top 10 students by average earned score.
            result.Top10StudentsByAverageEarnedScore = await activeTasks
                .Where(t => t.EarnedScore.HasValue)
                .GroupBy(t => new
                {
                    StudentId = t.Allocation.StudentID,
                    Student = t.Allocation.Student.FullName,
                })
                .Select(g => new StudentAverageScoreDto
                {
                    StudentId = g.Key.StudentId,
                    Student = g.Key.Student,
                    AvgScore = Math.Round(g.Average(t => t.EarnedScore!.Value), 2),
                })
                .OrderByDescending(x => x.AvgScore)
                .ThenBy(x => x.Student)
                .Take(10)
                .ToListAsync();

            // 9. Bottom 10 students by average earned score.
            var bottomStudents = await activeTasks
                .GroupBy(t => new
                {
                    StudentId = t.Allocation.StudentID,
                    Student = t.Allocation.Student.FullName,
                })
                .Select(g => new
                {
                    g.Key.StudentId,
                    g.Key.Student,
                    TotalTasks = g.Count(),
                    AverageScore = g.Where(t => t.EarnedScore.HasValue)
                        .Select(t => (decimal?)t.EarnedScore!.Value)
                        .Average()
                        ?? 0m,
                })
                .OrderBy(x => x.AverageScore)
                .ThenBy(x => x.Student)
                .Take(10)
                .ToListAsync();

            result.Bottom10StudentsByAverageEarnedScore = bottomStudents
                .Select(
                    (x, index) =>
                        new StudentPerformanceDto
                        {
                            Rank = index + 1,
                            StudentId = x.StudentId,
                            Student = x.Student,
                            TotalTasks = x.TotalTasks,
                            AverageScore = Math.Round(x.AverageScore, 2),
                        }
                )
                .ToList();

            // 10. Overdue tasks that are not completed.
            result.OverdueTasks = await activeTasks
                .Where(t =>
                    t.DueDate.HasValue
                    && t.DueDate.Value.Date < today
                    && t.Status.StatusName != "Completed"
                )
                .OrderBy(t => t.DueDate)
                .Select(t => new OverdueTaskDto
                {
                    TaskId = t.TaskID,
                    TaskTitle = t.TaskTitle,
                    Student = t.Allocation.Student.FullName,
                    Faculty = t.Allocation.Faculty.FullName,
                    DueDate = t.DueDate!.Value,
                    DaysOverdue = EF.Functions.DateDiffDay(t.DueDate.Value, today),
                })
                .ToListAsync();

            // 11. Follow-up dates require the optional FollowUpDate field added to Task.
            result.FollowUpTasksNext7Days = await activeTasks
                .Where(t =>
                    t.FollowUpDate.HasValue
                    && t.FollowUpDate.Value.Date >= today
                    && t.FollowUpDate.Value.Date <= next7Days
                )
                .OrderBy(t => t.FollowUpDate)
                .Select(t => new FollowUpTaskDto
                {
                    TaskId = t.TaskID,
                    TaskTitle = t.TaskTitle,
                    Student = t.Allocation.Student.FullName,
                    Faculty = t.Allocation.Faculty.FullName,
                    FollowUpDate = t.FollowUpDate!.Value,
                })
                .ToListAsync();

            // 12. Student grade counts. Grade is based on average earned/assigned percentage:
            // A >= 90, B >= 80, C >= 70, D >= 60, F < 60.
            var studentPercentages = await activeTasks
                .Where(t => t.AssignedScore > 0)
                .GroupBy(t => new
                {
                    StudentId = t.Allocation.StudentID,
                    Student = t.Allocation.Student.FullName,
                })
                .Select(g => new
                {
                    g.Key.StudentId,
                    AveragePercentage = g.Average(t =>
                        t.EarnedScore.HasValue ? t.EarnedScore.Value * 100m / t.AssignedScore : 0m
                    ),
                })
                .ToListAsync();

            result.StudentsByGrade = studentPercentages
                .GroupBy(x => GetGrade(x.AveragePercentage))
                .Select(g => new GradeCountDto { Grade = g.Key, Students = g.Count() })
                .OrderBy(x => x.Grade)
                .ToList();

            // 13. Month-wise completed task count with month name.
            var completedByMonth = await activeTasks
                .Where(t => t.Status.StatusName == "Completed" && t.CompletedDate.HasValue)
                .GroupBy(t => new
                {
                    Year = t.CompletedDate!.Value.Year,
                    Month = t.CompletedDate.Value.Month,
                })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    CompletedTasks = g.Count(),
                })
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .ToListAsync();

            result.CompletedTasksByMonth = completedByMonth
                .Select(x => new MonthlyCompletedTaskDto
                {
                    Year = x.Year,
                    Month = x.Month,
                    MonthName = monthNames[x.Month],
                    CompletedTasks = x.CompletedTasks,
                })
                .ToList();

            // 14. Active user count by role.
            result.ActiveUsersByRole = await _context
                .UserRoles.Where(ur => !ur.User.IsDeleted && ur.User.IsActive && !ur.Role.IsDeleted)
                .GroupBy(ur => ur.Role.RoleName)
                .Select(g => new RoleActiveUserCountDto
                {
                    Role = g.Key,
                    ActiveUsers = g.Select(x => x.UserID).Distinct().Count(),
                })
                .OrderByDescending(x => x.ActiveUsers)
                .ThenBy(x => x.Role)
                .ToListAsync();

            // 15. Each role with users assigned to it.
            result.UsersByRole = await _context
                .UserRoles.Where(ur => !ur.User.IsDeleted && !ur.Role.IsDeleted)
                .Select(ur => new RoleUserDto
                {
                    Role = ur.Role.RoleName,
                    UserName = ur.User.FullName,
                })
                .OrderBy(x => x.Role)
                .ThenBy(x => x.UserName)
                .ToListAsync();

            // 16. Roles having more than 10 users.
            result.RolesWithMoreThan10Users = await _context
                .UserRoles.Where(ur => !ur.User.IsDeleted && !ur.Role.IsDeleted)
                .GroupBy(ur => ur.Role.RoleName)
                .Select(g => new RoleUserCountDto
                {
                    Role = g.Key,
                    TotalUsers = g.Select(x => x.UserID).Distinct().Count(),
                })
                .Where(x => x.TotalUsers > 10)
                .OrderByDescending(x => x.TotalUsers)
                .ToListAsync();

            // 17. Role statistics.
            result.RoleStatistics = await _context
                .UserRoles.Where(ur => !ur.User.IsDeleted && !ur.Role.IsDeleted)
                .GroupBy(ur => ur.Role.RoleName)
                .Select(g => new RoleStatisticsDto
                {
                    Role = g.Key,
                    TotalUsers = g.Select(x => x.UserID).Distinct().Count(),
                    ActiveUsers = g.Where(x => x.User.IsActive)
                        .Select(x => x.UserID)
                        .Distinct()
                        .Count(),
                    InactiveUsers = g.Where(x => !x.User.IsActive)
                        .Select(x => x.UserID)
                        .Distinct()
                        .Count(),
                })
                .OrderBy(x => x.Role)
                .ToListAsync();

            // 18. Tasks due within next 7 days.
            result.TasksDueNext7Days = await activeTasks
                .Where(t =>
                    t.DueDate.HasValue
                    && t.DueDate.Value.Date >= today
                    && t.DueDate.Value.Date <= next7Days
                    && t.Status.StatusName != "Completed"
                )
                .OrderBy(t => t.DueDate)
                .Select(t => new UpcomingTaskDetailDto
                {
                    TaskId = t.TaskID,
                    TaskTitle = t.TaskTitle,
                    Project = t.Allocation.Project.ProjectTitle,
                    Student = t.Allocation.Student.FullName,
                    DueDate = t.DueDate!.Value,
                    DaysRemaining = EF.Functions.DateDiffDay(today, t.DueDate.Value),
                })
                .ToListAsync();

            // 19. Project task summary.
            result.ProjectTaskSummaries = await activeProjects
                .Select(p => new ProjectTaskSummaryDto
                {
                    ProjectId = p.ProjectID,
                    Project = p.ProjectTitle,
                    Tasks = activeTasks.Count(t => t.Allocation.ProjectID == p.ProjectID),
                    Completed = activeTasks.Count(t =>
                        t.Allocation.ProjectID == p.ProjectID && t.Status.StatusName == "Completed"
                    ),
                    Pending = activeTasks.Count(t =>
                        t.Allocation.ProjectID == p.ProjectID && t.Status.StatusName != "Completed"
                    ),
                    AvgProgress =
                        activeTasks
                            .Where(t => t.Allocation.ProjectID == p.ProjectID)
                            .Select(t => (decimal?)t.ProgressPercentage)
                            .Average()
                        ?? 0,
                })
                .OrderBy(x => x.Project)
                .ToListAsync();

            // 20. Project-wise assigned score, earned score and score percentage.
            var projectScores = await activeProjects
                .Select(p => new
                {
                    p.ProjectID,
                    p.ProjectTitle,
                    TotalAssigned = activeTasks
                        .Where(t => t.Allocation.ProjectID == p.ProjectID)
                        .Sum(t => (decimal?)t.AssignedScore)
                        ?? 0,
                    TotalEarned = activeTasks
                        .Where(t => t.Allocation.ProjectID == p.ProjectID)
                        .Sum(t => t.EarnedScore)
                        ?? 0,
                })
                .ToListAsync();

            result.ProjectScoreSummaries = projectScores
                .Select(x => new ProjectScoreSummaryDto
                {
                    ProjectId = x.ProjectID,
                    Project = x.ProjectTitle,
                    TotalAssignedScore = x.TotalAssigned,
                    TotalEarnedScore = x.TotalEarned,
                    ScorePercentage =
                        x.TotalAssigned == 0
                            ? 0
                            : Math.Round(x.TotalEarned * 100m / x.TotalAssigned, 2),
                })
                .OrderBy(x => x.Project)
                .ToList();

            // 21. Top 10 projects by average earned score.
            result.Top10ProjectsByAverageEarnedScore = await activeTasks
                .Where(t => t.EarnedScore.HasValue)
                .GroupBy(t => new
                {
                    ProjectId = t.Allocation.ProjectID,
                    Project = t.Allocation.Project.ProjectTitle,
                })
                .Select(g => new ProjectAverageScoreDto
                {
                    ProjectId = g.Key.ProjectId,
                    Project = g.Key.Project,
                    AverageScore = Math.Round(g.Average(t => t.EarnedScore!.Value), 2),
                })
                .OrderByDescending(x => x.AverageScore)
                .ThenBy(x => x.Project)
                .Take(10)
                .ToListAsync();

            for (var i = 0; i < result.Top10ProjectsByAverageEarnedScore.Count; i++)
                result.Top10ProjectsByAverageEarnedScore[i].Rank = i + 1;

            // 22. Faculty project count, task count and average project progress.
            result.FacultyProjectTaskSummaries = await activeProjects
                .GroupBy(p => new { p.FacultyID, Faculty = p.Faculty.FullName })
                .Select(g => new FacultyProjectTaskSummaryDto
                {
                    FacultyId = g.Key.FacultyID,
                    Faculty = g.Key.Faculty,
                    TotalProjects = g.Count(),
                    TotalTasks = activeTasks.Count(t => t.Allocation.FacultyID == g.Key.FacultyID),
                    AvgProgress = g.Average(p => p.ProgressPercentage),
                })
                .OrderByDescending(x => x.AvgProgress)
                .ThenBy(x => x.Faculty)
                .ToListAsync();

            // 23. Student task completion statistics.
            result.StudentTaskStatistics = await activeTasks
                .GroupBy(t => new
                {
                    StudentId = t.Allocation.StudentID,
                    Student = t.Allocation.Student.FullName,
                })
                .Select(g => new StudentTaskStatisticsDto
                {
                    StudentId = g.Key.StudentId,
                    Student = g.Key.Student,
                    TotalTasks = g.Count(),
                    CompletedTasks = g.Count(t => t.Status.StatusName == "Completed"),
                    PendingTasks = g.Count(t => t.Status.StatusName != "Completed"),
                    AvgScore =
                        g.Where(t => t.EarnedScore.HasValue)
                            .Select(t => (decimal?)t.EarnedScore!.Value)
                            .Average()
                        ?? 0,
                })
                .OrderBy(x => x.Student)
                .ToListAsync();

            // 24. Projects whose end date has passed and are still incomplete.
            result.OverdueProjects = await activeProjects
                .Where(p =>
                    p.EndDate.Date < today
                    && p.Status.StatusName != "Completed"
                    && p.ProgressPercentage < 100
                )
                .OrderBy(p => p.EndDate)
                .Select(p => new OverdueProjectDto
                {
                    ProjectId = p.ProjectID,
                    Project = p.ProjectTitle,
                    Student = p.Student.FullName,
                    Faculty = p.Faculty.FullName,
                    EndDate = p.EndDate,
                    Progress = p.ProgressPercentage,
                })
                .ToListAsync();

            // 25. Same month-wise result as task 13, but month number is the primary field.
            result.CompletedTasksByMonthNumber = completedByMonth
                .Select(x => new MonthlyCompletedTaskDto
                {
                    Year = x.Year,
                    Month = x.Month,
                    MonthName = monthNames[x.Month],
                    CompletedTasks = x.CompletedTasks,
                })
                .ToList();

            // 26. Faculty ranking based on average project progress.
            var facultyProgress = await activeProjects
                .GroupBy(p => new { p.FacultyID, Faculty = p.Faculty.FullName })
                .Select(g => new
                {
                    g.Key.FacultyID,
                    g.Key.Faculty,
                    AvgProgress = g.Average(p => p.ProgressPercentage),
                })
                .OrderByDescending(x => x.AvgProgress)
                .ThenBy(x => x.Faculty)
                .ToListAsync();

            result.FacultyProgressRanking = facultyProgress
                .Select(
                    (x, index) =>
                        new FacultyProgressRankDto
                        {
                            Rank = index + 1,
                            FacultyId = x.FacultyID,
                            Faculty = x.Faculty,
                            AvgProgress = Math.Round(x.AvgProgress, 2),
                        }
                )
                .ToList();

            // 27. Task statistics for every project, including overdue tasks.
            result.ProjectTaskStatistics = await activeProjects
                .Select(p => new ProjectTaskStatisticsDto
                {
                    ProjectId = p.ProjectID,
                    Project = p.ProjectTitle,
                    TotalTasks = activeTasks.Count(t => t.Allocation.ProjectID == p.ProjectID),
                    Completed = activeTasks.Count(t =>
                        t.Allocation.ProjectID == p.ProjectID && t.Status.StatusName == "Completed"
                    ),
                    Pending = activeTasks.Count(t =>
                        t.Allocation.ProjectID == p.ProjectID && t.Status.StatusName != "Completed"
                    ),
                    Overdue = activeTasks.Count(t =>
                        t.Allocation.ProjectID == p.ProjectID
                        && t.DueDate.HasValue
                        && t.DueDate.Value.Date < today
                        && t.Status.StatusName != "Completed"
                    ),
                })
                .OrderBy(x => x.Project)
                .ToListAsync();

            return result;
        }

        public async Task<AdminStatisticsDto> AdminStatistics()
        {
            var activeUsers = _context.Users.Where(u => !u.IsDeleted && u.IsActive);
            var students = _context.UserRoles.Where(ur =>
                !ur.User.IsDeleted
                && ur.User.IsActive
                && !ur.Role.IsDeleted
                && ur.Role.RoleName == "Student"
            );
            var faculty = _context.UserRoles.Where(ur =>
                !ur.User.IsDeleted
                && ur.User.IsActive
                && !ur.Role.IsDeleted
                && ur.Role.RoleName == "Faculty"
            );

            var activeProjects = _context.Projects.Where(p => !p.IsDeleted);
            var activeTasks = _context.Tasks.Where(t =>
                !t.IsDeleted
                && !t.Allocation.IsDeleted
                && t.Allocation.IsActive
                && !t.Allocation.Project.IsDeleted
            );

            var totalTasks = await activeTasks.CountAsync();
            var completedTasks = await activeTasks.CountAsync(t =>
                t.Status.StatusName == "Completed"
            );
            var activeProjectsCount = await activeProjects.CountAsync();
            var completedProjects = await activeProjects.CountAsync(p =>
                p.Status.StatusName == "Completed" || p.ProgressPercentage >= 100
            );

            var overallProgress = await activeProjects.AnyAsync()
                ? await activeProjects.AverageAsync(p => p.ProgressPercentage)
                : 0m;

            return new AdminStatisticsDto
            {
                TotalUsers = await activeUsers.CountAsync(),
                TotalStudents = await students.Select(x => x.UserID).Distinct().CountAsync(),
                TotalFaculty = await faculty.Select(x => x.UserID).Distinct().CountAsync(),
                TotalProjects = await _context.Projects.CountAsync(p => !p.IsDeleted),
                ActiveProjects = activeProjectsCount,
                CompletedProjects = completedProjects,
                TotalTasks = totalTasks,
                CompletedTasks = completedTasks,
                PendingTasks = totalTasks - completedTasks,
                OverallProgress = Math.Round(overallProgress, 2),
            };
        }

        public async Task<FacultyDashboardDto> Faculty(int userId)
        {
            try
            {
                if (userId <= 0)
                    throw new ArgumentException("Invalid faculty user id.", nameof(userId));

                // Step 1: read only the project IDs belonging to this faculty.
                // Keeping this query independent from navigation properties makes the
                // dashboard reliable even when EF has to work with an older database.
                var projectRows = await _context.Projects
                    .AsNoTracking()
                    .Where(p => p.FacultyID == userId && !p.IsDeleted)
                    .Select(p => new
                    {
                        p.ProjectID,
                        p.StudentID,
                        p.ProgressPercentage
                    })
                    .ToListAsync();

                var projectIds = projectRows.Select(p => p.ProjectID).ToList();

                // Step 2: allocations are scoped by FacultyID and active/non-deleted state.
                // This avoids filtering Tasks through Allocation.Project navigation properties.
                var allocationRows = await _context.ProjectAllocations
                    .AsNoTracking()
                    .Where(a =>
                        a.FacultyID == userId
                        && a.IsActive
                        && !a.IsDeleted
                        && !a.Project.IsDeleted
                    )
                    .Select(a => new
                    {
                        a.AllocationID,
                        a.ProjectID,
                        a.StudentID
                    })
                    .ToListAsync();

                var allocationIds = allocationRows.Select(a => a.AllocationID).ToList();

                // Step 3: tasks are loaded only for the faculty's active allocations.
                // Include Status once here so the response does not depend on lazy loading.
                var taskRows = allocationIds.Count == 0
                    ? new List<SPMSAPI.Models.Task>()
                    : await _context.Tasks
                        .AsNoTracking()
                        .Include(t => t.Status)
                        .Where(t => allocationIds.Contains(t.AllocationID) && !t.IsDeleted)
                        .ToListAsync();

                var completed = taskRows.Count(t =>
                    string.Equals(t.Status?.StatusName, "Completed", StringComparison.OrdinalIgnoreCase)
                );

                var upcoming = taskRows
                    .Where(t =>
                        t.DueDate.HasValue
                        && t.DueDate.Value >= DateTime.UtcNow
                        && !string.Equals(
                            t.Status?.StatusName,
                            "Completed",
                            StringComparison.OrdinalIgnoreCase
                        )
                    )
                    .OrderBy(t => t.DueDate)
                    .Take(5)
                    .Select(t => new UpcomingTaskDto
                    {
                        TaskId = t.TaskID,
                        TaskTitle = t.TaskTitle,
                        DueDate = t.DueDate,
                        Status = t.Status?.StatusName ?? "Unknown"
                    })
                    .ToList();

                var averageProgress = projectRows.Count == 0
                    ? 0m
                    : Math.Round(projectRows.Average(p => p.ProgressPercentage), 2);

                return new FacultyDashboardDto
                {
                    ProjectCount = projectRows.Count,
                    StudentCount = projectRows.Select(p => p.StudentID).Distinct().Count(),
                    TotalTasks = taskRows.Count,
                    CompletedTasks = completed,
                    PendingTasks = Math.Max(0, taskRows.Count - completed),
                    AverageProgress = averageProgress,
                    UpcomingDeadlines = upcoming
                };
            }
            catch
            {
                throw;
            }
        }

        public async Task<StudentDashboardDto> Student(int userId)
        {
            var projects = _context.Projects
                .Include(x => x.Status)
                .Where(x => x.StudentID == userId && !x.IsDeleted);
            var tasks = _context.Tasks
                .Include(x => x.Status)
                .Include(x => x.Allocation)
                    .ThenInclude(a => a.Project)
                .Where(x =>
                    x.Allocation.StudentID == userId
                    && !x.IsDeleted
                    && !x.Allocation.IsDeleted
                    && x.Allocation.IsActive
                    && !x.Allocation.Project.IsDeleted
                );
            var total = await tasks.CountAsync();
            var completed = await tasks.CountAsync(x => x.Status.StatusName == "Completed");
            var score = await tasks
                .Where(x => x.EarnedScore.HasValue)
                .SumAsync(x => x.EarnedScore!.Value);
            return new()
            {
                ProjectCount = await projects.CountAsync(),
                TotalTasks = total,
                CompletedTasks = completed,
                PendingTasks = total - completed,
                Progress = total == 0 ? 0 : Math.Round(completed * 100m / total, 2),
                EarnedScore = score,
                UpcomingDeadlines = await tasks
                    .Where(x =>
                        x.DueDate.HasValue
                        && x.DueDate >= DateTime.UtcNow
                        && x.Status.StatusName != "Completed"
                    )
                    .OrderBy(x => x.DueDate)
                    .Take(5)
                    .Select(x => new UpcomingTaskDto
                    {
                        TaskId = x.TaskID,
                        TaskTitle = x.TaskTitle,
                        DueDate = x.DueDate,
                        Status = x.Status.StatusName,
                    })
                    .ToListAsync(),
            };
        }

        private static string GetGrade(decimal percentage)
        {
            if (percentage >= 90)
                return "A";
            if (percentage >= 80)
                return "B";
            if (percentage >= 70)
                return "C";
            if (percentage >= 60)
                return "D";
            return "F";
        }
    }
}
