using BikeShopManager.AppCore.Features.Errors;
using Microsoft.AspNetCore.Diagnostics;

namespace BikeShopManager.WebApi.Extensions.Exceptions;

/// <summary>
/// Last safety net for the exceptions not caught by a handler : logs the details and returns
/// a 500 with the same body as the other errors ({ code, message }), with a generic message.
/// </summary>
public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> Logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken
    )
    {
        // The client closed the request : nothing to answer, not a server error
        if (
            exception is OperationCanceledException
            && httpContext.RequestAborted.IsCancellationRequested
        )
        {
            Logger.LogInformation(
                "Request cancelled by the client : {Method} {Path}.",
                httpContext.Request.Method,
                httpContext.Request.Path
            );
            return true;
        }

        Logger.LogError(
            exception,
            "Unhandled exception : {Method} {Path}.",
            httpContext.Request.Method,
            httpContext.Request.Path
        );

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await httpContext.Response.WriteAsJsonAsync(Error.Exception, cancellationToken);
        return true;
    }
}
