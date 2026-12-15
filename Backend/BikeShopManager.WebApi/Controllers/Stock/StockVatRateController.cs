using BikeShopManager.AppCore.Interfaces.Controllers;
using BikeShopManager.AppCore.Interfaces.Dispatcher;
using BikeShopManager.AppCore.Interfaces.Mappers;
using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Controllers.Stock.Abstraction;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.ScalarAttributes;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BikeShopManager.WebApi.Controllers.Stock
{
    [Route("api/Stock/VatRate")]
    [ApiController]
    [TagGroup("Stock")]
    [Tags("VatRate")]
    public class StockVatRateController
        : StockControllerBase<VatRate>,
            IControllerAddAsync<StockVatRateAddDto, VatRate>,
            IControllerUpdateAsync<StockVatRateUpdateDto, VatRate>
    {
        public StockVatRateController(IDispatcher Dispatcher)
            : base(Dispatcher) { }

        [Route("AddAsync")]
        [HttpPost]
        [Authorize(Roles = ("Admin, Manager, Seller"))]
        public async Task<IActionResult> AddAsync(
            [FromBody] StockVatRateAddDto dto,
            [FromServices] IValidator<StockVatRateAddDto> validator,
            [FromServices] IEntityMapper<VatRate, StockVatRateAddDto> addEntityMapper,
            CancellationToken cancellationToken
        )
        {
            return await AddAsyncCore<StockVatRateAddDto>(
                dto,
                validator,
                addEntityMapper,
                cancellationToken
            );
        }

        [Route("UpdateAsync/{id}")]
        [HttpPut]
        [Authorize(Roles = ("Admin, Manager, Seller"))]
        public async Task<IActionResult> UpdateAsync(
            int id,
            [FromBody] StockVatRateUpdateDto dto,
            [FromServices] IValidator<StockVatRateUpdateDto> validator,
            [FromServices] IEntityMapper<VatRate, StockVatRateUpdateDto> updateEntityMapper,
            CancellationToken cancellationToken
        )
        {
            return await UpdateAsyncCore<StockVatRateUpdateDto>(
                id,
                dto,
                validator,
                updateEntityMapper,
                cancellationToken
            );
        }
    }
}
