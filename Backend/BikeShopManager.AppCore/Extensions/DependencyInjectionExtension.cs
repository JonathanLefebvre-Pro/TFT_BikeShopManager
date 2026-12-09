using System.Reflection;
using BikeShopManager.AppCore.Features.Connection;
using BikeShopManager.AppCore.Features.Dispatcher;
using BikeShopManager.AppCore.Features.Tokens;
using BikeShopManager.AppCore.Interfaces.Commands;
using BikeShopManager.AppCore.Interfaces.Connection;
using BikeShopManager.AppCore.Interfaces.Dispatcher;
using BikeShopManager.AppCore.Interfaces.Queries;
using BikeShopManager.AppCore.Interfaces.Tokens;
using BikeShopManager.Domain.Entities.Stock;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Scrutor;

namespace BikeShopManager.AppCore.Extensions;

public static class DependencyInjectionExtension
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IJwtProvider, JwtProvider>();
        services.AddScoped<IJwtUtilities, JwtUtilities>();
        services.AddScoped<IDbSession, DbSession>();
        services.AddScoped<Dispatcher>();

        // Logging -> Transactional -> Dispatcher : logging outside, so the exceptions
        // are logged once the transaction is over (rollback included)
        services.AddScoped<IDispatcher>(s =>
        {
            IDispatcher transactionalDispatcher = new TransactionalDispatcherDecorator(
                s.GetRequiredService<Dispatcher>(),
                s.GetRequiredService<IDbSession>()
            );

            return new LoggingDispatcherDecorator(
                transactionalDispatcher,
                s.GetRequiredService<ILogger<LoggingDispatcherDecorator>>()
            );
        });

        //Add generic CQS handlers
        services.AddGenericHandlers(
            [
                typeof(ICommandHandlerAsync<>),
                typeof(ICommandHandlerAsync<,>),
                typeof(IQueryHandlerAsync<,>)
            ]
        );

        //Add non-generic CQS handlers
        services.Scan(scan =>
            scan.FromAssemblies(typeof(DependencyInjectionExtension).Assembly)
                .AddClasses(classes =>
                    classes.AssignableToAny(
                        typeof(ICommandHandlerAsync<>),
                        typeof(ICommandHandlerAsync<,>),
                        typeof(IQueryHandlerAsync<,>)
                    )
                )
                .UsingRegistrationStrategy(RegistrationStrategy.Skip)
                .AsImplementedInterfaces()
                .WithScopedLifetime()
        );

        return services;
    }

    private static IServiceCollection AddGenericHandlers(
        this IServiceCollection services,
        Type[] handlerInterfaces
    )
    {
        //Get all types that derived from StockEntityBase, that are concrete classes and not abstract classes
        IReadOnlyList<Type> entityTypes = typeof(StockEntityBase)
            .Assembly
            .GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.IsSubclassOf(typeof(StockEntityBase)))
            .ToList();

        //Get all handlers that are concrete classes, not abstract classes,
        // that have a generic type definition
        IEnumerable<Type>? openHandlers = typeof(DependencyInjectionExtension)
            .Assembly
            .GetTypes()
            .Where(type =>
                type is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: true }
                && type.GetGenericArguments().Length == 1
                && type.GetInterfaces()
                    .Any(type => IsValidTypes(type, handlerInterfaces)
                    //i.IsGenericType && i.GetGenericTypeDefinition() == handlerInterface
                    )
            );

        foreach (Type openType in openHandlers)
        {
            foreach (Type entityType in entityTypes)
            {
                Type closed;
                try
                {
                    closed = openType.MakeGenericType(entityType);
                }
                catch (ArgumentException)
                {
                    continue;
                }

                foreach (
                    Type service in closed
                        .GetInterfaces()
                        .Where(type => IsValidTypes(type, handlerInterfaces)
                        //i.IsGenericType && i.GetGenericTypeDefinition() == handlerInterface
                        )
                )
                {
                    services.AddScoped(service, closed);
                }
            }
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
