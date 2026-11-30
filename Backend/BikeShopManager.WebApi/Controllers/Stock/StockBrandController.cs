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
    [Route("api/Stock/Brand")]
    [ApiController]
    [TagGroup("Stock")]
    [Tags("Brand")]
    public class StockBrandController
        : StockControllerBase<Brand>,
            IControllerAddAsync<StockBrandAddDto, Brand>,
            IControllerUpdateAsync<StockBrandUpdateDto, Brand>
    {
        public StockBrandController(IDispatcher Dispatcher)
            : base(Dispatcher) { }

        [Route("AddAsync")]
        [HttpPost]
        public async Task<IActionResult> AddAsync(
            [FromBody] StockBrandAddDto dto,
            [FromServices] IValidator<IAddDto<Brand>> validator,
            [FromServices] IEntityMapper<Brand, IAddDto<Brand>> addEntityMapper,
            CancellationToken cancellationToken
        )
        {
            return await AddAsyncCore(dto, validator, addEntityMapper, cancellationToken);
        }

        [Route("UpdateAsync")]
        [HttpPut]
        public async Task<IActionResult> UpdateAsync(
            int id,
            [FromBody] StockBrandUpdateDto dto,
            [FromServices] IValidator<IUpdateDto<Brand>> validator,
            [FromServices] IEntityMapper<Brand, IUpdateDto<Brand>> updateEntityMapper,
            CancellationToken cancellationToken
        )
        {
            return await UpdateAsyncCore(id, dto, validator, updateEntityMapper, cancellationToken);
        }
    }
}
