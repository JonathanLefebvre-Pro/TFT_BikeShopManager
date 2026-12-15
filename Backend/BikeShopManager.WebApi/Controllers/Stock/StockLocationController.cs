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
    [Route("api/Stock/Location")]
    [ApiController]
    [TagGroup("Stock")]
    [Tags("Location")]
    public class StockLocationController
        : StockControllerBase<Location>,
            IControllerAddAsync<StockLocationAddDto, Location>,
            IControllerUpdateAsync<StockLocationUpdateDto, Location>
    {
        public StockLocationController(IDispatcher Dispatcher)
            : base(Dispatcher) { }

        [Route("AddAsync")]
        [HttpPost]
        [Authorize(Roles = ("Admin, Manager, Seller"))]
        public async Task<IActionResult> AddAsync(
            [FromBody] StockLocationAddDto dto,
            [FromServices] IValidator<StockLocationAddDto> validator,
            [FromServices] IEntityMapper<Location, StockLocationAddDto> addEntityMapper,
            CancellationToken cancellationToken
        )
        {
            return await AddAsyncCore<StockLocationAddDto>(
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
            [FromBody] StockLocationUpdateDto dto,
            [FromServices] IValidator<StockLocationUpdateDto> validator,
            [FromServices] IEntityMapper<Location, StockLocationUpdateDto> updateEntityMapper,
            CancellationToken cancellationToken
        )
        {
            return await UpdateAsyncCore<StockLocationUpdateDto>(
                id,
                dto,
                validator,
                updateEntityMapper,
                cancellationToken
            );
        }
    }
}
