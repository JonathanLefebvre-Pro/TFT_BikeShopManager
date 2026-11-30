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
    [Route("api/Stock/BikeModel")]
    [ApiController]
    [TagGroup("Stock")]
    [Tags("BikeModel")]
    public class StockBikeModelController
        : StockActivableControllerBase<BikeModel>,
            IControllerAddAsync<StockBikeModelAddDto, BikeModel>,
            IControllerUpdateAsync<StockBikeModelUpdateDto, BikeModel>
    {
        public StockBikeModelController(IDispatcher Dispatcher)
            : base(Dispatcher) { }

        [Route("AddAsync")]
        [HttpPost]
        public async Task<IActionResult> AddAsync(
            [FromBody] StockBikeModelAddDto dto,
            [FromServices] IValidator<IAddDto<BikeModel>> validator,
            [FromServices] IEntityMapper<BikeModel, IAddDto<BikeModel>> addEntityMapper,
            CancellationToken cancellationToken
        )
        {
            return await AddAsyncCore(dto, validator, addEntityMapper, cancellationToken);
        }

        [Route("UpdateAsync")]
        [HttpPut]
        public async Task<IActionResult> UpdateAsync(
            int id,
            [FromBody] StockBikeModelUpdateDto dto,
            [FromServices] IValidator<IUpdateDto<BikeModel>> validator,
            [FromServices] IEntityMapper<BikeModel, IUpdateDto<BikeModel>> updateEntityMapper,
            CancellationToken cancellationToken
        )
        {
            return await UpdateAsyncCore(id, dto, validator, updateEntityMapper, cancellationToken);
        }
    }
}
