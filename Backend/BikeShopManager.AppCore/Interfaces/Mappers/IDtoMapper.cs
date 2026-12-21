using BikeShopManager.AppCore.Interfaces.Dtos;
using BikeShopManager.Domain.Entities.Shared;

namespace BikeShopManager.AppCore.Interfaces.Mappers;

public interface IDtoMapper<TEntity, out TDto>
    where TEntity : Entity
    where TDto : IDto<TEntity>
{
    TDto ToDto(TEntity entity);
    IEnumerable<TDto> ToDtos(IEnumerable<TEntity> entities);
}
