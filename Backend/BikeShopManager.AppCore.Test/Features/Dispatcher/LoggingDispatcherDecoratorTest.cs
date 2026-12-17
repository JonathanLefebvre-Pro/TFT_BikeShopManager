using BikeShopManager.AppCore.Features.Dispatcher;
using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.AppCore.Interfaces.Commands;
using BikeShopManager.AppCore.Interfaces.Queries;
using BikeShopManager.Domain.Entities.Stock;
using Microsoft.Extensions.Logging;

namespace BikeShopManager.AppCore.Test;

public class LoggingDispatcherDecoratorTest
{
    private record TestCommand : ICommandDefinition;

    private record TestCommandOfT : ICommandDefinition<int>;

    private record TestQuery : IQueryDefinition<int>;

    private static readonly InvalidOperationException SqlException = new(
        "The DELETE statement conflicted with the REFERENCE constraint"
    );

    private readonly RecordingLogger<LoggingDispatcherDecorator> _logger = new();

    /// <summary>
    /// Creates the decorator around a fake dispatcher that returns the given results.
    /// </summary>
    private LoggingDispatcherDecorator NewDecorator(Result result, Result<int> resultOfT) =>
        new(new FakeDispatcher(result, resultOfT), _logger);

    /// <summary>
    /// Calls the 6 methods of the decorator and returns their results, in the IDispatcher order.
    /// </summary>
    private static async Task<object[]> SendAllAsync(LoggingDispatcherDecorator decorator) =>
        [
            decorator.SendCommand(new TestCommand()),
            decorator.SendCommand<TestCommandOfT, int>(new TestCommandOfT()),
            await decorator.SendCommandAsync(new TestCommand(), CancellationToken.None),
            await decorator.SendCommandAsync<TestCommandOfT, int>(
                new TestCommandOfT(),
                CancellationToken.None
            ),
            decorator.SendQuery<TestQuery, int>(new TestQuery()),
            await decorator.SendQueryAsync<TestQuery, int>(new TestQuery(), CancellationToken.None),
        ];

    /// <summary>
    /// Checks that a failure carrying an exception is logged as an error with the request name, and returned
    /// unchanged by all six methods.
    /// </summary>
    [Fact]
    public async Task Send_FailureWithException_ShouldLogErrorAndReturnResultUnchanged()
    {
        Result result = SqlException;
        Result<int> resultOfT = SqlException;

        object[] returned = await SendAllAsync(NewDecorator(result, resultOfT));

        Assert.Same(result, returned[0]);
        Assert.Same(resultOfT, returned[1]);
        Assert.Same(result, returned[2]);
        Assert.Same(resultOfT, returned[3]);
        Assert.Same(resultOfT, returned[4]);
        Assert.Same(resultOfT, returned[5]);

        // One error per call, with the exception (stack trace) and the request name
        Assert.Equal(6, _logger.Entries.Count);
        Assert.All(
            _logger.Entries,
            e =>
            {
                Assert.Equal(LogLevel.Error, e.Level);
                Assert.Same(SqlException, e.Exception);
            }
        );
        Assert.Equal(
            [
                nameof(TestCommand),
                nameof(TestCommandOfT),
                nameof(TestCommand),
                nameof(TestCommandOfT),
                nameof(TestQuery),
                nameof(TestQuery),
            ],
            _logger.Entries.Select(e => e.Message.Split(' ')[0])
        );
    }

    /// <summary>
    /// Checks that a failure without an exception (a business error) is returned unchanged and not logged.
    /// </summary>
    [Fact]
    public async Task Send_FailureWithoutException_ShouldNotLog()
    {
        Result result = StockError<Brand>.NotFound;
        Result<int> resultOfT = StockError<Brand>.NotFound;

        object[] returned = await SendAllAsync(NewDecorator(result, resultOfT));

        Assert.Same(result, returned[0]);
        Assert.Same(resultOfT, returned[1]);
        Assert.Empty(_logger.Entries);
    }

    /// <summary>
    /// Checks that a success is returned unchanged and not logged.
    /// </summary>
    [Fact]
    public async Task Send_Success_ShouldNotLog()
    {
        Result result = Result.Success();
        Result<int> resultOfT = Result<int>.Success(42);

        object[] returned = await SendAllAsync(NewDecorator(result, resultOfT));

        Assert.Same(result, returned[0]);
        Assert.Same(resultOfT, returned[1]);
        Assert.Empty(_logger.Entries);
    }
}
