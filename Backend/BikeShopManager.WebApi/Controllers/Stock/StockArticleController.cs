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
    [Route("api/Stock/Article")]
    [ApiController]
    [TagGroup("Stock")]
    [Tags("Article")]
    public class StockArticleController
        : StockActivableControllerBase<Article>,
            IControllerAddAsync<StockArticleAddDto, Article>,
            IControllerUpdateAsync<StockArticleUpdateDto, Article>
    {
        public StockArticleController(IDispatcher Dispatcher)
            : base(Dispatcher) { }

        [Route("AddAsync")]
        [HttpPost]
        [Authorize(Roles = ("Admin, Manager, Seller"))]
        public async Task<IActionResult> AddAsync(
            [FromBody] StockArticleAddDto dto,
            [FromServices] IValidator<StockArticleAddDto> validator,
            [FromServices] IEntityMapper<Article, StockArticleAddDto> addEntityMapper,
            CancellationToken cancellationToken
        )
        {
            return await AddAsyncCore<StockArticleAddDto>(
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
            [FromBody] StockArticleUpdateDto dto,
            [FromServices] IValidator<StockArticleUpdateDto> validator,
            [FromServices] IEntityMapper<Article, StockArticleUpdateDto> updateEntityMapper,
            CancellationToken cancellationToken
        )
        {
            return await UpdateAsyncCore(id, dto, validator, updateEntityMapper, cancellationToken);
        }
    }
}
