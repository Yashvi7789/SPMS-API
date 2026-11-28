using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SPMSAPI.Dto.UserRoles;
using SPMSAPI.GenericResponce;
using SPMSAPI.IServices;

namespace SPMSAPI.Controllers
{
    [ApiController, Route("api/v1/[controller]"), Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class UserRoleController : ControllerBase
    {
        private readonly IUserRoleService _service;

        public UserRoleController(IUserRoleService service) => _service = service;

        [HttpPost]
        public async Task<IActionResult> Assign(ReqAssignUserRoleDto dto)
        {
            var r = await _service.Assign(dto);
            return r.Item1 switch
            {
                0 => BadRequest(ResponseResult<string>.Failure(null, r.Item2, 400)),
                1 => NotFound(ResponseResult<string>.Failure(null, r.Item2, 404)),
                2 => Conflict(ResponseResult<string>.Failure(null, r.Item2, 409)),
                _ => Ok(ResponseResult<ResUserRoleDto>.Success(r.Item3, r.Item2, 200)),
            };
        }

        [HttpDelete("users/{userId:int}/roles/{roleId:int}")]
        public async Task<IActionResult> Remove(int userId, int roleId)
        {
            var r = await _service.Remove(userId, roleId);
            return r.Item1 switch
            {
                0 => NotFound(ResponseResult<string>.Failure(null, r.Item2, 404)),
                2 => Conflict(ResponseResult<string>.Failure(null, r.Item2, 409)),
                _ => Ok(ResponseResult<ResUserRoleDto>.Success(r.Item3, r.Item2, 200)),
            };
        }

        [HttpGet("users/{userId:int}")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            var r = await _service.GetByUser(userId);
            return Ok(ResponseResult<List<ResUserRoleDto>>.Success(r.Item3, r.Item2, 200));
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10
        )
        {
            var r = await _service.GetAll(pageNumber, pageSize);
            return Ok(ResponseResult<PageResponce<ResUserRoleDto>>.Success(r.Item3, r.Item2, 200));
        }
    }
}
