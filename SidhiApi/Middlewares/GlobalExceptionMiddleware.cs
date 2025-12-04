using System.Net;
using System.Text.Json;

namespace SidhiApi.Middlewares
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;
        private readonly IWebHostEnvironment _env;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger, IWebHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception caught by middleware");

                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError; //Status code 500
                context.Response.ContentType = "application/json"; //Actual Error response in JSON format

                object response;

                if (_env.IsDevelopment())
                {
                    // Show full details in development
                    response = new
                    {
                        message = ex.Message,
                        stackTrace = ex.StackTrace,
                        innerException = ex.InnerException?.Message
                    };
                }
                else
                {
                    // Generic message in production
                    response = new { message = "An unexpected error occurred." };
                }

                var result = JsonSerializer.Serialize(response);
                await context.Response.WriteAsync(result);
            }
        }
    }
}
