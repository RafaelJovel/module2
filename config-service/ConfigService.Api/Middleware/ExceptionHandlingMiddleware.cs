using System.Net;
using System.Text.Json;
using ConfigService.Api.Models;
using FluentValidation;

namespace ConfigService.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
            _logger.LogError(ex, "An unhandled exception occurred");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        
        var response = exception switch
        {
            ValidationException validationEx => CreateValidationErrorResponse(context, validationEx),
            InvalidOperationException invalidOpEx => CreateBadRequestResponse(context, invalidOpEx),
            _ => CreateInternalErrorResponse(context, exception)
        };

        var jsonResponse = JsonSerializer.Serialize(response);
        return context.Response.WriteAsync(jsonResponse);
    }

    private static ApiResponse<object> CreateValidationErrorResponse(HttpContext context, ValidationException exception)
    {
        context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
        
        var errors = exception.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(
                g => g.Key,
                g => g.Select(e => e.ErrorMessage).ToArray()
            );

        return ApiResponse<object>.ErrorResponse("Validation failed", errors);
    }

    private static ApiResponse<object> CreateBadRequestResponse(HttpContext context, InvalidOperationException exception)
    {
        context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
        return ApiResponse<object>.ErrorResponse(exception.Message);
    }

    private static ApiResponse<object> CreateInternalErrorResponse(HttpContext context, Exception exception)
    {
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        
        // In production, you might want to hide the actual error message
        var message = context.RequestServices.GetService<IHostEnvironment>()?.IsDevelopment() == true
            ? exception.Message
            : "An internal server error occurred";
            
        return ApiResponse<object>.ErrorResponse(message);
    }
}
