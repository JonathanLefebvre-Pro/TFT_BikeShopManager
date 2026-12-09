using System.Text.Json;
using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.WebApi.Extensions.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace BikeShopManager.WebApi.Test;

public class GlobalExceptionHandlerTest
{
    private readonly GlobalExceptionHandler _handler = new(
        NullLogger<GlobalExceptionHandler>.Instance
    );

    private static DefaultHttpContext NewContext()
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        return context;
    }

    private static async Task<Error?> ReadErrorAsync(HttpContext context)
    {
        context.Response.Body.Position = 0;
        return await JsonSerializer.DeserializeAsync<Error>(
            context.Response.Body,
            JsonSerializerOptions.Web
        );
    }

    [Fact]
    public async Task TryHandleAsync_UnhandledException_ShouldReturn500WithGenericError()
    {
        var context = NewContext();

        bool handled = await _handler.TryHandleAsync(
            context,
            new InvalidOperationException("SELECT * FROM Stock.Secret"),
            CancellationToken.None
        );

        Assert.True(handled);
        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
        // Same { code, message } body as the other errors, without the exception details
        Assert.Equal(Error.Exception, await ReadErrorAsync(context));
    }

    [Fact]
    public async Task TryHandleAsync_RequestCancelledByClient_ShouldWriteNothing()
    {
        var context = NewContext();
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        context.RequestAborted = cts.Token;

        bool handled = await _handler.TryHandleAsync(
            context,
            new OperationCanceledException(cts.Token),
            CancellationToken.None
        );

        Assert.True(handled);
        Assert.Equal(0, context.Response.Body.Length);
    }
}
