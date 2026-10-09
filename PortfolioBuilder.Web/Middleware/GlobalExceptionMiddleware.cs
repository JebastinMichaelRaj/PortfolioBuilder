using System.Net;
using System.Text.Json;

namespace PortfolioBuilder.Web.Middleware
{
    /// <summary>
    /// Global exception handling middleware.
    /// Catches unhandled exceptions and returns appropriate responses:
    /// - JSON error for API/AJAX requests
    /// - Redirect to Error page for browser requests
    /// </summary>
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;
        private readonly IWebHostEnvironment _env;

        public GlobalExceptionMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionMiddleware> logger,
            IWebHostEnvironment env)
        {
            _next   = next;
            _logger = logger;
            _env    = env;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception on {Method} {Path}",
                    context.Request.Method, context.Request.Path);

                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            // If response already started, can't modify headers
            if (context.Response.HasStarted)
            {
                _logger.LogWarning("Response already started — cannot modify headers.");
                return;
            }

            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            // AJAX / API requests → return JSON
            var isAjax = context.Request.Headers["X-Requested-With"] == "XMLHttpRequest"
                      || context.Request.Headers["Accept"].ToString().Contains("application/json");

            if (isAjax)
            {
                context.Response.ContentType = "application/json";
                var message = _env.IsDevelopment()
                    ? $"{exception.Message}\n{exception.StackTrace}"
                    : "An unexpected error occurred. Please try again.";

                var json = JsonSerializer.Serialize(new { success = false, message });
                await context.Response.WriteAsync(json);
            }
            else
            {
                // Browser request → redirect to error page
                context.Response.Redirect("/Home/Error");
            }
        }
    }

    /// <summary>Extension method to register the middleware cleanly.</summary>
    public static class GlobalExceptionMiddlewareExtensions
    {
        public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder app)
            => app.UseMiddleware<GlobalExceptionMiddleware>();
    }
}
