namespace SPMSAPI.Dto.ProjectAllocations
{
    public class ReqProjectAllocationDto
    {
        public int ProjectId { get; set; }
        public int StudentId { get; set; }
        public int FacultyId { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class ReqProjectAllocationPaginationDto
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int? ProjectId { get; set; }
        public int? StudentId { get; set; }
        public int? FacultyId { get; set; }
    }

    public class ResProjectAllocationDto
    {
        public int AllocationId { get; set; }
        public int ProjectId { get; set; }
        public string ProjectTitle { get; set; } = string.Empty;
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public int FacultyId { get; set; }
        public string FacultyName { get; set; } = string.Empty;
        public DateTime AllocatedDate { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
    }
}
