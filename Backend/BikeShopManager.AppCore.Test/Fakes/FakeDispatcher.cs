using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.AppCore.Interfaces.Commands;
using BikeShopManager.AppCore.Interfaces.Dispatcher;
using BikeShopManager.AppCore.Interfaces.Queries;

namespace BikeShopManager.AppCore.Test;

/// <summary>
/// IDispatcher that returns the configured results, to test the decorators.
/// The Result&lt;TResult&gt; is stored as object : cast to the type asked by the caller.
/// </summary>
public class FakeDispatcher(Result result, object resultOfT) : IDispatcher
{
    public Result SendCommand<TCommand>(TCommand command)
        where TCommand : ICommandDefinition => result;

    public Result<TResult> SendCommand<TCommand, TResult>(TCommand command)
        where TCommand : ICommandDefinition<TResult> => (Result<TResult>)resultOfT;

    public Task<Result> SendCommandAsync<TCommand>(
        TCommand command,
        CancellationToken cancellationToken
    )
        where TCommand : ICommandDefinition => Task.FromResult(result);

    public Task<Result<TResult>> SendCommandAsync<TCommand, TResult>(
        TCommand command,
        CancellationToken cancellationToken
    )
        where TCommand : ICommandDefinition<TResult> =>
        Task.FromResult((Result<TResult>)resultOfT);

    public Result<TResult> SendQuery<TQuery, TResult>(TQuery query)
        where TQuery : IQueryDefinition<TResult> => (Result<TResult>)resultOfT;

    public Task<Result<TResult>> SendQueryAsync<TQuery, TResult>(
        TQuery query,
        CancellationToken cancellationToken
    )
        where TQuery : IQueryDefinition<TResult> => Task.FromResult((Result<TResult>)resultOfT);
}
