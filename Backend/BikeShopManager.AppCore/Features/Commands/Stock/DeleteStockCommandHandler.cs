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

            //Check references
            IReadOnlyDictionary<string, int> references = await Repository.GetReferencesAsync(
                command.Id,
                cancellationToken
            );

            //If references dictionnary is not empty => Avoid deleting something that is still referencing other stuffs
            if (references.Count > 0)
                return StockError<TEntity>.InUse(references);

            return await Repository.DeleteAsync(command.Id, cancellationToken)
                ? Result.Success()
                : Result.Failure(StockError<TEntity>.NotDeleted);
        }
        catch (Exception ex)
        {
            // Safety net : the references are checked above, but a row can still be added between
            // the check and the DELETE (FK violation), or the database can fail. Returned as a failed
            // Result (rollback + 500 with a generic message, the exception is logged by the dispatcher).
            return ex;
        }
    }
}
