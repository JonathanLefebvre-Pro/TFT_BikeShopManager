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
    [Route("api/Stock/VatRate")]
    [ApiController]
    [TagGroup("Stock")]
    [Tags("VatRate")]
    public class StockVatRateController
        : StockControllerBase<VatRate>,
            IControllerAddAsync<StockVatRateAddDto>,
            IControllerUpdateAsync<StockVatRateUpdateDto>
    {
        private readonly IEntityMapper<VatRate, StockVatRateAddDto> _addEntityMapper;
        private readonly IEntityMapper<VatRate, StockVatRateUpdateDto> _updateEntityMapper;

        public StockVatRateController(
            IDispatcher Dispatcher,
            IEntityMapper<VatRate, StockVatRateAddDto> AddEntityMapper,
            IEntityMapper<VatRate, StockVatRateUpdateDto> UpdateEntityMapper,
            IDtoMapper<VatRate, IResponseDto<VatRate>> ResponseDtoMapper
        )
            : base(Dispatcher, ResponseDtoMapper)
        {
            _addEntityMapper = AddEntityMapper;
            _updateEntityMapper = UpdateEntityMapper;
        }

        [Route("AddAsync")]
        [HttpPost]
        public async Task<IActionResult> AddAsync([FromBody] StockVatRateAddDto dto)
        {
            VatRate vatRate = _addEntityMapper.ToEntity(dto);

            return await AddAsyncCore(vatRate);
        }

        [Route("UpdateAsync")]
        [HttpPut]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] StockVatRateUpdateDto dto)
        {
            VatRate vatRate = _updateEntityMapper.ToEntity(dto);

            return await UpdateAsyncCore(id, vatRate);
        }
    }
}
