using SPMSAPI.Dto.UserRoles;
using SPMSAPI.GenericResponce;

namespace SPMSAPI.IServices
{
    public interface IUserRoleService
    {
        Task<(int, string, ResUserRoleDto?)> Assign(ReqAssignUserRoleDto dto);
        Task<(int, string, ResUserRoleDto?)> Remove(int userId, int roleId);
        Task<(int, string, List<ResUserRoleDto>)> GetByUser(int userId);
        Task<(int, string, PageResponce<ResUserRoleDto>)> GetAll(int pageNumber, int pageSize);
    }
}
