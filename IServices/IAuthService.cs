using SPMSAPI.Dto.Auth;
using SPMSAPI.Dto.Users;

namespace SPMSAPI.IServices
{
    public interface IAuthService
    {
        Task<(int, string, LoginResponseDto?)> LoginUser(LoginDto dto);
        Task<(int, string, int?)> RegisterUser(RegisterDto dto);
    }
}
