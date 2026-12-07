using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.AppCore.Interfaces.Commands;
using BikeShopManager.AppCore.Interfaces.Dispatcher;
using BikeShopManager.AppCore.Interfaces.Queries;
using Microsoft.Extensions.Logging;

namespace BikeShopManager.AppCore.Features.Dispatcher;

/// <summary>
/// Logs the exceptions caught by the handlers (Result.Exception) : the client only receives a
/// generic Error.Exception message. The result is returned unchanged.
/// Registered outside TransactionalDispatcherDecorator, so the log is written once the
/// transaction is over (rollback included). Exceptions thrown by the commit / rollback are not
/// caught here : they reach GlobalExceptionHandler, which logs them.
/// </summary>
public class LoggingDispatcherDecorator(
    IDispatcher InnerDispatcher,
    ILogger<LoggingDispatcherDecorator> Logger
) : IDispatcher
{
    public Result SendCommand<TCommand>(TCommand command)
        where TCommand : ICommandDefinition
    {
        Result result = InnerDispatcher.SendCommand(command);
        LogException<TCommand>(result.Exception);
        return result;
    }

    public Result<TResult> SendCommand<TCommand, TResult>(TCommand command)
        where TCommand : ICommandDefinition<TResult>
    {
        Result<TResult> result = InnerDispatcher.SendCommand<TCommand, TResult>(command);
        LogException<TCommand>(result.Exception);
        return result;
    }

    public async Task<Result> SendCommandAsync<TCommand>(
        TCommand command,
        CancellationToken cancellationToken
    )
        where TCommand : ICommandDefinition
    {
        Result result = await InnerDispatcher.SendCommandAsync(command, cancellationToken);
        LogException<TCommand>(result.Exception);
        return result;
    }

    public async Task<Result<TResult>> SendCommandAsync<TCommand, TResult>(
        TCommand command,
        CancellationToken cancellationToken
    )
        where TCommand : ICommandDefinition<TResult>
    {
        Result<TResult> result = await InnerDispatcher.SendCommandAsync<TCommand, TResult>(
            command,
            cancellationToken
        );
        LogException<TCommand>(result.Exception);
        return result;
    }

    public Result<TResult> SendQuery<TQuery, TResult>(TQuery query)
        where TQuery : IQueryDefinition<TResult>
    {
        Result<TResult> result = InnerDispatcher.SendQuery<TQuery, TResult>(query);
        LogException<TQuery>(result.Exception);
        return result;
    }

    public async Task<Result<TResult>> SendQueryAsync<TQuery, TResult>(
        TQuery query,
        CancellationToken cancellationToken
    )
        where TQuery : IQueryDefinition<TResult>
    {
        Result<TResult> result = await InnerDispatcher.SendQueryAsync<TQuery, TResult>(
            query,
            cancellationToken
        );
        LogException<TQuery>(result.Exception);
        return result;
    }

    private void LogException<TRequest>(Exception? exception)
    {
        if (exception is not null)
            Logger.LogError(
                exception,
                "{Request} failed with an exception.",
                typeof(TRequest).Name
            );
    }
}
