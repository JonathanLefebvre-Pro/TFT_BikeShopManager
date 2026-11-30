using BikeShopManager.AppCore.Interfaces.Dtos;
using BikeShopManager.AppCore.Interfaces.Mappers;
using BikeShopManager.Domain.Entities.Shared;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace BikeShopManager.AppCore.Interfaces.Controllers;

public interface IControllerUpdateAsync<TUpdateDto, TEntity>
    where TUpdateDto : IUpdateDto<TEntity>
    where TEntity : EntityBase
{
    Task<IActionResult> UpdateAsync(
        int id,
        [FromBody] TUpdateDto dto,
        [FromServices] IValidator<IUpdateDto<TEntity>> validator,
        [FromServices] IEntityMapper<TEntity, IUpdateDto<TEntity>> updateEntityMapper,
        CancellationToken cancellationToken
    );
}
