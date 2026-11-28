using Microsoft.AspNetCore.Mvc;
using SPMSAPI.Dto.Auth;
using SPMSAPI.Dto.Users;
using SPMSAPI.GenericResponce;
using SPMSAPI.IServices;

namespace SPMSAPI.Controllers
{
    [ApiController, Route("api/v1/[controller]"), Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;

        public AuthController(IAuthService service) => _service = service;

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var r = await _service.LoginUser(dto);
            return r.Item1 == 2
                ? Ok(ResponseResult<LoginResponseDto>.Success(r.Item3, r.Item2, 200))
                : Unauthorized(ResponseResult<string>.Failure(null, r.Item2, 401));
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var r = await _service.RegisterUser(dto);
            return r.Item1 switch
            {
                0 => Conflict(ResponseResult<string>.Failure(null, r.Item2, 409)),
                1 => BadRequest(ResponseResult<string>.Failure(null, r.Item2, 400)),
                _ => StatusCode(201, ResponseResult<int?>.Success(r.Item3, r.Item2, 201)),
            };
        }
    }
}
