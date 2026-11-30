using BikeShopManager.AppCore.Interfaces.Controllers;
using BikeShopManager.AppCore.Interfaces.Dispatcher;
using BikeShopManager.AppCore.Interfaces.Dtos;
using BikeShopManager.AppCore.Interfaces.Mappers;
using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Controllers.Stock.Abstraction;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.ScalarAttributes;
using FluentValidation;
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
        public async Task<IActionResult> AddAsync(
            [FromBody] StockVatRateAddDto dto,
            [FromServices] IValidator<IAddDto<VatRate>> validator,
            [FromServices] IEntityMapper<VatRate, IAddDto<VatRate>> addEntityMapper,
            CancellationToken cancellationToken
        )
        {
            return await AddAsyncCore(dto, validator, addEntityMapper, cancellationToken);
        }

        [Route("UpdateAsync")]
        [HttpPut]
        public async Task<IActionResult> UpdateAsync(
            int id,
            [FromBody] StockVatRateUpdateDto dto,
            [FromServices] IValidator<IUpdateDto<VatRate>> validator,
            [FromServices] IEntityMapper<VatRate, IUpdateDto<VatRate>> updateEntityMapper,
            CancellationToken cancellationToken
        )
        {
            return await UpdateAsyncCore(id, dto, validator, updateEntityMapper, cancellationToken);
        }
    }
}
