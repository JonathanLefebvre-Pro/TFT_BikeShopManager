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
    [Route("api/Stock/Image")]
    [ApiController]
    [TagGroup("Stock")]
    [Tags("Image")]
    public class StockImageController
        : StockControllerBase<Image>,
            IControllerAddAsync<StockImageAddDto>,
            IControllerUpdateAsync<StockImageUpdateDto>
    {
        private readonly IEntityMapper<Image, StockImageAddDto> _addEntityMapper;
        private readonly IEntityMapper<Image, StockImageUpdateDto> _updateEntityMapper;

        public StockImageController(
            IDispatcher Dispatcher,
            IEntityMapper<Image, StockImageAddDto> AddEntityMapper,
            IEntityMapper<Image, StockImageUpdateDto> UpdateEntityMapper,
            IDtoMapper<Image, IResponseDto<Image>> ResponseDtoMapper
        )
            : base(Dispatcher, ResponseDtoMapper)
        {
            _addEntityMapper = AddEntityMapper;
            _updateEntityMapper = UpdateEntityMapper;
        }

        [Route("AddAsync")]
        [HttpPost]
        public async Task<IActionResult> AddAsync([FromBody] StockImageAddDto dto)
        {
            Image image = _addEntityMapper.ToEntity(dto);

            return await AddAsyncCore(image);
        }

        [Route("UpdateAsync")]
        [HttpPut]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] StockImageUpdateDto dto)
        {
            Image image = _updateEntityMapper.ToEntity(dto);

            return await UpdateAsyncCore(id, image);
        }
    }
}
