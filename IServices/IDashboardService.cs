using SPMSAPI.Dto.Dashboard;

namespace SPMSAPI.IServices
{
    public interface IDashboardService
    {
        Task<AdminDashboardDto> Admin();
        Task<AdminStatisticsDto> AdminStatistics();
        Task<FacultyDashboardDto> Faculty(int userId);
        Task<StudentDashboardDto> Student(int userId);
    }
}
