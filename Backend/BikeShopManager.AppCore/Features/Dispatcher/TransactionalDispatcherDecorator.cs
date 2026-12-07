using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.AppCore.Interfaces.Commands;
using BikeShopManager.AppCore.Interfaces.Connection;
using BikeShopManager.AppCore.Interfaces.Dispatcher;
using BikeShopManager.AppCore.Interfaces.Queries;
using Microsoft.Extensions.Logging;

namespace BikeShopManager.AppCore.Features.Dispatcher;

/// <summary>
/// Runs the commands in a DB transaction (commit on success, rollback otherwise) and logs the
/// exceptions caught by the handlers : the client only receives a generic Error.Exception message.
/// </summary>
public class TransactionalDispatcherDecorator(
    IDispatcher InnerDispatcher,
    IDbSession DbSession,
    ILogger<TransactionalDispatcherDecorator> Logger
) : IDispatcher
{
    public Result SendCommand<TCommand>(TCommand command)
        where TCommand : ICommandDefinition
    {
        Result result = DbSession.ExecuteInTransaction(
            () => InnerDispatcher.SendCommand(command),
            r => r.IsSuccess
        );
        LogException<TCommand>(result.Exception);
        return result;
    }

    public Result<TResult> SendCommand<TCommand, TResult>(TCommand command)
        where TCommand : ICommandDefinition<TResult>
    {
        Result<TResult> result = DbSession.ExecuteInTransaction(
            () => InnerDispatcher.SendCommand<TCommand, TResult>(command),
            r => r.IsSuccess
        );
        LogException<TCommand>(result.Exception);
        return result;
    }

    public async Task<Result> SendCommandAsync<TCommand>(
        TCommand command,
        CancellationToken cancellationToken
    )
        where TCommand : ICommandDefinition
    {
        Result result = await DbSession.ExecuteInTransactionAsync(
            () => InnerDispatcher.SendCommandAsync(command, cancellationToken),
            r => r.IsSuccess
        );
        LogException<TCommand>(result.Exception);
        return result;
    }

    public async Task<Result<TResult>> SendCommandAsync<TCommand, TResult>(
        TCommand command,
        CancellationToken cancellationToken
    )
        where TCommand : ICommandDefinition<TResult>
    {
        Result<TResult> result = await DbSession.ExecuteInTransactionAsync(
            () => InnerDispatcher.SendCommandAsync<TCommand, TResult>(command, cancellationToken),
            r => r.IsSuccess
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
