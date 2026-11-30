using BikeShopManager.AppCore.Interfaces.Dtos;
using Scrutor;

namespace BikeShopManager.WebApi.Extensions;

public static class DtoExtensions
{
    public static IServiceCollection AddDtoServices(this IServiceCollection services)
    {
        services.Scan(scan =>
            scan.FromAssemblies(typeof(DtoExtensions).Assembly)
                .AddClasses(classes =>
                    classes.AssignableToAny(
                        typeof(IAddDto<>),
                        typeof(IUpdateDto<>),
                        typeof(IResponseDto<>)
                    )
                )
                .UsingRegistrationStrategy(RegistrationStrategy.Skip)
                .AsImplementedInterfaces()
                .WithScopedLifetime()
        );

        return services;
    }
}
