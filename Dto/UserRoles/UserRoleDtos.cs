namespace SPMSAPI.Dto.UserRoles
{
    public class ReqAssignUserRoleDto
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
    }

    public class ResUserRoleDto
    {
        public int UserRoleId { get; set; }
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
    }
}
