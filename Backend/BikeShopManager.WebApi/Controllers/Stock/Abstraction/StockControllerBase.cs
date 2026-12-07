using BikeShopManager.AppCore.Features.Commands.Stock;
using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.AppCore.Features.Queries.Stock;
using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.AppCore.Interfaces.Dispatcher;
using BikeShopManager.AppCore.Interfaces.Dtos;
using BikeShopManager.AppCore.Interfaces.Mappers;
using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Extensions.Controller;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace BikeShopManager.WebApi.Controllers.Stock.Abstraction
{
    [ApiController]
    public abstract class StockControllerBase<TEntity> : ControllerBase
        where TEntity : StockEntityBase
    {
        private readonly IDispatcher _dispatcher;

        public StockControllerBase(IDispatcher Dispatcher)
        {
            _dispatcher = Dispatcher;
        }

        [Route("GetAsync")]
        [HttpGet]
        //[Authorize(Roles = ("Admin, Manager, Seller, Mechanic"))]
        public virtual async Task<IActionResult> GetAsync(
            [FromServices] IDtoMapper<TEntity, IResponseDto<TEntity>> ResponseDtoMapper,
            CancellationToken cancellationToken
        )
        {
            Result<IEnumerable<TEntity>> result = await _dispatcher.SendQueryAsync<
                GetStockQuery<TEntity>,
                IEnumerable<TEntity>
            >(new GetStockQuery<TEntity>(), cancellationToken);

            if (result.IsSuccess)
            {
                IEnumerable<IResponseDto<TEntity>> dtos = ResponseDtoMapper.ToDtos(result.Data);
                return this.Ok(dtos);
            }

            return this.FromError(result.Error);
        }

        [Route("GetByIdAsync/{id}")]
        [HttpGet]
        public virtual async Task<IActionResult> GetByIdAsync(
            int id,
            [FromServices] IDtoMapper<TEntity, IResponseDto<TEntity>> ResponseDtoMapper,
            CancellationToken cancellationToken
        )
        {
            Result<TEntity> result = await _dispatcher.SendQueryAsync<
                GetStockByIdQuery<TEntity>,
                TEntity
            >(new GetStockByIdQuery<TEntity>(id), cancellationToken);

            if (result.IsSuccess)
            {
                IResponseDto<TEntity> dto = ResponseDtoMapper.ToDto(result.Data);
                return this.Ok(dto);
            }

            return this.FromError(result.Error);
        }

        [Route("GetByNameAsync/{name}")]
        [HttpGet]
        public virtual async Task<IActionResult> GetByNameAsync(
            string name,
            [FromServices] IDtoMapper<TEntity, IResponseDto<TEntity>> ResponseDtoMapper,
            CancellationToken cancellationToken
        )
        {
            // Returns a list : the name is not unique for every entity
            Result<IEnumerable<TEntity>> result = await _dispatcher.SendQueryAsync<
                GetStockByNameQuery<TEntity>,
                IEnumerable<TEntity>
            >(new GetStockByNameQuery<TEntity>(name), cancellationToken);

            if (result.IsSuccess)
            {
                IEnumerable<IResponseDto<TEntity>> dtos = ResponseDtoMapper.ToDtos(result.Data);
                return this.Ok(dtos);
            }

            return this.FromError(result.Error);
        }

        [Route("DeleteAsync/{id}")]
        [HttpDelete]
        public virtual async Task<IActionResult> DeleteAsync(
            int id,
            CancellationToken cancellationToken
        )
        {
            Result<TEntity> existing = await _dispatcher.SendQueryAsync<
                GetStockByIdQuery<TEntity>,
                TEntity
            >(new GetStockByIdQuery<TEntity>(id), cancellationToken);

            if (!existing.IsSuccess)
                return this.FromError(existing.Error);

            Result result = await _dispatcher.SendCommandAsync<DeleteStockCommand<TEntity>>(
                new DeleteStockCommand<TEntity>(id),
                cancellationToken
            );

            return this.FromResult(result);
        }

        protected async Task<IActionResult> AddAsyncCore<TAddDto>(
            TAddDto dto,
            IValidator<TAddDto> validator,
            IEntityMapper<TEntity, TAddDto> AddEntityMapper,
            CancellationToken cancellationToken
        )
            where TAddDto : IAddDto<TEntity>
        {
            //Validation
            FluentValidation.Results.ValidationResult validationResult =
                await validator.ValidateAsync(dto, cancellationToken);
            if (!validationResult.IsValid)
                return this.ValidationProblem(
                    new ValidationProblemDetails(validationResult.ToDictionary())
                );

            //Convert dto to entity
            TEntity entity = AddEntityMapper.ToEntity(dto);

            //Execute command
            Result<int> result = await _dispatcher.SendCommandAsync<AddStockCommand<TEntity>, int>(
                new AddStockCommand<TEntity>(entity),
                cancellationToken
            );

            //Parse result from add command
            return this.FromResult(result);
        }

        protected async Task<IActionResult> UpdateAsyncCore<TUpdateDto>(
            int id,
            TUpdateDto dto,
            IValidator<TUpdateDto> validator,
            IEntityMapper<TEntity, TUpdateDto> UpdateEntityMapper,
            CancellationToken cancellationToken
        )
            where TUpdateDto : IUpdateDto<TEntity>
        {
            //Validation
            FluentValidation.Results.ValidationResult validationResult =
                await validator.ValidateAsync(dto, cancellationToken);
            if (!validationResult.IsValid)
                return this.ValidationProblem(
                    new ValidationProblemDetails(validationResult.ToDictionary())
                );

            //Convert dto to entity
            TEntity entity = UpdateEntityMapper.ToEntity(dto);

            //Execute command
            Result result = await _dispatcher.SendCommandAsync<UpdateStockCommand<TEntity>>(
                new UpdateStockCommand<TEntity>(id, entity),
                cancellationToken
            );

            //Parse result from update command
            return this.FromResult(result);
        }
    }
}
