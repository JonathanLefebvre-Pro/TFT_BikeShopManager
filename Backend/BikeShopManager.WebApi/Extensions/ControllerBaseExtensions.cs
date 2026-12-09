using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.AppCore.Features.Results;
using Microsoft.AspNetCore.Mvc;

namespace BikeShopManager.WebApi.Extensions.Controller;

public static class ControllerBaseExtensions
{
    public static IActionResult FromResult(this ControllerBase controller, Result result)
    {
        if (result.IsSuccess)
            return controller.NoContent();

        return controller.FromError(result.Error);
    }

    public static IActionResult FromResult<TResult>(
        this ControllerBase controller,
        Result<TResult> result
    )
    {
        if (result.IsSuccess)
            return controller.Ok(result.Data);

        return controller.FromError(result.Error);
    }

    /// <summary>
    /// Failed result : the Error (code + message) is the body, the status code depends on the error kind.
    /// </summary>
    public static IActionResult FromError(this ControllerBase controller, Error error) =>
        new ObjectResult(error) { StatusCode = error.ToStatusCode() };

    /// <summary>
    /// Status code from the error code "&lt;Catalog&gt;Error.&lt;Kind&gt;" (ex : "StockBrandError.AlreadyExists").
    /// A new error kind falls back to 500 : add it here (StatusCodeTest checks every catalog).
    /// </summary>
    public static int ToStatusCode(this Error error)
    {
        if (error.Code.StartsWith("AuthError.", StringComparison.Ordinal))
            return StatusCodes.Status401Unauthorized;

        string kind = error.Code[(error.Code.LastIndexOf('.') + 1)..];

        return kind switch
        {
            "NotFound" or "TableIsEmpty" => StatusCodes.Status404NotFound,
            "AlreadyExists" or "InUse" => StatusCodes.Status409Conflict,
            // Entity validators (DB checks : unknown id, wrong category domain, cycle…)
            "ValidationError" => StatusCodes.Status422UnprocessableEntity,
            // Wrong current password when changing it
            "InvalidPassword" => StatusCodes.Status400BadRequest,
            // Exception, NotInserted, NotUpdated, NotDeleted, NotEnabled, NotDisabled, Null, None :
            // the request was valid but the server could not complete it
            _ => StatusCodes.Status500InternalServerError,
        };
    }

    public static void SetRefreshTokenCookie(
        this ControllerBase controller,
        string refreshToken,
        DateTime expireAt
    )
    {
        controller.Response.Cookies.Append(
            "refreshToken",
            refreshToken,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = expireAt,
                Path = "/api/Auth",
            }
        );
    }

    public static void DeleteRefreshToken(this ControllerBase controller)
    {
        controller.Response.Cookies.Delete(
            "refreshToken",
            new CookieOptions
            {
                Path = "/api/Auth",
                Secure = true,
                SameSite = SameSiteMode.Strict,
            }
        );
    }
}
