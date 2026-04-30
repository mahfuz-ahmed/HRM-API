
using HRM.Application.Common.Exceptions;
using FluentValidation;
using System.Net;
using System.Text.Json;

namespace HRM.API.Common.Middleware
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
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception");

                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            var response = context.Response;

            var errorResponse = new ErrorResponse
            {
                TraceId = context.TraceIdentifier,
                Message = "Something went wrong"
            };

            switch (exception)
            {
                case NotFoundException:
                    response.StatusCode = (int)HttpStatusCode.NotFound;
                    errorResponse.Message = exception.Message;
                    errorResponse.ErrorCode = "NOT_FOUND";
                    break;

                case UnauthorizedAccessException:
                case UnauthorizedException:
                    response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    errorResponse.Message = "Unauthorized";
                    errorResponse.ErrorCode = "UNAUTHORIZED";
                    break;

                case AlreadyExist:
                    response.StatusCode = (int)HttpStatusCode.Conflict;
                    errorResponse.Message = exception.Message;
                    errorResponse.ErrorCode = "ALREADY_EXISTS";
                    break;

                case AppException:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    errorResponse.Message = exception.Message;
                    errorResponse.ErrorCode = "BAD_REQUEST";
                    break;

                case ValidationException validationException:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    errorResponse.Message = "Validation failed";
                    errorResponse.ErrorCode = "VALIDATION_ERROR";
                    errorResponse.Errors = validationException.Errors
                        .GroupBy(x => x.PropertyName)
                        .ToDictionary(
                            g => g.Key,
                            g => g.Select(x => x.ErrorMessage).ToArray()
                        );
                    break;

                default:
                    response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    errorResponse.Message = "Internal server error";
                    errorResponse.ErrorCode = "SERVER_ERROR";
                    break;
            }

            var json = JsonSerializer.Serialize(errorResponse);
            return context.Response.WriteAsync(json);
        }

        private class ErrorResponse
        {
            public string Message { get; set; } = default!;
            public string? ErrorCode { get; set; }
            public string? TraceId { get; set; }
            public Dictionary<string, string[]>? Errors { get; set; }
        }
    }
}

