namespace SPMSAPI.Dto.Statuses
{
    public class ReqStatusDto
    {
        public string StatusName { get; set; } = string.Empty;
        public string StatusCssClass { get; set; } = string.Empty;
    }

    public class ReqStatusPaginationDto
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? Search { get; set; }
    }

    public class ResStatusDto
    {
        public int StatusId { get; set; }
        public string StatusName { get; set; } = string.Empty;
        public string StatusCssClass { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
    }
}
