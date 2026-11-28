namespace SPMSAPI.Dto.Dashboard
{
    // Existing dashboard DTOs are kept for Faculty and Student dashboards.
    public class AdminDashboardDto
    {
        // Existing summary fields.
        public int TotalUsers { get; set; }
        public int TotalStudents { get; set; }
        public int TotalFaculty { get; set; }
        public int TotalProjects { get; set; }
        public int ActiveProjects { get; set; }
        public int CompletedProjects { get; set; }
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int PendingTasks { get; set; }
        public decimal OverallProgress { get; set; }

        // LINQ practical/dashboard statistics.
        public int TotalStudentsRegistered { get; set; }
        public int TotalFacultyGuidingProjects { get; set; }
        public int TotalProjectsAvailable { get; set; }
        public List<TaskStatusCountDto> TasksByStatus { get; set; } = new();
        public List<TaskPriorityCountDto> TasksByPriority { get; set; } = new();
        public List<FacultyProjectCountDto> ProjectsByFaculty { get; set; } = new();
        public List<StudentTaskCountDto> TasksByStudent { get; set; } = new();
        public List<StudentAverageScoreDto> Top10StudentsByAverageEarnedScore { get; set; } = new();
        public List<StudentPerformanceDto> Bottom10StudentsByAverageEarnedScore { get; set; } =
            new();
        public List<OverdueTaskDto> OverdueTasks { get; set; } = new();
        public List<FollowUpTaskDto> FollowUpTasksNext7Days { get; set; } = new();
        public List<GradeCountDto> StudentsByGrade { get; set; } = new();
        public List<MonthlyCompletedTaskDto> CompletedTasksByMonth { get; set; } = new();
        public List<RoleActiveUserCountDto> ActiveUsersByRole { get; set; } = new();
        public List<RoleUserDto> UsersByRole { get; set; } = new();
        public List<RoleUserCountDto> RolesWithMoreThan10Users { get; set; } = new();
        public List<RoleStatisticsDto> RoleStatistics { get; set; } = new();
        public List<UpcomingTaskDetailDto> TasksDueNext7Days { get; set; } = new();
        public List<ProjectTaskSummaryDto> ProjectTaskSummaries { get; set; } = new();
        public List<ProjectScoreSummaryDto> ProjectScoreSummaries { get; set; } = new();
        public List<ProjectAverageScoreDto> Top10ProjectsByAverageEarnedScore { get; set; } = new();
        public List<FacultyProjectTaskSummaryDto> FacultyProjectTaskSummaries { get; set; } = new();
        public List<StudentTaskStatisticsDto> StudentTaskStatistics { get; set; } = new();
        public List<OverdueProjectDto> OverdueProjects { get; set; } = new();
        public List<MonthlyCompletedTaskDto> CompletedTasksByMonthNumber { get; set; } = new();
        public List<FacultyProgressRankDto> FacultyProgressRanking { get; set; } = new();
        public List<ProjectTaskStatisticsDto> ProjectTaskStatistics { get; set; } = new();
    }

    public class FacultyDashboardDto
    {
        public int ProjectCount { get; set; }
        public int StudentCount { get; set; }
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int PendingTasks { get; set; }
        public List<UpcomingTaskDto> UpcomingDeadlines { get; set; } = new();
        public decimal AverageProgress { get; set; }
    }

    public class StudentDashboardDto
    {
        public int ProjectCount { get; set; }
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int PendingTasks { get; set; }
        public List<UpcomingTaskDto> UpcomingDeadlines { get; set; } = new();
        public decimal Progress { get; set; }
        public decimal EarnedScore { get; set; }
    }

    public class UpcomingTaskDto
    {
        public int TaskId { get; set; }
        public string TaskTitle { get; set; } = string.Empty;
        public DateTime? DueDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class TaskStatusCountDto
    {
        public string Status { get; set; } = string.Empty;
        public int Tasks { get; set; }
    }

    public class TaskPriorityCountDto
    {
        public string Priority { get; set; } = string.Empty;
        public int Tasks { get; set; }
    }

    public class FacultyProjectCountDto
    {
        public int FacultyId { get; set; }
        public string Faculty { get; set; } = string.Empty;
        public int Projects { get; set; }
    }

    public class StudentTaskCountDto
    {
        public int StudentId { get; set; }
        public string Student { get; set; } = string.Empty;
        public int Tasks { get; set; }
    }

    public class StudentAverageScoreDto
    {
        public int StudentId { get; set; }
        public string Student { get; set; } = string.Empty;
        public decimal AvgScore { get; set; }
    }

    public class StudentPerformanceDto
    {
        public int Rank { get; set; }
        public int StudentId { get; set; }
        public string Student { get; set; } = string.Empty;
        public int TotalTasks { get; set; }
        public decimal AverageScore { get; set; }
    }

    public class OverdueTaskDto
    {
        public int TaskId { get; set; }
        public string TaskTitle { get; set; } = string.Empty;
        public string Student { get; set; } = string.Empty;
        public string Faculty { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public int DaysOverdue { get; set; }
    }

    public class FollowUpTaskDto
    {
        public int TaskId { get; set; }
        public string TaskTitle { get; set; } = string.Empty;
        public string Student { get; set; } = string.Empty;
        public string Faculty { get; set; } = string.Empty;
        public DateTime FollowUpDate { get; set; }
    }

    public class GradeCountDto
    {
        public string Grade { get; set; } = string.Empty;
        public int Students { get; set; }
    }

    public class MonthlyCompletedTaskDto
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public string MonthName { get; set; } = string.Empty;
        public int CompletedTasks { get; set; }
    }

    public class RoleActiveUserCountDto
    {
        public string Role { get; set; } = string.Empty;
        public int ActiveUsers { get; set; }
    }

    public class RoleUserDto
    {
        public string Role { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
    }

    public class RoleUserCountDto
    {
        public string Role { get; set; } = string.Empty;
        public int TotalUsers { get; set; }
    }

    public class RoleStatisticsDto
    {
        public string Role { get; set; } = string.Empty;
        public int TotalUsers { get; set; }
        public int ActiveUsers { get; set; }
        public int InactiveUsers { get; set; }
    }

    public class UpcomingTaskDetailDto
    {
        public int TaskId { get; set; }
        public string TaskTitle { get; set; } = string.Empty;
        public string Project { get; set; } = string.Empty;
        public string Student { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public int DaysRemaining { get; set; }
    }

    public class ProjectTaskSummaryDto
    {
        public int ProjectId { get; set; }
        public string Project { get; set; } = string.Empty;
        public int Tasks { get; set; }
        public int Completed { get; set; }
        public int Pending { get; set; }
        public decimal AvgProgress { get; set; }
    }

    public class ProjectScoreSummaryDto
    {
        public int ProjectId { get; set; }
        public string Project { get; set; } = string.Empty;
        public decimal TotalAssignedScore { get; set; }
        public decimal TotalEarnedScore { get; set; }
        public decimal ScorePercentage { get; set; }
    }

    public class ProjectAverageScoreDto
    {
        public int Rank { get; set; }
        public int ProjectId { get; set; }
        public string Project { get; set; } = string.Empty;
        public decimal AverageScore { get; set; }
    }

    public class FacultyProjectTaskSummaryDto
    {
        public int FacultyId { get; set; }
        public string Faculty { get; set; } = string.Empty;
        public int TotalProjects { get; set; }
        public int TotalTasks { get; set; }
        public decimal AvgProgress { get; set; }
    }

    public class StudentTaskStatisticsDto
    {
        public int StudentId { get; set; }
        public string Student { get; set; } = string.Empty;
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int PendingTasks { get; set; }
        public decimal AvgScore { get; set; }
    }

    public class OverdueProjectDto
    {
        public int ProjectId { get; set; }
        public string Project { get; set; } = string.Empty;
        public string Student { get; set; } = string.Empty;
        public string Faculty { get; set; } = string.Empty;
        public DateTime EndDate { get; set; }
        public decimal Progress { get; set; }
    }

    public class FacultyProgressRankDto
    {
        public int Rank { get; set; }
        public int FacultyId { get; set; }
        public string Faculty { get; set; } = string.Empty;
        public decimal AvgProgress { get; set; }
    }

    public class ProjectTaskStatisticsDto
    {
        public int ProjectId { get; set; }
        public string Project { get; set; } = string.Empty;
        public int TotalTasks { get; set; }
        public int Completed { get; set; }
        public int Pending { get; set; }
        public int Overdue { get; set; }
    }

    public class AdminStatisticsDto
    {
        public int TotalUsers { get; set; }
        public int TotalStudents { get; set; }
        public int TotalFaculty { get; set; }
        public int TotalProjects { get; set; }
        public int ActiveProjects { get; set; }
        public int CompletedProjects { get; set; }
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int PendingTasks { get; set; }
        public decimal OverallProgress { get; set; }
    }
}
