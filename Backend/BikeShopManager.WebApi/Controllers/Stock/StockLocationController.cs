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
    [Route("api/Stock/Location")]
    [ApiController]
    [TagGroup("Stock")]
    [Tags("Location")]
    public class StockLocationController
        : StockControllerBase<Location>,
            IControllerAddAsync<StockLocationAddDto>,
            IControllerUpdateAsync<StockLocationUpdateDto>
    {
        private readonly IEntityMapper<Location, StockLocationAddDto> _addEntityMapper;
        private readonly IEntityMapper<Location, StockLocationUpdateDto> _updateEntityMapper;

        public StockLocationController(
            IDispatcher Dispatcher,
            IEntityMapper<Location, StockLocationAddDto> AddEntityMapper,
            IEntityMapper<Location, StockLocationUpdateDto> UpdateEntityMapper,
            IDtoMapper<Location, IResponseDto<Location>> ResponseDtoMapper
        )
            : base(Dispatcher, ResponseDtoMapper)
        {
            _addEntityMapper = AddEntityMapper;
            _updateEntityMapper = UpdateEntityMapper;
        }

        [Route("AddAsync")]
        [HttpPost]
        public async Task<IActionResult> AddAsync([FromBody] StockLocationAddDto dto)
        {
            Location location = _addEntityMapper.ToEntity(dto);

            return await AddAsyncCore(location);
        }

        [Route("UpdateAsync")]
        [HttpPut]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] StockLocationUpdateDto dto)
        {
            Location location = _updateEntityMapper.ToEntity(dto);

            return await UpdateAsyncCore(id, location);
        }
    }
}
