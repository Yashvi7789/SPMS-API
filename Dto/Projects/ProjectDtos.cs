namespace SPMSAPI.Dto.Projects
{
    public class ReqProjectDto
    {
        public string ProjectTitle { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int StudentId { get; set; }
        public int FacultyId { get; set; }
        public int ProjectStatus { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }

    public class ReqProjectPaginationDto
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? Search { get; set; }
        public int? StudentId { get; set; }
        public int? FacultyId { get; set; }
        public int? StatusId { get; set; }
        public string? SortBy { get; set; }
        public string SortOrder { get; set; } = "asc";
    }

    public class ResProjectDto
    {
        public int ProjectId { get; set; }
        public string ProjectTitle { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public int FacultyId { get; set; }
        public string FacultyName { get; set; } = string.Empty;
        public int ProjectStatus { get; set; }
        public string StatusName { get; set; } = string.Empty;
        public DateTime AssignedDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public decimal ProgressPercentage { get; set; }
        public bool IsDeleted { get; set; }
    }
}
