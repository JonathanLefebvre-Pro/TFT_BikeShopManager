using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.AppCore.Interfaces.Commands;
using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.AppCore.Features.Commands.Stock;

public class UpdateStockCommandHandler<TEntity>(IStockRepository<TEntity> Repository)
    : ICommandHandlerAsync<UpdateStockCommand<TEntity>>
    where TEntity : StockEntityBase
{
    public async Task<Result> HandleAsync(UpdateStockCommand<TEntity> command)
    {
        try
        {
            //Check existance by id first
            TEntity? entity = await Repository.GetAsync(command.Id);
            if (entity is null)
                return StockError<TEntity>.NotFound;

            //Check existance by unique fields
            bool exist = await Repository.ExistsAsync(command.Entity);
            if (exist)
                return StockError<TEntity>.AlreadyExists;

            return await Repository.UpdateAsync(command.Id, command.Entity)
                ? Result.Success()
                : Result.Failure(StockError<TEntity>.NotUpdated);
        }
        catch (Exception ex)
        {
            return ex;
        }
    }
}
