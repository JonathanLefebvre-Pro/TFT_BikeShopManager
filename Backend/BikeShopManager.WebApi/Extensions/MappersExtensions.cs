using System.Reflection;
using BikeShopManager.AppCore.Interfaces.Dtos;
using BikeShopManager.AppCore.Interfaces.Mappers;

namespace BikeShopManager.WebApi.Extensions;

public static class MappersExtensions
{
    public static IServiceCollection AddMapperServices(this IServiceCollection services)
    {
        services.AddGenericMappers(typeof(MappersExtensions).Assembly);

        return services;
    }

    private static IServiceCollection AddGenericMappers(
        this IServiceCollection services,
        Assembly assembly
    )
    {
        // We get the mapper concret classes that implement IEntityMapper or IDtoMapper
        IEnumerable<Type> mappers = assembly
            .GetTypes()
            .Where(t =>
                t is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false }
                && t.GetInterfaces().Any(IsMapper)
            )
            .ToArray();

        foreach (Type mapperType in mappers)
        {
            // Register each concrete type as singleton
            services.AddSingleton(mapperType);

            // Loop through all the IEntityMapper and IDtoMapper interfaces implemented on this concrete type
            foreach (Type mapperInterface in mapperType.GetInterfaces().Where(IsMapper))
            {
                // Alias to the concrete instance, so there is not one
                // instance per interface.
                services.AddSingleton(mapperInterface, sp => sp.GetRequiredService(mapperType));

                // Covariance (out TDto) only exists on IDtoMapper.
                // IEntityMapper is resolved with the concrete DTO type.
                if (mapperInterface.GetGenericTypeDefinition() != typeof(IDtoMapper<,>))
                    continue;

                Type[] args = mapperInterface.GetGenericArguments();
                Type dtoContract = typeof(IDto<>).MakeGenericType(args[0]);

                // The DI container ignores variance: every DTO interface
                // (IResponseDto<Article>, ...) the mapper must be resolved under
                // has to be registered explicitly.
                // IDto<> is excluded because it is the common marker interface, too generic.
                IEnumerable<Type> dtoInterfaces = args[1]
                    .GetInterfaces()
                    .Where(i =>
                        i.IsGenericType
                        && i.GetGenericTypeDefinition() != typeof(IDto<>)
                        && dtoContract.IsAssignableFrom(i)
                    );

                foreach (Type dtoInterface in dtoInterfaces)
                {
                    // E.g. IDtoMapper<Article, IResponseDto<Article>> points to
                    // StockArticleResponseDtoMapper. If two mappers share the same
                    // DTO interface, the last one registered wins.
                    services.AddSingleton(
                        typeof(IDtoMapper<,>).MakeGenericType(args[0], dtoInterface),
                        sp => sp.GetRequiredService(mapperType)
                    );
                }
            }
        }

        return services;
    }

    private static bool IsMapper(Type type)
    {
        Type[] mapperTypes = [typeof(IEntityMapper<,>), typeof(IDtoMapper<,>)];

        if (!type.IsGenericType)
            return false;

        Type typeDef = type.GetGenericTypeDefinition();
        return mapperTypes.Contains(typeDef);
    }
}
