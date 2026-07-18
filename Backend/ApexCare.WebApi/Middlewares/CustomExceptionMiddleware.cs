using System.Net;
using System.Text.Json;
using ApexCare.Domain.Exceptions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace ApexCare.WebApi.Middlewares;

public class CustomExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<CustomExceptionMiddleware> _logger;

    public CustomExceptionMiddleware(RequestDelegate next, ILogger<CustomExceptionMiddleware> logger)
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
            _logger.LogError(ex, "An unhandled exception occurred during request execution.");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var code = HttpStatusCode.InternalServerError;
        var result = string.Empty;

        switch (exception)
        {
            case ValidationException validationException:
                code = HttpStatusCode.BadRequest;
                result = JsonSerializer.Serialize(new { Errors = validationException.Errors.Select(e => e.ErrorMessage) });
                break;

            case AppointmentConflictException appointmentConflictException:
                code = HttpStatusCode.Conflict;
                result = JsonSerializer.Serialize(new { Message = appointmentConflictException.Message });
                break;

            case DbUpdateConcurrencyException:
                // Map EF Core optimistic concurrency exception to HTTP 409 Conflict
                code = HttpStatusCode.Conflict;
                result = JsonSerializer.Serialize(new { Message = "Concurrency conflict occurred. The record was modified by another user. Please refresh and try again." });
                break;

            case DomainException domainException:
                code = HttpStatusCode.BadRequest;
                result = JsonSerializer.Serialize(new { Message = domainException.Message });
                break;

            case Exception:
                code = HttpStatusCode.InternalServerError;
                result = JsonSerializer.Serialize(new { Message = "An unexpected error occurred. Please contact system support.", Details = exception.Message });
                break;
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)code;

        if (string.IsNullOrEmpty(result))
        {
            result = JsonSerializer.Serialize(new { Message = exception.Message });
        }

        return context.Response.WriteAsync(result);
    }
}
