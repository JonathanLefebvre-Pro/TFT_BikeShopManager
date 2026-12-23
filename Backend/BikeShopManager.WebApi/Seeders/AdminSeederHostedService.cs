using BikeShopManager.AppCore.Features.Commands.Employees;
using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.AppCore.Features.Options;
using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.AppCore.Interfaces.Dispatcher;
using BikeShopManager.Domain.Entities;
using BikeShopManager.Domain.Entities.Shared;
using BikeShopManager.Domain.ValueObjects;
using Microsoft.Extensions.Options;

namespace BikeShopManager.WebApi.Seeders;

public sealed class AdminSeederHostedService(
    IServiceScopeFactory ServiceScopeFactory,
    IOptions<AdminSeederOptions> Options,
    ILogger<AdminSeederHostedService> Logger
) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        //Get admin values from options in appsettings.json
        AdminSeederOptions seed = Options.Value;
        if (string.IsNullOrWhiteSpace(seed.Login) || string.IsNullOrWhiteSpace(seed.Password))
            return;

        using IServiceScope scope = ServiceScopeFactory.CreateScope();
        //Get dispatcher service
        IDispatcher dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();
        //Create a new user with the admin values
        User user = User.Create(
            new Person(seed.FirstName, seed.LastName),
            new Contact() { Email = seed.Login },
            new Address(),
            false
        );
        //Create a new employee with the admin values
        Employee employee = Employee.Create(DateOnly.FromDateTime(DateTime.UtcNow), null);
        employee.UpdatePassword(seed.Password);

        Result<int> result = await dispatcher.SendCommandAsync<AddEmployeeCommand, int>(
            new AddEmployeeCommand(employee, user, seed.RoleId),
            cancellationToken
        );

        if (result.IsSuccess)
            Logger.LogInformation(
                "A new employee has been created with id {EmployeeId}",
                result.Data
            );
        else
        {
            if (result.Error.Code == EmployeeError.AlreadyExists.Code)
                Logger.LogInformation("The admin employee already exists.");
            else
                Logger.LogError(
                    "Admin seeding failed : {ErrorCode} {ErrorMessage}",
                    result.Error.Code,
                    result.Error.Message
                );
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
