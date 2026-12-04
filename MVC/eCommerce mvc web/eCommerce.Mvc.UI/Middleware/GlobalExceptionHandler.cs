using Microsoft.AspNetCore.Diagnostics;

namespace eCommerce.Mvc.UI.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        // 1. Always log the full error with a trace id the user can quote.
        _logger.LogError(exception, "Unhandled exception on {Method} {Path}. TraceId: {TraceId}",
            httpContext.Request.Method, httpContext.Request.Path, httpContext.TraceIdentifier);

        // 2. AJAX calls (like "Add to bag") need JSON, not an HTML page.
        var wantsJson =
            httpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest" ||
            httpContext.Request.Headers.Accept.ToString().Contains("application/json");

        if (!wantsJson) return false;   // false = let the /Home/Error page handle it

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await httpContext.Response.WriteAsJsonAsync(new
        {
            message = "Something went wrong. Please try again.",
            traceId = httpContext.TraceIdentifier
        }, cancellationToken);

        return true;                    // true = we handled it, stop here
    }
}