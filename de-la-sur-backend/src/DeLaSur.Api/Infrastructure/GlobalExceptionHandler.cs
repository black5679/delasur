using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Api.Infrastructure;

internal sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Unhandled exception occurred");

        bool isConcurrencyConflict = exception is DbUpdateConcurrencyException;
        var problemDetails = new ProblemDetails
        {
            Status = isConcurrencyConflict
                ? StatusCodes.Status409Conflict
                : StatusCodes.Status500InternalServerError,
            Type = isConcurrencyConflict
                ? "https://datatracker.ietf.org/doc/html/rfc9110#section-15.5.10"
                : "https://datatracker.ietf.org/doc/html/rfc7231#section-6.6.1",
            Title = isConcurrencyConflict ? "Concurrency conflict" : "Server failure"
        };

        httpContext.Response.StatusCode = problemDetails.Status.Value;

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }
}
