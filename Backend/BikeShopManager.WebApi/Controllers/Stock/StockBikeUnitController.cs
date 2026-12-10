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
        [Authorize(Roles = ("Admin, Manager, Seller"))]
        public async Task<IActionResult> AddAsync(
            [FromBody] StockBikeUnitAddDto dto,
            [FromServices] IValidator<StockBikeUnitAddDto> validator,
            [FromServices] IEntityMapper<BikeUnit, StockBikeUnitAddDto> addEntityMapper,
            CancellationToken cancellationToken
        )
        {
            return await AddAsyncCore<StockBikeUnitAddDto>(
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
            [FromBody] StockBikeUnitUpdateDto dto,
            [FromServices] IValidator<StockBikeUnitUpdateDto> validator,
            [FromServices] IEntityMapper<BikeUnit, StockBikeUnitUpdateDto> updateEntityMapper,
            CancellationToken cancellationToken
        )
        {
            return await UpdateAsyncCore<StockBikeUnitUpdateDto>(
                id,
                dto,
                validator,
                updateEntityMapper,
                cancellationToken
            );
        }
    }
}
