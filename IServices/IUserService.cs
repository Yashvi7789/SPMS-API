using SPMSAPI.Dto.Users;
using SPMSAPI.GenericResponce;

namespace SPMSAPI.IServices
{
    public interface IUserService
    {
        Task<(int, string, ResUserDto?)> AddUser(CreateUserDto dto);
        Task<(int, string, ResUserDto?)> GetUser(int id);
        Task<(int, string, PageResponce<ResUserDto>)> GetAllUsers(ReqUserPaginationDto dto);
        Task<(int, string, ResUserDto?)> UpdateUser(int id, UpdateUserDto dto);
        Task<(int, string, ResUserDto?)> SoftDeleteUser(int id);
        Task<(int, string, ResUserDto?)> RestoreUser(int id);
    }
}
