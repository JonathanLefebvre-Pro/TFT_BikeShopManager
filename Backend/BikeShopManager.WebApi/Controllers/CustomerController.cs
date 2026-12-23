using BikeShopManager.AppCore.Features.Commands.Customers;
using BikeShopManager.AppCore.Features.Queries.Customers;
using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.AppCore.Interfaces.Dispatcher;
using BikeShopManager.Domain.Entities;
using BikeShopManager.Domain.ValueObjects.Shared;
using BikeShopManager.WebApi.Dtos;
using BikeShopManager.WebApi.Extensions.Controller;
using BikeShopManager.WebApi.Mappers;
using BikeShopManager.WebApi.ScalarAttributes;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BikeShopManager.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [TagGroup("Customers")]
    [Authorize]
    public class CustomerController(IDispatcher Dispatcher) : ControllerBase
    {
        [Route("GetAsync")]
        [HttpGet]
        [Authorize(Roles = ("Admin, Manager, Seller, Mechanic"))]
        public async Task<IActionResult> GetAsync(
            [FromQuery] string? keywords,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default
        )
        {
            Result<PageResponse<Customer>> result = await Dispatcher.SendQueryAsync<
                GetCustomersQuery,
                PageResponse<Customer>
            >(new GetCustomersQuery(pageNumber, pageSize, keywords), cancellationToken);

            if (result.IsSuccess)
            {
                PageResponseDto<CustomerResponseDto> responseDto =
                    new PageResponseDto<CustomerResponseDto>()
                    {
                        Data = result.Data.Data.ToCustomerResponseDtos(),
                        PageSize = result.Data.PageSize,
                        PageNumber = result.Data.PageNumber,
                        TotalRecords = result.Data.TotalRecords,
                        TotalPages = result.Data.TotalPages,
                    };

                return this.Ok(responseDto);
            }

            return this.FromError(result.Error);
        }

        [Route("GetCountAsync")]
        [HttpGet]
        [Authorize(Roles = ("Admin, Manager, Seller, Mechanic"))]
        public async Task<IActionResult> GetCountAsync(CancellationToken cancellationToken)
        {
            Result<int> result = await Dispatcher.SendQueryAsync<GetCustomersCountQuery, int>(
                new GetCustomersCountQuery(),
                cancellationToken
            );

            return this.FromResult(result);
        }

        [Route("GetAsync/{id}")]
        [HttpGet]
        [Authorize(Roles = ("Admin, Manager, Seller, Mechanic"))]
        public async Task<IActionResult> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            Result<Customer> result = await Dispatcher.SendQueryAsync<
                GetCustomerByIdQuery,
                Customer
            >(new GetCustomerByIdQuery(id), cancellationToken);

            //Convert data to dto
            if (result.IsSuccess)
                return this.Ok(result.Data.ToCustomerResponseDto());

            return this.FromError(result.Error);
        }

        [Route("UpdateAsync/{id}")]
        [HttpPut]
        [Authorize(Roles = ("Admin, Manager, Seller"))]
        public async Task<IActionResult> UpdateAsync(
            int id,
            [FromBody] CustomerUpdateDto dto,
            [FromServices] IValidator<CustomerUpdateDto> validator,
            CancellationToken cancellationToken
        )
        {
            FluentValidation.Results.ValidationResult validationResult =
                await validator.ValidateAsync(dto, cancellationToken);
            if (!validationResult.IsValid)
                return this.ValidationProblem(
                    new ValidationProblemDetails(validationResult.ToDictionary())
                );

            Result result = await Dispatcher.SendCommandAsync<UpdateCustomerCommand>(
                new UpdateCustomerCommand(id, dto.ToCustomerEntity(), dto.ToUserEntity()),
                cancellationToken
            );
            return this.FromResult(result);
        }

        [Route("DisableAsync/{id}")]
        [HttpPatch]
        [Authorize(Roles = ("Admin, Manager, Seller"))]
        public async Task<IActionResult> DisableAsync(int id, CancellationToken cancellationToken)
        {
            Result result = await Dispatcher.SendCommandAsync<DisableCustomerCommand>(
                new DisableCustomerCommand(id),
                cancellationToken
            );
            return this.FromResult(result);
        }

        [Route("EnableAsync/{id}")]
        [HttpPatch]
        [Authorize(Roles = ("Admin, Manager, Seller"))]
        public async Task<IActionResult> EnableAsync(int id, CancellationToken cancellationToken)
        {
            Result result = await Dispatcher.SendCommandAsync<EnableCustomerCommand>(
                new EnableCustomerCommand(id),
                cancellationToken
            );
            return this.FromResult(result);
        }

        [Route("AddAsync")]
        [HttpPost]
        [Authorize(Roles = ("Admin, Manager, Seller"))]
        public async Task<IActionResult> AddAsync(
            [FromBody] CustomerAddDto dto,
            [FromServices] IValidator<CustomerAddDto> validator,
            CancellationToken cancellationToken
        )
        {
            FluentValidation.Results.ValidationResult validationResult =
                await validator.ValidateAsync(dto, cancellationToken);
            if (!validationResult.IsValid)
                return this.ValidationProblem(
                    new ValidationProblemDetails(validationResult.ToDictionary())
                );

            Result<int> result = await Dispatcher.SendCommandAsync<AddCustomerCommand, int>(
                new AddCustomerCommand(dto.ToCustomerEntity(), dto.ToUserEntity()),
                cancellationToken
            );

            return this.FromResult(result);
        }
    }
}
