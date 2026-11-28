using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SPMSAPI.Data;
using SPMSAPI.Dto.Users;
using SPMSAPI.GenericResponce;
using SPMSAPI.IServices;
using SPMSAPI.Models;

namespace SPMSAPI.Controllers
{
    // API version 1 is intentionally isolated here so existing /api routes remain unchanged.
    [ApiController]
    [Route("api/v1/[controller]")]
    [Route("api/[controller]")] // Backward-compatible legacy route
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IFileStorageService _fileStorage;
        private readonly ILogger<ProfileController> _logger;

        public ProfileController(
            AppDbContext context,
            IFileStorageService fileStorage,
            ILogger<ProfileController> logger
        )
        {
            _context = context;
            _fileStorage = fileStorage;
            _logger = logger;
        }

        // POST /api/v1/Profile/me/picture
        // Works for Admin, Faculty and Student. A user can upload only their own picture.
        [HttpPost("me/picture")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadMyPicture([FromForm] IFormFile? file)
        {
            try
            {
                if (!TryGetCurrentUserId(out var userId))
                    return Unauthorized(ResponseResult<string>.Failure(null, "Invalid user identity.", 401));

                return await UploadPictureInternal(userId, file);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading own profile picture.");
                return StatusCode(500, ResponseResult<string>.Failure(null, "Unable to upload profile picture.", 500));
            }
        }

        // POST /api/v1/Profile/{userId}/picture
        // Admin can upload for any active user. Faculty/Student can upload only for themselves.
        [HttpPost("{userId:int}/picture")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadPicture(int userId, [FromForm] IFormFile? file)
        {
            string? newPath = null;

            try
            {
                if (!TryGetCurrentUserId(out var currentUserId))
                    return Unauthorized(ResponseResult<string>.Failure(null, "Invalid user identity.", 401));

                if (userId <= 0)
                    return BadRequest(ResponseResult<string>.Failure(null, "Invalid user ID.", 400));

                var isAdmin = await IsUserInRoleAsync(currentUserId, "Admin");
                if (!isAdmin && currentUserId != userId)
                    return StatusCode(403, ResponseResult<string>.Failure(null, "You can upload a profile picture only for your own account.", 403));

                if (file == null || file.Length == 0)
                    return BadRequest(ResponseResult<string>.Failure(null, "Please select a profile picture.", 400));

                var user = await _context.Users.FirstOrDefaultAsync(x => x.UserID == userId && !x.IsDeleted);
                if (user == null)
                    return NotFound(ResponseResult<string>.Failure(null, "User not found.", 404));

                var oldPath = user.ProfilePicturePath;
                newPath = await _fileStorage.SaveProfilePictureAsync(file);

                user.ProfilePicturePath = newPath;
                user.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                // Old file is deliberately deleted only after the DB update succeeds.
                await _fileStorage.DeleteProfilePictureAsync(oldPath);
                newPath = null; // Do not delete the new file in the catch block after success.

                return Ok(ResponseResult<ResUserDto>.Success(
                    await BuildUserDtoAsync(user),
                    "Profile picture uploaded successfully.",
                    200));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ResponseResult<string>.Failure(null, ex.Message, 400));
            }
            catch (Exception ex)
            {
                if (!string.IsNullOrWhiteSpace(newPath))
                    await _fileStorage.DeleteProfilePictureAsync(newPath);

                _logger.LogError(ex, "Error uploading profile picture for user {UserId}.", userId);
                return StatusCode(500, ResponseResult<string>.Failure(null, "Unable to upload profile picture.", 500));
            }
        }

        // GET /api/v1/Profile/me
        // Useful for all three roles to verify the saved ProfilePicturePath.
        [HttpGet("me")]
        public async Task<IActionResult> GetMyProfile()
        {
            try
            {
                if (!TryGetCurrentUserId(out var userId))
                    return Unauthorized(ResponseResult<string>.Failure(null, "Invalid user identity.", 401));

                var user = await _context.Users.FirstOrDefaultAsync(x => x.UserID == userId && !x.IsDeleted);
                if (user == null)
                    return NotFound(ResponseResult<string>.Failure(null, "User not found.", 404));

                return Ok(ResponseResult<ResUserDto>.Success(
                    await BuildUserDtoAsync(user),
                    "Profile fetched successfully.",
                    200));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching current profile.");
                return StatusCode(500, ResponseResult<string>.Failure(null, "Unable to fetch profile.", 500));
            }
        }

        // DELETE /api/v1/Profile/me/picture
        // Removes the current user's picture without affecting the rest of the profile.
        [HttpDelete("me/picture")]
        public async Task<IActionResult> DeleteMyPicture()
        {
            try
            {
                if (!TryGetCurrentUserId(out var userId))
                    return Unauthorized(ResponseResult<string>.Failure(null, "Invalid user identity.", 401));

                var user = await _context.Users.FirstOrDefaultAsync(x => x.UserID == userId && !x.IsDeleted);
                if (user == null)
                    return NotFound(ResponseResult<string>.Failure(null, "User not found.", 404));

                var oldPath = user.ProfilePicturePath;
                user.ProfilePicturePath = null;
                user.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                await _fileStorage.DeleteProfilePictureAsync(oldPath);

                return Ok(ResponseResult<string>.Success(null, "Profile picture removed successfully.", 200));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting current profile picture.");
                return StatusCode(500, ResponseResult<string>.Failure(null, "Unable to remove profile picture.", 500));
            }
        }

        private async Task<IActionResult> UploadPictureInternal(int userId, IFormFile? file)
        {
            string? newPath = null;
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest(ResponseResult<string>.Failure(null, "Please select a profile picture.", 400));

                var user = await _context.Users.FirstOrDefaultAsync(x => x.UserID == userId && !x.IsDeleted);
                if (user == null)
                    return NotFound(ResponseResult<string>.Failure(null, "User not found.", 404));

                var oldPath = user.ProfilePicturePath;
                newPath = await _fileStorage.SaveProfilePictureAsync(file);
                user.ProfilePicturePath = newPath;
                user.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                await _fileStorage.DeleteProfilePictureAsync(oldPath);
                newPath = null;

                return Ok(ResponseResult<ResUserDto>.Success(
                    await BuildUserDtoAsync(user),
                    "Profile picture uploaded successfully.",
                    200));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ResponseResult<string>.Failure(null, ex.Message, 400));
            }
            catch (Exception ex)
            {
                if (!string.IsNullOrWhiteSpace(newPath))
                    await _fileStorage.DeleteProfilePictureAsync(newPath);

                _logger.LogError(ex, "Error uploading own profile picture for user {UserId}.", userId);
                return StatusCode(500, ResponseResult<string>.Failure(null, "Unable to upload profile picture.", 500));
            }
        }

        private async Task<bool> IsUserInRoleAsync(int userId, string roleName)
        {
            return await _context.UserRoles
                .AsNoTracking()
                .AnyAsync(x => x.UserID == userId && !x.Role.IsDeleted && x.Role.RoleName == roleName);
        }

        private async Task<ResUserDto> BuildUserDtoAsync(User user)
        {
            return new ResUserDto
            {
                UserId = user.UserID,
                FullName = user.FullName,
                UserCode = user.UserCode,
                Email = user.Email,
                MobileNumber = user.MobileNumber,
                ProfilePicturePath = user.ProfilePicturePath,
                IsActive = user.IsActive,
                IsDeleted = user.IsDeleted,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt,
                Roles = await _context.UserRoles
                    .AsNoTracking()
                    .Where(x => x.UserID == user.UserID && !x.Role.IsDeleted)
                    .Select(x => x.Role.RoleName)
                    .Distinct()
                    .ToListAsync()
            };
        }

        private bool TryGetCurrentUserId(out int userId)
        {
            var claim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                        ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            return int.TryParse(claim, out userId) && userId > 0;
        }
    }
}
