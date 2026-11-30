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
        [FromServices] IValidator<IAddDto<TEntity>> validator,
        [FromServices] IEntityMapper<TEntity, IAddDto<TEntity>> addEntityMapper,
        CancellationToken cancellationToken
    );
}
