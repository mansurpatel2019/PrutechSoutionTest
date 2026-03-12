using DemoAPI.DTOs;
using System.Net;
using System.Reflection.Metadata;
using System.Text.Json;

namespace DemoAPI.Middlewares
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next,ILogger<GlobalExceptionMiddleware> logger)
        {
            _next=next;
            _logger=logger;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                await HandleExceptionAsync(context, ex);
            }
        }
        private static async Task HandleExceptionAsync(HttpContext context, Exception ex) 
        { 
        context.Response.ContentType = "application/json";
            var StatusCode = ex switch
            {
                KeyNotFoundException => HttpStatusCode.NotFound,
                UnauthorizedAccessException => HttpStatusCode.Unauthorized,
                ArgumentException => HttpStatusCode.BadRequest,
                _ => HttpStatusCode.InternalServerError
            };
            context.Response.StatusCode = (int)StatusCode;
            var Response = new ErrorResponseDTO
            {
                StatusCode = context.Response.StatusCode,
                Message = ex.Message,
                Details = context.RequestServices
                        .GetRequiredService<IWebHostEnvironment>()
                        .IsDevelopment() ? ex.StackTrace : null
            };
            await context.Response.WriteAsync(JsonSerializer.Serialize(Response));
        }

    }
}
