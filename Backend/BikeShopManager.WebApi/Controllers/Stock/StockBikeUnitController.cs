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
    [Route("api/Stock/BikeUnit")]
    [ApiController]
    [TagGroup("Stock")]
    [Tags("BikeUnit")]
    public class StockBikeUnitController
        : StockControllerBase<BikeUnit>,
            IControllerAddAsync<StockBikeUnitAddDto, BikeUnit>,
            IControllerUpdateAsync<StockBikeUnitUpdateDto, BikeUnit>
    {
        public StockBikeUnitController(IDispatcher Dispatcher)
            : base(Dispatcher) { }

        [Route("AddAsync")]
        [HttpPost]
        public async Task<IActionResult> AddAsync(
            [FromBody] StockBikeUnitAddDto dto,
            [FromServices] IValidator<IAddDto<BikeUnit>> validator,
            [FromServices] IEntityMapper<BikeUnit, IAddDto<BikeUnit>> addEntityMapper,
            CancellationToken cancellationToken
        )
        {
            return await AddAsyncCore(dto, validator, addEntityMapper, cancellationToken);
        }

        [Route("UpdateAsync")]
        [HttpPut]
        public async Task<IActionResult> UpdateAsync(
            int id,
            [FromBody] StockBikeUnitUpdateDto dto,
            [FromServices] IValidator<IUpdateDto<BikeUnit>> validator,
            [FromServices] IEntityMapper<BikeUnit, IUpdateDto<BikeUnit>> updateEntityMapper,
            CancellationToken cancellationToken
        )
        {
            return await UpdateAsyncCore(id, dto, validator, updateEntityMapper, cancellationToken);
        }
    }
}
