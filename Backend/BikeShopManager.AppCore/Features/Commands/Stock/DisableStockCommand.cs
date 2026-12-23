using BikeShopManager.AppCore.Interfaces.Commands;
using BikeShopManager.Domain.Entities.Shared;
using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.Domain.Interfaces;

namespace BikeShopManager.AppCore.Features.Commands.Stock;

public record DisableStockCommand<TEntity>(int Id) : ICommandDefinition
    where TEntity : StockEntityBase, IActivable;
