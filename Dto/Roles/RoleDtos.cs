namespace SPMSAPI.Dto.Roles
{
    public class ReqAddRoleDto
    {
        public string RoleName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    public class ReqUpdateRoleDto
    {
        public string RoleName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    public class ReqRolePaginationDto
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? Search { get; set; }
        public string? SortBy { get; set; }
        public string SortOrder { get; set; } = "asc";
    }

    public class ResRoleDto
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
