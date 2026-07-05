using FluentValidation;
using LibraryManagement.Domain.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Api.Infrastructure;

public sealed class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (status, title, detail, errors) = exception switch
        {
            ValidationException validation => (
                StatusCodes.Status400BadRequest, "Validation failed",
                "One or more validation errors occurred.",
                validation.Errors.GroupBy(x => x.PropertyName)
                    .ToDictionary(x => x.Key, x => x.Select(e => e.ErrorMessage).ToArray())),
            NotFoundException => (
                StatusCodes.Status404NotFound, "Resource not found", exception.Message, null),
            ConflictException or DbUpdateConcurrencyException => (
                StatusCodes.Status409Conflict, "Conflict", exception.Message, null),
            BusinessRuleException => (
                StatusCodes.Status422UnprocessableEntity, "Business rule violation", exception.Message, null),
            DbUpdateException => (
                StatusCodes.Status409Conflict, "Database conflict",
                "The operation conflicts with existing or related data.", null),
            _ => (
                StatusCodes.Status500InternalServerError, "Unexpected error",
                "An unexpected error occurred.", null)
        };

        if (status == StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Unhandled exception");
        else
            logger.LogWarning(exception, "Request failed with status {StatusCode}", status);

        httpContext.Response.StatusCode = status;
        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };
        problem.Extensions["traceId"] = httpContext.TraceIdentifier;
        if (errors is not null) problem.Extensions["errors"] = errors;
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
            Exception = exception
        });
    }
}
