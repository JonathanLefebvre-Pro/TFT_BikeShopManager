using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace BikeShopManager.AppCore.Extensions;

public static class EntityValidatorExtensions
{
    public static IServiceCollection AddEntityValidatorServices(this IServiceCollection services)
    {
        //Register all concrete classes that implement IValidator<T> through AbstractValidator<T>
        IReadOnlyList<Type> validatorTypes = typeof(EntityValidatorExtensions)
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

            //Register service type like IValidator<Article>
            //And the implementation type
            // Ex: IValidator<Article> ->  StockArticleValidator
            services.AddScoped(typeof(IValidator<>).MakeGenericType(args[0]), validatorType);
        }

        return services;
    }
}
