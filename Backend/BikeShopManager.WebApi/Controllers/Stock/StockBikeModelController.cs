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
    [Route("api/Stock/BikeModel")]
    [ApiController]
    [TagGroup("Stock")]
    [Tags("BikeModel")]
    public class StockBikeModelController
        : StockActivableControllerBase<BikeModel>,
            IControllerAddAsync<StockBikeModelAddDto>,
            IControllerUpdateAsync<StockBikeModelUpdateDto>
    {
        private readonly IEntityMapper<BikeModel, StockBikeModelAddDto> _addEntityMapper;
        private readonly IEntityMapper<BikeModel, StockBikeModelUpdateDto> _updateEntityMapper;

        public StockBikeModelController(
            IDispatcher Dispatcher,
            IEntityMapper<BikeModel, StockBikeModelAddDto> AddEntityMapper,
            IEntityMapper<BikeModel, StockBikeModelUpdateDto> UpdateEntityMapper,
            IDtoMapper<BikeModel, IResponseDto<BikeModel>> ResponseDtoMapper
        )
            : base(Dispatcher, ResponseDtoMapper)
        {
            _addEntityMapper = AddEntityMapper;
            _updateEntityMapper = UpdateEntityMapper;
        }

        [Route("AddAsync")]
        [HttpPost]
        public async Task<IActionResult> AddAsync([FromBody] StockBikeModelAddDto dto)
        {
            BikeModel bikeModel = _addEntityMapper.ToEntity(dto);

            return await AddAsyncCore(bikeModel);
        }

        [Route("UpdateAsync")]
        [HttpPut]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] StockBikeModelUpdateDto dto)
        {
            BikeModel bikeModel = _updateEntityMapper.ToEntity(dto);

            return await UpdateAsyncCore(id, bikeModel);
        }
    }
}
