using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.AppCore.Interfaces.Commands;
using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities.Stock;
using FluentValidation;
using FluentValidation.Results;

namespace BikeShopManager.AppCore.Features.Commands.Stock;

public class UpdateStockCommandHandler<TEntity>(
    IStockRepository<TEntity> Repository,
    IValidator<TEntity> EntityValidator
) : ICommandHandlerAsync<UpdateStockCommand<TEntity>>
    where TEntity : StockEntityBase
{
    public async Task<Result> HandleAsync(
        UpdateStockCommand<TEntity> command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            //Check existance by id first
            bool exist = await Repository.ExistAsync(command.Id, cancellationToken);
            if (!exist)
                return StockError<TEntity>.NotFound;

            //Check existance by unique fields
            bool existAndDif = await Repository.ExistAndDifAsync(
                command.Id,
                command.Entity,
                cancellationToken
            );
            if (existAndDif)
                return StockError<TEntity>.AlreadyExists;

            //Validate entity dependency id's
            ValidationContext<TEntity> context = new ValidationContext<TEntity>(command.Entity);
            context.RootContextData["Id"] = command.Id;

            ValidationResult validationResult = await EntityValidator.ValidateAsync(
                context,
                cancellationToken
            );
            if (!validationResult.IsValid)
                return StockError<TEntity>.FromValidation(validationResult.ToDictionary());

            return await Repository.UpdateAsync(command.Id, command.Entity, cancellationToken)
                ? Result.Success()
                : Result.Failure(StockError<TEntity>.NotUpdated);
        }
        catch (Exception ex)
        {
            return ex;
        }
    }
}
