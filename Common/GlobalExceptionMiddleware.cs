using System.Net;
using System.Text.Json;
using SPMSAPI.GenericResponce;

namespace SPMSAPI.Common
{
    public sealed class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionMiddleware> logger
        )
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception");
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";
                var response = ResponseResult<string>.Failure(
                    null,
                    "An unexpected error occurred.",
                    500
                );
                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            }
        }
    }
}
