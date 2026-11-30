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
        public async Task<IActionResult> AddAsync(
            [FromBody] StockImageAddDto dto,
            [FromServices] IValidator<IAddDto<Image>> validator,
            [FromServices] IEntityMapper<Image, IAddDto<Image>> addEntityMapper,
            CancellationToken cancellationToken
        )
        {
            return await AddAsyncCore(dto, validator, addEntityMapper, cancellationToken);
        }

        [Route("UpdateAsync")]
        [HttpPut]
        public async Task<IActionResult> UpdateAsync(
            int id,
            [FromBody] StockImageUpdateDto dto,
            [FromServices] IValidator<IUpdateDto<Image>> validator,
            [FromServices] IEntityMapper<Image, IUpdateDto<Image>> updateEntityMapper,
            CancellationToken cancellationToken
        )
        {
            return await UpdateAsyncCore(id, dto, validator, updateEntityMapper, cancellationToken);
        }
    }
}
