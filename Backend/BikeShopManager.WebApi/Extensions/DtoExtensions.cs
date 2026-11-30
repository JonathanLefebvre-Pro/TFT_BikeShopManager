using BikeShopManager.AppCore.Interfaces.Dtos;
using FluentValidation;
using FluentValidation.Results;
using Scrutor;

namespace BikeShopManager.WebApi.Extensions;

public static class DtoExtensions
{
    public static IServiceCollection AddValidatorsServices(this IServiceCollection services)
    {
        services.Scan(scan =>
            scan.FromAssemblies(typeof(DtoExtensions).Assembly)
                .AddClasses(classes => classes.AssignableToAny(typeof(IValidator<>)))
                .UsingRegistrationStrategy(RegistrationStrategy.Skip)
                .AsImplementedInterfaces()
                .WithSingletonLifetime()
        );

        IReadOnlyList<Type> dtoInterfaces = services
            .Select(descriptor => descriptor.ServiceType)
            .Where(type => IsValidTypes(type, [typeof(IValidator<>)]))
            .SelectMany(type => type.GetGenericArguments()[0].GetInterfaces())
            .Where(type =>
                IsValidTypes(
                    type,
                    [typeof(IAddDto<>), typeof(IUpdateDto<>), typeof(IResponseDto<>)]
                )
            )
            .Distinct()
            .ToList();

        foreach (Type dtoInterface in dtoInterfaces)
        {
            services.AddSingleton(
                typeof(IValidator<>).MakeGenericType(dtoInterface),
                typeof(RuntimeDtoValidator<>).MakeGenericType(dtoInterface)
            );
        }

        return services;
    }

    private static bool IsValidTypes(Type type, Type[] types)
    {
        if (!type.IsGenericType)
            return false;

        Type typeDef = type.GetGenericTypeDefinition();
        return types.Contains(typeDef);
    }
}

public sealed class RuntimeDtoValidator<TDto>(IServiceProvider provider) : AbstractValidator<TDto>
{
    public override ValidationResult Validate(ValidationContext<TDto> context)
    {
        return Resolve(context.InstanceToValidate).Validate(context);
    }

    public override Task<ValidationResult> ValidateAsync(
        ValidationContext<TDto> context,
        CancellationToken cancellation = default
    )
    {
        return Resolve(context.InstanceToValidate).ValidateAsync(context, cancellation);
    }

    private IValidator Resolve(TDto dto)
    {
        return (IValidator)
            provider.GetRequiredService(typeof(IValidator<>).MakeGenericType(dto!.GetType()));
    }
}
