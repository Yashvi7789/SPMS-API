using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SPMSAPI.Dto.Roles;
using SPMSAPI.GenericResponce;
using SPMSAPI.IServices;

namespace SPMSAPI.Controllers
{
    [ApiController, Route("api/v1/[controller]"), Route("api/[controller]"), Authorize(Roles = "Admin")]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _service;

        public RoleController(IRoleService service) => _service = service;

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddRole(ReqAddRoleDto dto)
        {
            var r = await _service.AddRole(dto);
            return r.Item1 switch
            {
                0 => BadRequest(ResponseResult<string>.Failure(null, r.Item2, 400)),
                1 => Conflict(ResponseResult<string>.Failure(null, r.Item2, 409)),
                _ => StatusCode(201, ResponseResult<ResRoleDto>.Success(r.Item3, r.Item2, 201)),
            };
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetRole(int id)
        {
            var r = await _service.GetRole(id);
            return r.Item1 switch
            {
                0 => BadRequest(ResponseResult<string>.Failure(null, r.Item2, 400)),
                1 => NotFound(ResponseResult<string>.Failure(null, r.Item2, 404)),
                _ => Ok(ResponseResult<ResRoleDto>.Success(r.Item3, r.Item2, 200)),
            };
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRoles([FromQuery] ReqRolePaginationDto dto)
        {
            var r = await _service.GetAllRoles(dto);
            return Ok(ResponseResult<PageResponce<ResRoleDto>>.Success(r.Item3, r.Item2, 200));
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateRole(int id, ReqUpdateRoleDto dto)
        {
            var r = await _service.UpdateRole(id, dto);
            return r.Item1 switch
            {
                0 => BadRequest(ResponseResult<string>.Failure(null, r.Item2, 400)),
                1 => NotFound(ResponseResult<string>.Failure(null, r.Item2, 404)),
                2 => Conflict(ResponseResult<string>.Failure(null, r.Item2, 409)),
                _ => Ok(ResponseResult<ResRoleDto>.Success(r.Item3, r.Item2, 200)),
            };
        }

        [HttpPatch("{id:int}/soft-delete")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var r = await _service.SoftDeleteRole(id);
            return r.Item1 switch
            {
                0 => NotFound(ResponseResult<string>.Failure(null, r.Item2, 404)),
                1 => BadRequest(ResponseResult<string>.Failure(null, r.Item2, 400)),
                _ => Ok(ResponseResult<ResRoleDto>.Success(r.Item3, r.Item2, 200)),
            };
        }

        [HttpPatch("{id:int}/restore")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Restore(int id)
        {
            var r = await _service.RestoreRole(id);
            return r.Item1 switch
            {
                0 => NotFound(ResponseResult<string>.Failure(null, r.Item2, 404)),
                1 => BadRequest(ResponseResult<string>.Failure(null, r.Item2, 400)),
                _ => Ok(ResponseResult<ResRoleDto>.Success(r.Item3, r.Item2, 200)),
            };
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> HardDelete(int id)
        {
            var r = await _service.HardDeleteRole(id);
            return r.Item1 switch
            {
                0 => NotFound(ResponseResult<string>.Failure(null, r.Item2, 404)),
                1 => BadRequest(ResponseResult<string>.Failure(null, r.Item2, 400)),
                2 => Conflict(ResponseResult<string>.Failure(null, r.Item2, 409)),
                _ => Ok(ResponseResult<ResRoleDto>.Success(r.Item3, r.Item2, 200)),
            };
        }
    }
}
