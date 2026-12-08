using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.AppCore.Interfaces.Commands;
using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.AppCore.Features.Commands.Stock;

public class DeleteStockCommandHandler<TEntity>(IStockRepository<TEntity> Repository)
    : ICommandHandlerAsync<DeleteStockCommand<TEntity>>
    where TEntity : StockEntityBase
{
    public async Task<Result> HandleAsync(
        DeleteStockCommand<TEntity> command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            bool exists = await Repository.ExistAsync(command.Id, cancellationToken);
            if (!exists)
                return StockError<TEntity>.NotFound;

            return await Repository.DeleteAsync(command.Id, cancellationToken)
                ? Result.Success()
                : Result.Failure(StockError<TEntity>.NotDeleted);
        }
        catch (Exception ex)
        {
            // Ex : FK violation when the row is still referenced (Brand used by an Article…).
            // Returned as a failed Result (rollback + 500 with a generic message, the exception
            // is logged by the dispatcher) instead of an unhandled exception.
            // TODO : check the references before deleting (see Todo.md, Stock deletion).
            return ex;
        }
    }
}
