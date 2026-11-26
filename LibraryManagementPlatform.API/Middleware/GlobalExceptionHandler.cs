using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementPlatform.API.Middleware;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger = logger;

    public async ValueTask<bool> TryHandleAsync(
            HttpContext context,
            Exception e,
            CancellationToken ct
        )
    {
        _logger.LogError(e, "An unhandled exception has occured.");
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        
        await context.Response.WriteAsJsonAsync(
                new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "An unhandled exception has occured.",
                    Detail = "An unhandled exception has occured. Please try again later."
                }, ct);
        return true;
    }
}