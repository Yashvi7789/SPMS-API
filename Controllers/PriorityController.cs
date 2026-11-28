using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SPMSAPI.Dto.Priorities;
using SPMSAPI.GenericResponce;
using SPMSAPI.IServices;

namespace SPMSAPI.Controllers
{
    [ApiController, Route("api/v1/[controller]"), Route("api/[controller]"), Authorize(Roles = "Admin")]
    public class PriorityController : ControllerBase
    {
        private readonly IPriorityService _service;

        public PriorityController(IPriorityService service) => _service = service;

        [HttpPost]
        public async Task<IActionResult> Add(ReqPriorityDto dto)
        {
            var r = await _service.Add(dto);
            return r.Item1 switch
            {
                0 => BadRequest(ResponseResult<string>.Failure(null, r.Item2, 400)),
                1 => Conflict(ResponseResult<string>.Failure(null, r.Item2, 409)),
                _ => StatusCode(201, ResponseResult<ResPriorityDto>.Success(r.Item3, r.Item2, 201)),
            };
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var r = await _service.Get(id);
            return r.Item1 == 1
                ? NotFound(ResponseResult<string>.Failure(null, r.Item2, 404))
                : Ok(ResponseResult<ResPriorityDto>.Success(r.Item3, r.Item2, 200));
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] ReqPriorityPaginationDto dto)
        {
            var r = await _service.GetAll(dto);
            return Ok(ResponseResult<PageResponce<ResPriorityDto>>.Success(r.Item3, r.Item2, 200));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, ReqPriorityDto dto)
        {
            var r = await _service.Update(id, dto);
            return r.Item1 switch
            {
                0 => BadRequest(ResponseResult<string>.Failure(null, r.Item2, 400)),
                1 => NotFound(ResponseResult<string>.Failure(null, r.Item2, 404)),
                2 => Conflict(ResponseResult<string>.Failure(null, r.Item2, 409)),
                _ => Ok(ResponseResult<ResPriorityDto>.Success(r.Item3, r.Item2, 200)),
            };
        }

        [HttpPatch("{id:int}/soft-delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var r = await _service.Delete(id);
            return r.Item1 switch
            {
                0 => NotFound(ResponseResult<string>.Failure(null, r.Item2, 404)),
                1 => BadRequest(ResponseResult<string>.Failure(null, r.Item2, 400)),
                2 => Conflict(ResponseResult<string>.Failure(null, r.Item2, 409)),
                _ => Ok(ResponseResult<ResPriorityDto>.Success(r.Item3, r.Item2, 200)),
            };
        }

        [HttpPatch("{id:int}/restore")]
        public async Task<IActionResult> Restore(int id)
        {
            var r = await _service.Restore(id);
            return r.Item1 switch
            {
                0 => NotFound(ResponseResult<string>.Failure(null, r.Item2, 404)),
                1 => BadRequest(ResponseResult<string>.Failure(null, r.Item2, 400)),
                _ => Ok(ResponseResult<ResPriorityDto>.Success(r.Item3, r.Item2, 200)),
            };
        }
    }
}
