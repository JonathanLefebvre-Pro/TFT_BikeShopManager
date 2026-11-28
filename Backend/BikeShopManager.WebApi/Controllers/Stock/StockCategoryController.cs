using BikeShopManager.AppCore.Interfaces.Controllers;
using BikeShopManager.AppCore.Interfaces.Dispatcher;
using BikeShopManager.AppCore.Interfaces.Dtos;
using BikeShopManager.AppCore.Interfaces.Mappers;
using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Controllers.Stock.Abstraction;
using BikeShopManager.WebApi.Dtos.Stock;
using BikeShopManager.WebApi.ScalarAttributes;
using Microsoft.AspNetCore.Mvc;

namespace BikeShopManager.WebApi.Controllers.Stock
{
    [Route("api/Stock/Category")]
    [ApiController]
    [TagGroup("Stock")]
    [Tags("Category")]
    public class StockCategoryController
        : StockControllerBase<Category>,
            IControllerAddAsync<StockCategoryAddDto>,
            IControllerUpdateAsync<StockCategoryUpdateDto>
    {
        private readonly IEntityMapper<Category, StockCategoryAddDto> _addEntityMapper;
        private readonly IEntityMapper<Category, StockCategoryUpdateDto> _updateEntityMapper;

        public StockCategoryController(
            IDispatcher Dispatcher,
            IEntityMapper<Category, StockCategoryAddDto> AddEntityMapper,
            IEntityMapper<Category, StockCategoryUpdateDto> UpdateEntityMapper,
            IDtoMapper<Category, IResponseDto<Category>> ResponseDtoMapper
        )
            : base(Dispatcher, ResponseDtoMapper)
        {
            _addEntityMapper = AddEntityMapper;
            _updateEntityMapper = UpdateEntityMapper;
        }

        [Route("AddAsync")]
        [HttpPost]
        public async Task<IActionResult> AddAsync([FromBody] StockCategoryAddDto dto)
        {
            Category category = _addEntityMapper.ToEntity(dto);

            return await AddAsyncCore(category);
        }

        [Route("UpdateAsync")]
        [HttpPut]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] StockCategoryUpdateDto dto)
        {
            Category category = _updateEntityMapper.ToEntity(dto);

            return await UpdateAsyncCore(id, category);
        }
    }
}
