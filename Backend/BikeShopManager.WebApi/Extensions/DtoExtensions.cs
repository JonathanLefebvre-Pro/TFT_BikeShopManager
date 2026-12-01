using BikeShopManager.AppCore.Interfaces.Dtos;
using FluentValidation;
using FluentValidation.Results;
using Scrutor;

namespace BikeShopManager.WebApi.Extensions;

public static class DtoExtensions
{
    public static IServiceCollection AddValidatorsServices(this IServiceCollection services)
    {
        //Register all concrete classes that implement IValidator<T> through AbstractValidator<T>
        /*services.Scan(scan =>
            scan.FromAssemblies(typeof(DtoExtensions).Assembly)
                .AddClasses(classes => classes.AssignableToAny(typeof(IValidator<>)))
                .UsingRegistrationStrategy(RegistrationStrategy.Skip)
                .AsImplementedInterfaces()
                .WithSingletonLifetime()
        );*/

        IReadOnlyList<Type> validatorTypes = typeof(DtoExtensions)
            .Assembly.GetTypes()
            .Where(type =>
                type
                    is {
                        IsClass: true,
                        IsAbstract: false,
                        IsInterface: false,
                        IsGenericType: false
                    }
                && type.GetInterfaces()
                    .Where(t => t.IsGenericType && t.GetGenericArguments().Length == 1)
                    .Any(i => i.GetGenericTypeDefinition() == typeof(IValidator<>))
            )
            .ToList();

        foreach (Type validatorType in validatorTypes)
        {
            Type interfaceType = validatorType
                .GetInterfaces()
                .Single(t =>
                    t.IsGenericType && t.GetGenericTypeDefinition() == typeof(IValidator<>)
                );

            Type[] args = interfaceType.GetGenericArguments();

            services.AddSingleton(typeof(IValidator<>).MakeGenericType(args[0]), validatorType);
        }

        IReadOnlyList<Type> dtoInterfaces = services
            //Get all the services registered in the DI container
            .Select(descriptor => descriptor.ServiceType)
            //Filter the services to only include those that are of type IValidator<T>
            .Where(type => IsValidTypes(type, [typeof(IValidator<>)]))
            //Get the first generic argument of each IValidator<T> type and get the interfaces implemented by the type of that argument
            .SelectMany(type => type.GetGenericArguments()[0].GetInterfaces())
            //Filter the interfaces to only include those that are of type IAddDto<T>, IUpdateDto<T>, or IResponseDto<T>
            .Where(type =>
                IsValidTypes(
                    type,
                    [typeof(IAddDto<>), typeof(IUpdateDto<>), typeof(IResponseDto<>)]
                )
            )
            //Remove duplicates
            .Distinct()
            //Convert to a list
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
