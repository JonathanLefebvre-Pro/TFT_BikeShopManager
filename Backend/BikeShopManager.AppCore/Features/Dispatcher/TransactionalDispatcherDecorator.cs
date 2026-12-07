using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.AppCore.Interfaces.Commands;
using BikeShopManager.AppCore.Interfaces.Connection;
using BikeShopManager.AppCore.Interfaces.Dispatcher;
using BikeShopManager.AppCore.Interfaces.Queries;

namespace BikeShopManager.AppCore.Features.Dispatcher;

/// <summary>
/// Runs the commands in a DB transaction (commit on success, rollback otherwise).
/// Queries are passed through without a transaction.
/// </summary>
public class TransactionalDispatcherDecorator(IDispatcher InnerDispatcher, IDbSession DbSession)
    : IDispatcher
{
    public Result SendCommand<TCommand>(TCommand command)
        where TCommand : ICommandDefinition
    {
        return DbSession.ExecuteInTransaction(
            () => InnerDispatcher.SendCommand(command),
            result => result.IsSuccess
        );
    }

    public Result<TResult> SendCommand<TCommand, TResult>(TCommand command)
        where TCommand : ICommandDefinition<TResult>
    {
        return DbSession.ExecuteInTransaction(
            () => InnerDispatcher.SendCommand<TCommand, TResult>(command),
            result => result.IsSuccess
        );
    }

    public Task<Result> SendCommandAsync<TCommand>(
        TCommand command,
        CancellationToken cancellationToken
    )
        where TCommand : ICommandDefinition
    {
        return DbSession.ExecuteInTransactionAsync(
            () => InnerDispatcher.SendCommandAsync(command, cancellationToken),
            result => result.IsSuccess
        );
    }

    public Task<Result<TResult>> SendCommandAsync<TCommand, TResult>(
        TCommand command,
        CancellationToken cancellationToken
    )
        where TCommand : ICommandDefinition<TResult>
    {
        return DbSession.ExecuteInTransactionAsync(
            () => InnerDispatcher.SendCommandAsync<TCommand, TResult>(command, cancellationToken),
            result => result.IsSuccess
        );
    }

    public Result<TResult> SendQuery<TQuery, TResult>(TQuery query)
        where TQuery : IQueryDefinition<TResult>
    {
        return InnerDispatcher.SendQuery<TQuery, TResult>(query);
    }

    public Task<Result<TResult>> SendQueryAsync<TQuery, TResult>(
        TQuery query,
        CancellationToken cancellationToken
    )
        where TQuery : IQueryDefinition<TResult>
    {
        return InnerDispatcher.SendQueryAsync<TQuery, TResult>(query, cancellationToken);
    }
}
