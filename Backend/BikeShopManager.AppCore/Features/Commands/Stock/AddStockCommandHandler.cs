using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.AppCore.Interfaces.Commands;
using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities.Stock;
using FluentValidation;

namespace BikeShopManager.AppCore.Features.Commands.Stock;

public class AddStockCommandHandler<TEntity>(
    IStockRepository<TEntity> Repository,
    IValidator<TEntity>? EntityValidator
) : ICommandHandlerAsync<AddStockCommand<TEntity>, int>
    where TEntity : StockEntityBase
{
    public async Task<Result<int>> HandleAsync(
        AddStockCommand<TEntity> command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            //Check existance by unique fields
            bool exist = await Repository.ExistAsync(command.Entity);
            if (exist)
                return StockError<TEntity>.AlreadyExists;

            //Validate entity dependency id's
            if (EntityValidator is not null)
            {
                FluentValidation.Results.ValidationResult validationResult =
                    await EntityValidator.ValidateAsync(command.Entity, cancellationToken);
                if (!validationResult.IsValid)
                    return StockError<TEntity>.FromValidation(validationResult.ToDictionary());
            }

            //Send data
            int newArticleId = await Repository.AddAsync(command.Entity);
            return (newArticleId is not 0) ? newArticleId : StockError<TEntity>.NotInserted;
        }
        catch (Exception ex)
        {
            return ex;
        }
    }
}
