using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SPMSAPI.Dto.Users;
using SPMSAPI.GenericResponce;
using SPMSAPI.IServices;

namespace SPMSAPI.Controllers
{
    [ApiController, Route("api/v1/[controller]"), Route("api/[controller]"), Authorize(Roles = "Admin")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _service;

        public UserController(IUserService service) => _service = service;

        [HttpPost]
        public async Task<IActionResult> Add(CreateUserDto dto)
        {
            var r = await _service.AddUser(dto);
            return r.Item1 switch
            {
                0 => BadRequest(ResponseResult<string>.Failure(null, r.Item2, 400)),
                1 => NotFound(ResponseResult<string>.Failure(null, r.Item2, 404)),
                2 => Conflict(ResponseResult<string>.Failure(null, r.Item2, 409)),
                _ => StatusCode(201, ResponseResult<ResUserDto>.Success(r.Item3, r.Item2, 201)),
            };
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var r = await _service.GetUser(id);
            return r.Item1 == 1
                ? NotFound(ResponseResult<string>.Failure(null, r.Item2, 404))
                : Ok(ResponseResult<ResUserDto>.Success(r.Item3, r.Item2, 200));
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] ReqUserPaginationDto dto)
        {
            var r = await _service.GetAllUsers(dto);
            return Ok(ResponseResult<PageResponce<ResUserDto>>.Success(r.Item3, r.Item2, 200));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateUserDto dto)
        {
            var r = await _service.UpdateUser(id, dto);
            return r.Item1 switch
            {
                0 => BadRequest(ResponseResult<string>.Failure(null, r.Item2, 400)),
                1 => NotFound(ResponseResult<string>.Failure(null, r.Item2, 404)),
                2 => Conflict(ResponseResult<string>.Failure(null, r.Item2, 409)),
                _ => Ok(ResponseResult<ResUserDto>.Success(r.Item3, r.Item2, 200)),
            };
        }

        [HttpPatch("{id:int}/soft-delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var r = await _service.SoftDeleteUser(id);
            return r.Item1 switch
            {
                0 => NotFound(ResponseResult<string>.Failure(null, r.Item2, 404)),
                1 => BadRequest(ResponseResult<string>.Failure(null, r.Item2, 400)),
                _ => Ok(ResponseResult<ResUserDto>.Success(r.Item3, r.Item2, 200)),
            };
        }

        [HttpPatch("{id:int}/restore")]
        public async Task<IActionResult> Restore(int id)
        {
            var r = await _service.RestoreUser(id);
            return r.Item1 switch
            {
                0 => NotFound(ResponseResult<string>.Failure(null, r.Item2, 404)),
                1 => BadRequest(ResponseResult<string>.Failure(null, r.Item2, 400)),
                _ => Ok(ResponseResult<ResUserDto>.Success(r.Item3, r.Item2, 200)),
            };
        }
    }
}
