using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.AppCore.Interfaces.Commands;
using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities.Shared;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.AppCore.Features.Commands.Stock;

public class EnableStockCommandHandler<TEntity>(
    IStockActivableRepository<TEntity> Repository,
    IStockRepository<TEntity> StockRepository
) : ICommandHandlerAsync<EnableStockCommand<TEntity>>
    where TEntity : StockEntityBase, IActivable
{
    public async Task<Result> HandleAsync(
        EnableStockCommand<TEntity> command,
        CancellationToken cancellationToken
    )
    {
        //Check existance by id
        //Without this check an unknown id ends as NotEnabled (500) instead of NotFound (404)
        if (!await StockRepository.ExistAsync(command.Id, cancellationToken))
            return StockError<TEntity>.NotFound;

        return await Repository.Enable(command.Id, cancellationToken)
            ? Result.Success()
            : Result.Failure(StockError<TEntity>.NotEnabled);
    }
}
