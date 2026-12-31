using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Day3Api.Infrastructure;

public class ApiException(int status, string detail) : Exception(detail)
{
    public int Status { get; } = status;
}

public class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger, IProblemDetailsService problems) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        var status = exception switch
        {
            ApiException e => e.Status,
            DbUpdateConcurrencyException => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };
        var detail = exception switch
        {
            ApiException e => e.Message,
            DbUpdateConcurrencyException => "The data changed. Reload the current version and try again.",
            _ => "An unexpected server error occurred."
        };
        if (status == 500) logger.LogError(exception, "Request failed");
        context.Response.StatusCode = status;
        var body = new ProblemDetails { Status = status, Title = status switch
        {
            400 => "Invalid request", 401 => "Unauthorized", 404 => "Not found",
            409 => "Conflict", _ => "Server error"
        }, Detail = detail, Instance = context.Request.Path };
        if (!await problems.TryWriteAsync(new ProblemDetailsContext { HttpContext = context, ProblemDetails = body }))
            await context.Response.WriteAsJsonAsync(body, cancellationToken);
        return true;
    }
}
