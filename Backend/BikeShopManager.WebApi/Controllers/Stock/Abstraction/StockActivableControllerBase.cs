using BikeShopManager.AppCore.Features.Commands.Stock;
using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.AppCore.Interfaces.Dispatcher;
using BikeShopManager.AppCore.Interfaces.Dtos;
using BikeShopManager.AppCore.Interfaces.Mappers;
using BikeShopManager.Domain.Entities.Shared;
using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Extensions.Controller;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BikeShopManager.WebApi.Controllers.Stock.Abstraction
{
    [ApiController]
    public abstract class StockActivableControllerBase<TEntity> : StockControllerBase<TEntity>
        where TEntity : StockEntityBase, IActivable
    {
        private IDispatcher _dispatcher;

        public StockActivableControllerBase(IDispatcher Dispatcher)
            : base(Dispatcher)
        {
            this._dispatcher = Dispatcher;
        }

        [Route("EnableAsync/{id}")]
        [HttpPatch]
        [Authorize(Roles = ("Admin, Manager, Seller"))]
        public virtual async Task<IActionResult> EnableAsync(
            int id,
            CancellationToken cancellationToken
        )
        {
            Result result = await _dispatcher.SendCommandAsync<EnableStockCommand<TEntity>>(
                new EnableStockCommand<TEntity>(id),
                cancellationToken
            );

            return this.FromResult(result);
        }

        [Route("DisableAsync/{id}")]
        [HttpPatch]
        [Authorize(Roles = ("Admin, Manager, Seller"))]
        public virtual async Task<IActionResult> DisableAsync(
            int id,
            CancellationToken cancellationToken
        )
        {
            Result result = await _dispatcher.SendCommandAsync<DisableStockCommand<TEntity>>(
                new DisableStockCommand<TEntity>(id),
                cancellationToken
            );

            return this.FromResult(result);
        }
    }
}
