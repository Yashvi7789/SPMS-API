using System.Security.Claims;

namespace SPMSAPI.Common
{
    public sealed class CurrentUser
    {
        private readonly IHttpContextAccessor _accessor;

        public CurrentUser(IHttpContextAccessor accessor) => _accessor = accessor;

        private ClaimsPrincipal User => _accessor.HttpContext?.User ?? new ClaimsPrincipal();
        public int UserId =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;
        public bool IsAdmin => User.IsInRole("Admin");
        public bool IsFaculty => User.IsInRole("Faculty");
        public bool IsStudent => User.IsInRole("Student");
    }
}
