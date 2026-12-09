using BikeShopManager.AppCore.Features.Queries.Roles;
using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.AppCore.Interfaces.Dispatcher;
using BikeShopManager.Domain.Entities;
using BikeShopManager.WebApi.Dtos;
using BikeShopManager.WebApi.Extensions.Controller;
using BikeShopManager.WebApi.Mappers;
using BikeShopManager.WebApi.ScalarAttributes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BikeShopManager.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [TagGroup("Roles")]
    [Authorize]
    public class RoleController(IDispatcher Dispatcher) : ControllerBase
    {
        [Route("GetAsync")]
        [HttpGet]
        [Authorize(Roles = ("Admin, Manager, Seller, Mechanic"))]
        public async Task<IActionResult> GetAsync(CancellationToken cancellationToken)
        {
            Result<IEnumerable<Role>> result = await Dispatcher.SendQueryAsync<
                GetRolesQuery,
                IEnumerable<Role>
            >(new GetRolesQuery(), cancellationToken);

            if (result.IsSuccess)
            {
                List<RoleResponseDto> dtos = new List<RoleResponseDto>();
                foreach (Role role in result.Data)
                    dtos.Add(role.ToRoleResponseDto());

                return this.Ok(dtos);
            }

            return this.FromError(result.Error);
        }

        [Route("GetByIdAsync/{id}")]
        [HttpGet]
        [Authorize(Roles = ("Admin, Manager, Seller, Mechanic"))]
        public async Task<IActionResult> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            Result<Role> result = await Dispatcher.SendQueryAsync<GetRoleByIdQuery, Role>(
                new GetRoleByIdQuery(id),
                cancellationToken
            );

            if (result.IsSuccess)
                return this.Ok(result.Data.ToRoleResponseDto());

            return this.FromError(result.Error);
        }

        [Route("GetByEmployeeIdAsync/{id}")]
        [Authorize(Roles = ("Admin, Manager"))]
        [HttpGet]
        public async Task<IActionResult> GetByEmployeeIdAsync(
            int id,
            CancellationToken cancellationToken
        )
        {
            Result<Role> result = await Dispatcher.SendQueryAsync<GetRoleByEmployeeIdQuery, Role>(
                new GetRoleByEmployeeIdQuery(id),
                cancellationToken
            );

            if (result.IsSuccess)
                return this.Ok(result.Data.ToRoleResponseDto());

            return this.FromError(result.Error);
        }
    }
}
