using SPMSAPI.Dto.Roles;
using SPMSAPI.GenericResponce;

namespace SPMSAPI.IServices
{
    public interface IRoleService
    {
        Task<(int, string, ResRoleDto?)> AddRole(ReqAddRoleDto dto);
        Task<(int, string, ResRoleDto?)> GetRole(int id);
        Task<(int, string, PageResponce<ResRoleDto>)> GetAllRoles(ReqRolePaginationDto dto);
        Task<(int, string, ResRoleDto?)> UpdateRole(int id, ReqUpdateRoleDto dto);
        Task<(int, string, ResRoleDto?)> SoftDeleteRole(int id);
        Task<(int, string, ResRoleDto?)> RestoreRole(int id);
        Task<(int, string, ResRoleDto?)> HardDeleteRole(int id);
    }
}
