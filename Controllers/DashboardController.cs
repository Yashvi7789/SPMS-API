using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using SPMSAPI.Dto.Dashboard;
using SPMSAPI.Data;
using SPMSAPI.GenericResponce;
using SPMSAPI.IServices;

namespace SPMSAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Route("api/[controller]")] // Backward-compatible legacy route
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _service;
        private readonly AppDbContext _context;

        public DashboardController(IDashboardService service, AppDbContext context)
        {
            _service = service;
            _context = context;
        }

        [HttpGet("admin")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Admin()
        {
            var data = await _service.Admin();
            return Ok(
                ResponseResult<AdminDashboardDto>.Success(
                    data,
                    "Admin dashboard fetched successfully.",
                    200
                )
            );
        }

        
        [HttpGet("admin/statistics")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminStatistics()
        {
            var data = await _service.AdminStatistics();
            return Ok(
                ResponseResult<AdminStatisticsDto>.Success(
                    data,
                    "Admin dashboard statistics fetched successfully.",
                    200
                )
            );
        }

        
        [HttpGet("faculty")]
        [Authorize]
        public async Task<IActionResult> Faculty()
        {
            try
            {
                var id = GetUserId();

                if (id <= 0)
                {
                    return Unauthorized(
                        ResponseResult<string>.Failure(
                            null,
                            "Faculty user identity was not found in the login token.",
                            401
                        )
                    );
                }

                // Do not depend only on the JWT role claim here. Older/stale tokens
                // used by the frontend can be valid but may not contain the Faculty
                // role claim, which previously caused ASP.NET Core to return 403
                // before this action was reached. The database is the source of truth.
                var isFaculty = await _context.UserRoles
                    .AsNoTracking()
                    .AnyAsync(ur =>
                        ur.UserID == id
                        && ur.User.IsActive
                        && !ur.User.IsDeleted
                        && !ur.Role.IsDeleted
                        && ur.Role.RoleName.Trim().ToLower() == "faculty"
                    );

                if (!isFaculty)
                {
                    return StatusCode(
                        403,
                        ResponseResult<string>.Failure(
                            null,
                            "Access denied. The logged-in user is not assigned the Faculty role.",
                            403
                        )
                    );
                }

                var data = await _service.Faculty(id);

                return Ok(
                    ResponseResult<FacultyDashboardDto>.Success(
                        data,
                        "Faculty dashboard fetched successfully.",
                        200
                    )
                );
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                var logger = HttpContext.RequestServices
                    .GetRequiredService<ILogger<DashboardController>>();
                logger.LogError(
                    ex,
                    "Error while loading faculty dashboard. UserId={UserId}, TraceId={TraceId}",
                    GetUserId(),
                    HttpContext.TraceIdentifier
                );

                return StatusCode(
                    500,
                    ResponseResult<string>.Failure(
                        null,
                        "Unable to load faculty dashboard. Check the API log for the database/query error.",
                        500
                    )
                );
            }
        }

        
        [HttpGet("student")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Student()
        {
            var id = GetUserId();
            return Ok(
                ResponseResult<StudentDashboardDto>.Success(
                    await _service.Student(id),
                    "Student dashboard fetched successfully.",
                    200
                )
            );
        }

        private int GetUserId()
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(value, out var id) && id > 0)
                return id;

            // Supports tokens generated by older versions of the API that only contain `sub`.
            value = User.FindFirstValue("sub");
            return int.TryParse(value, out id) && id > 0 ? id : 0;
        }
    }
}
