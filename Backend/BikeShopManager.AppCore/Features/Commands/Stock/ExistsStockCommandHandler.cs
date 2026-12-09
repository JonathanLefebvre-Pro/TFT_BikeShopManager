using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.AppCore.Interfaces.Commands;
using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.AppCore.Features.Commands.Stock;

public class ExistsStockCommandHandler<TEntity>(IStockRepository<TEntity> repository)
    : ICommandHandlerAsync<ExistsStockCommand<TEntity>>
    where TEntity : StockEntityBase
{
    public async Task<Result> HandleAsync(
        ExistsStockCommand<TEntity> command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            bool exists = await repository.ExistAsync(command.Entity, cancellationToken);
            return exists ? Result.Success() : Result.Failure(StockError<TEntity>.NotFound);
        }
        catch (Exception ex)
        {
            return ex;
        }
    }
}
