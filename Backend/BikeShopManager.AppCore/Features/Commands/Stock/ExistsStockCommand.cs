using BikeShopManager.AppCore.Interfaces.Commands;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.AppCore.Features.Commands.Stock;

public record ExistsStockCommand<TEntity>(TEntity Entity) : ICommandDefinition
    where TEntity : StockEntityBase;
