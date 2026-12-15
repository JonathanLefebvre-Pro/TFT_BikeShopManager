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
    [Route("api/Stock/Category")]
    [ApiController]
    [TagGroup("Stock")]
    [Tags("Category")]
    public class StockCategoryController
        : StockControllerBase<Category>,
            IControllerAddAsync<StockCategoryAddDto, Category>,
            IControllerUpdateAsync<StockCategoryUpdateDto, Category>
    {
        public StockCategoryController(IDispatcher Dispatcher)
            : base(Dispatcher) { }

        [Route("AddAsync")]
        [HttpPost]
        [Authorize(Roles = ("Admin, Manager, Seller"))]
        public async Task<IActionResult> AddAsync(
            [FromBody] StockCategoryAddDto dto,
            [FromServices] IValidator<StockCategoryAddDto> validator,
            [FromServices] IEntityMapper<Category, StockCategoryAddDto> addEntityMapper,
            CancellationToken cancellationToken
        )
        {
            return await AddAsyncCore<StockCategoryAddDto>(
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
            [FromBody] StockCategoryUpdateDto dto,
            [FromServices] IValidator<StockCategoryUpdateDto> validator,
            [FromServices] IEntityMapper<Category, StockCategoryUpdateDto> updateEntityMapper,
            CancellationToken cancellationToken
        )
        {
            return await UpdateAsyncCore<StockCategoryUpdateDto>(
                id,
                dto,
                validator,
                updateEntityMapper,
                cancellationToken
            );
        }
    }
}
