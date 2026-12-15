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
    [Route("api/Stock/Image")]
    [ApiController]
    [TagGroup("Stock")]
    [Tags("Image")]
    public class StockImageController
        : StockControllerBase<Image>,
            IControllerAddAsync<StockImageAddDto, Image>,
            IControllerUpdateAsync<StockImageUpdateDto, Image>
    {
        public StockImageController(IDispatcher Dispatcher)
            : base(Dispatcher) { }

        [Route("AddAsync")]
        [HttpPost]
        [Authorize(Roles = ("Admin, Manager, Seller"))]
        public async Task<IActionResult> AddAsync(
            [FromBody] StockImageAddDto dto,
            [FromServices] IValidator<StockImageAddDto> validator,
            [FromServices] IEntityMapper<Image, StockImageAddDto> addEntityMapper,
            CancellationToken cancellationToken
        )
        {
            return await AddAsyncCore<StockImageAddDto>(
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
            [FromBody] StockImageUpdateDto dto,
            [FromServices] IValidator<StockImageUpdateDto> validator,
            [FromServices] IEntityMapper<Image, StockImageUpdateDto> updateEntityMapper,
            CancellationToken cancellationToken
        )
        {
            return await UpdateAsyncCore<StockImageUpdateDto>(
                id,
                dto,
                validator,
                updateEntityMapper,
                cancellationToken
            );
        }
    }
}
