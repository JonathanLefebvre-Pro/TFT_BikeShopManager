using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.AppCore.Interfaces.Commands;
using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities.Shared;
using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.Domain.Interfaces;

namespace BikeShopManager.AppCore.Features.Commands.Stock;

public class DisableStockCommandHandler<TEntity>(
    IStockActivableRepository<TEntity> Repository,
    IStockRepository<TEntity> StockRepository
) : ICommandHandlerAsync<DisableStockCommand<TEntity>>
    where TEntity : StockEntityBase, IActivable
{
    public async Task<Result> HandleAsync(
        DisableStockCommand<TEntity> command,
        CancellationToken cancellationToken
    )
    {
        //Check existance by id
        //Without this check an unknown id ends as NotDisabled (500) instead of NotFound (404)
        if (!await StockRepository.ExistAsync(command.Id, cancellationToken))
            return StockError<TEntity>.NotFound;

        return await Repository.Disable(command.Id, cancellationToken)
            ? Result.Success()
            : Result.Failure(StockError<TEntity>.NotDisabled);
    }
}
