using BikeShopManager.AppCore.Interfaces.Dtos;
using FluentValidation;
using FluentValidation.Results;

namespace BikeShopManager.WebApi.Extensions;

public static class DtoValidatorExtensions
{
    public static IServiceCollection AddDtoValidatorServices(this IServiceCollection services)
    {
        //Register all concrete classes that implement IValidator<T> through AbstractValidator<T>
        IReadOnlyList<Type> validatorTypes = typeof(DtoValidatorExtensions)
            //Get all types from the assembly
            .Assembly.GetTypes()
            //Filter types types
            .Where(type =>
                type
                    is {
                        IsClass: true,
                        IsAbstract: false,
                        IsInterface: false,
                        IsGenericType: false
                    }
                //On the interfaces implemented by the type, the interface must be generic and have only one generic argument, and the generic type definition must be IValidator<>
                && type.GetInterfaces()
                    .Where(t => t.IsGenericType && t.GetGenericArguments().Length == 1)
                    .Any(i => i.GetGenericTypeDefinition() == typeof(IValidator<>))
            )
            //Convert to list
            .ToList();

        //Loop through all the validator types
        foreach (Type validatorType in validatorTypes)
        {
            //Get the interface implemented by the validator type
            Type interfaceType = validatorType
                .GetInterfaces()
                .Single(t =>
                    t.IsGenericType && t.GetGenericTypeDefinition() == typeof(IValidator<>)
                );

            //Get the generic argument of the interface type
            Type[] args = interfaceType.GetGenericArguments();

            //Register service type like IValidator<IAddDto<TEntity>>, IValidator<IUpdateDto<TEntity>>, IValidator<IResponseDto<TEntity>>
            //And the implementation type
            // Ex: IValidator<IAddDto<Article>> ->  StockArticleAddDtoValidator
            services.AddScoped(typeof(IValidator<>).MakeGenericType(args[0]), validatorType);
        }

        //Register all types like IValidator<IAddDto<TEntity>>, IValidator<IUpdateDto<TEntity>>, IValidator<IResponseDto<TEntity>>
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
            services.AddScoped(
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
