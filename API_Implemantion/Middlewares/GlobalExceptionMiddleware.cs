using API_Implemantion.Exceptions;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Text.Json;

namespace API_Implemantion.Middlewares
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }


        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);

                if (context.Response.StatusCode == (int)HttpStatusCode.Unauthorized)
                {
                    await WriteErrorResponseAsync(context, HttpStatusCode.Unauthorized,
                        "Access denied, Please log in first");
                }
                else if (context.Response.StatusCode == (int)HttpStatusCode.Forbidden)
                {
                    await WriteErrorResponseAsync(context, HttpStatusCode.Forbidden,
                        "You’re not allowed to do this action");
                }
                else if (context.Response.StatusCode == (int)HttpStatusCode.NotFound)
                {
                    await WriteErrorResponseAsync(context, HttpStatusCode.NotFound,
                        "The requested resource was not found");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception occurred");
                await HandleExceptionAsync(context, ex);
            }
        }


        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            int statusCode;
            string message;

            switch (exception)
            {
                case BadRequestException:
                    statusCode = StatusCodes.Status400BadRequest;
                    message = exception.Message;
                    break;

                case NotFoundException:
                    statusCode = StatusCodes.Status404NotFound;
                    message = exception.Message;
                    break;

                case UnauthorizedException:
                    statusCode = StatusCodes.Status401Unauthorized;
                    message = exception.Message;
                    break;

                case ValidationException:
                    statusCode = StatusCodes.Status400BadRequest;
                    message = "Some fields are missing or invalid, Please check your input";
                    break;

                default:
                    statusCode = StatusCodes.Status500InternalServerError;
                    message = "Oops! Something went wrong, Try again later";
                    break;
            }

            return WriteErrorResponseAsync(context, (HttpStatusCode)statusCode, message);
        }


        private static Task WriteErrorResponseAsync(HttpContext context, HttpStatusCode statusCode, string message)
        {
            if (context.Response.HasStarted)
                return Task.CompletedTask;

            var result = JsonSerializer.Serialize(new
            {
                status = (int)statusCode,
                message
            });

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            return context.Response.WriteAsync(result);
        }
    }
}