using BikeShopManager.AppCore.Interfaces.Commands;
using BikeShopManager.Domain.Entities;
using BikeShopManager.Domain.Entities.Shared;

namespace BikeShopManager.AppCore.Features.Commands.Customers;

public record AddCustomerCommand(Customer Customer, User User) : ICommandDefinition<int>;
