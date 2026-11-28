using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SPMSAPI.Dto.Projects;
using SPMSAPI.GenericResponce;
using SPMSAPI.IServices;

namespace SPMSAPI.Controllers
{
    [ApiController, Route("api/v1/[controller]"), Route("api/[controller]"), Authorize]
    public class ProjectController : ControllerBase
    {
        private readonly IProjectService _service;

        public ProjectController(IProjectService service) => _service = service;

        private IActionResult Result(
            int code,
            string msg,
            object? data = null,
            int successCode = 200
        )
        {
            return code switch
            {
                0 => BadRequest(ResponseResult<string>.Failure(null, msg, 400)),
                1 => NotFound(ResponseResult<string>.Failure(null, msg, 404)),
                2 => Conflict(ResponseResult<string>.Failure(null, msg, 409)),
                4 => StatusCode(403, ResponseResult<string>.Failure(null, msg, 403)),
                _ => StatusCode(
                    successCode,
                    ResponseResult<object?>.Success(data, msg, successCode)
                ),
            };
        }

        [HttpPost, Authorize(Roles = "Admin,Faculty")]
        public async Task<IActionResult> Add(ReqProjectDto dto)
        {
            var r = await _service.Add(dto);
            return Result(r.Item1, r.Item2, r.Item3, 201);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var r = await _service.Get(id);
            return Result(r.Item1, r.Item2, r.Item3);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] ReqProjectPaginationDto dto)
        {
            var r = await _service.GetAll(dto);
            return Ok(ResponseResult<PageResponce<ResProjectDto>>.Success(r.Item3, r.Item2, 200));
        }

        [HttpPut("{id:int}"), Authorize(Roles = "Admin,Faculty")]
        public async Task<IActionResult> Update(int id, ReqProjectDto dto)
        {
            var r = await _service.Update(id, dto);
            return Result(r.Item1, r.Item2, r.Item3);
        }

        [HttpPatch("{id:int}/soft-delete"), Authorize(Roles = "Admin,Faculty")]
        public async Task<IActionResult> Delete(int id)
        {
            var r = await _service.Delete(id);
            return Result(r.Item1, r.Item2, r.Item3);
        }

        [HttpPatch("{id:int}/restore"), Authorize(Roles = "Admin,Faculty")]
        public async Task<IActionResult> Restore(int id)
        {
            var r = await _service.Restore(id);
            return Result(r.Item1, r.Item2, r.Item3);
        }
    }
}
