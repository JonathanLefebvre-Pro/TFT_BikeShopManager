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

    /// <summary>
    /// Creates a <see cref="DefaultHttpContext"/> whose response body is a <see cref="MemoryStream"/>,
    /// so the content written by the handler can be read back.
    /// </summary>
    private static DefaultHttpContext NewContext()
    {
        var context = new DefaultHttpContext();     //1. Empty HTTP context
        context.Response.Body = new MemoryStream(); //2. Replace response stream
        return context;                             //3. Return the stream
    }

    /// <summary>
    /// Rewinds the response stream and deserializes the JSON written to it into an <see cref="Error"/>,
    /// using the web (camelCase) serializer options.
    /// </summary>
    private static async Task<Error?> ReadErrorAsync(HttpContext context)
    {
        context.Response.Body.Position = 0;
        return await JsonSerializer.DeserializeAsync<Error>(
            context.Response.Body,
            JsonSerializerOptions.Web
        );
    }

    /// <summary>
    /// Checks that an unhandled exception returns a 500 with the generic <see cref="Error.Exception"/> body,
    /// without leaking the internal message (here a SQL query) to the client.
    /// </summary>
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

    /// <summary>
    /// Checks that when the client aborts the request, the <see cref="OperationCanceledException"/> is handled
    /// but nothing is written to the response.
    /// </summary>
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
