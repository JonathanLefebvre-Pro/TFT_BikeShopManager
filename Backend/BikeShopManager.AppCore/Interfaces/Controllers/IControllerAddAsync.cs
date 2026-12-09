using BikeShopManager.AppCore.Interfaces.Dtos;
using BikeShopManager.AppCore.Interfaces.Mappers;
using BikeShopManager.Domain.Entities.Shared;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace BikeShopManager.AppCore.Interfaces.Controllers;

public interface IControllerAddAsync<TAddDto, TEntity>
    where TAddDto : IAddDto<TEntity>
    where TEntity : EntityBase
{
    Task<IActionResult> AddAsync(
        [FromBody] TAddDto dto,
        [FromServices] IValidator<TAddDto> validator,
        [FromServices] IEntityMapper<TEntity, TAddDto> addEntityMapper,
        CancellationToken cancellationToken
    );
}
