using BikeShopManager.AppCore.Interfaces.Commands;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.AppCore.Features.Commands.Stock;

public record UpdateStockCommand<TEntity>(int Id, TEntity Entity) : ICommandDefinition
    where TEntity : StockEntityBase;
