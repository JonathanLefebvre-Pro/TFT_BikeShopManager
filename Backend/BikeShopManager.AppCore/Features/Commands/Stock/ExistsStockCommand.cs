using BikeShopManager.AppCore.Interfaces.Commands;
using BikeShopManager.Domain.Entities.Stock;

namespace BikeShopManager.AppCore.Features.Commands.Stock;

public record ExistsStockCommand<TEntity>(TEntity entity) : ICommandDefinition
    where TEntity : StockEntityBase;
