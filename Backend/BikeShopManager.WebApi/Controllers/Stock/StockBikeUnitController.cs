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
    [Route("api/Stock/BikeUnit")]
    [ApiController]
    [TagGroup("Stock")]
    [Tags("BikeUnit")]
    public class StockBikeUnitController
        : StockControllerBase<BikeUnit>,
            IControllerAddAsync<StockBikeUnitAddDto>,
            IControllerUpdateAsync<StockBikeUnitUpdateDto>
    {
        private readonly IEntityMapper<BikeUnit, StockBikeUnitAddDto> _addEntityMapper;
        private readonly IEntityMapper<BikeUnit, StockBikeUnitUpdateDto> _updateEntityMapper;

        public StockBikeUnitController(
            IDispatcher Dispatcher,
            IEntityMapper<BikeUnit, StockBikeUnitAddDto> AddEntityMapper,
            IEntityMapper<BikeUnit, StockBikeUnitUpdateDto> UpdateEntityMapper,
            IDtoMapper<BikeUnit, IResponseDto<BikeUnit>> ResponseDtoMapper
        )
            : base(Dispatcher, ResponseDtoMapper)
        {
            _addEntityMapper = AddEntityMapper;
            _updateEntityMapper = UpdateEntityMapper;
        }

        [Route("AddAsync")]
        [HttpPost]
        public async Task<IActionResult> AddAsync([FromBody] StockBikeUnitAddDto dto)
        {
            BikeUnit bikeUnit = _addEntityMapper.ToEntity(dto);

            return await AddAsyncCore(bikeUnit);
        }

        [Route("UpdateAsync")]
        [HttpPut]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] StockBikeUnitUpdateDto dto)
        {
            BikeUnit bikeUnit = _updateEntityMapper.ToEntity(dto);

            return await UpdateAsyncCore(id, bikeUnit);
        }
    }
}
