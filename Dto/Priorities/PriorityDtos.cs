namespace SPMSAPI.Dto.Priorities
{
    public class ReqPriorityDto
    {
        public string PriorityName { get; set; } = string.Empty;
        public string PriorityCssClass { get; set; } = string.Empty;
    }

    public class ReqPriorityPaginationDto
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? Search { get; set; }
    }

    public class ResPriorityDto
    {
        public int PriorityId { get; set; }
        public string PriorityName { get; set; } = string.Empty;
        public string PriorityCssClass { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
    }
}
