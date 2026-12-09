using Domain.Entites;
using Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using PortalPanel.Application.Handlers.CommonHandlers;
using PortalPanel.Application.Requests;
using FluentValidation;

namespace Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.Scan(scan => scan
            .FromAssemblies(Assembly.GetExecutingAssembly())
            .AddClasses(classes => classes.AssignableTo<IScopedService>())
                .AsImplementedInterfaces()
                .WithScopedLifetime()
            .AddClasses(classes => classes.AssignableTo<IRegisterAsSelf>())
                .AsSelf()
                .WithScopedLifetime()
            .AddClasses(classes => classes.AssignableTo<ITransientService>())
                .AsImplementedInterfaces()
                .WithTransientLifetime()
            .AddClasses(classes => classes.AssignableTo<ISingletonService>())
                .AsImplementedInterfaces()
                .WithSingletonLifetime()
        );

        services.RegisterClosedCommonHandlers();

        return services;
    }

    private static void RegisterClosedCommonHandlers(this IServiceCollection services)
    {
        var entityTypes = typeof(BaseDomainEntity).Assembly
            .GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false }
                        && typeof(BaseDomainEntity).IsAssignableFrom(t));

        foreach (var entityType in entityTypes)
        {
            services.RegisterHandler(typeof(GetAll<>), typeof(GetAllHandler<>), entityType);
            services.RegisterHandler(typeof(GetTEntityByIdRequest<>), typeof(GetTEntityByIdHandler<>), entityType);
            services.RegisterHandler(typeof(CreateRequest<>), typeof(CreateHandler<>), entityType);
            services.RegisterHandler(typeof(UpdateRequest<>), typeof(UpdateHandler<>), entityType);
            services.RegisterHandler(typeof(DeleteRequest<>), typeof(DeleteHandler<>), entityType);

            // Runs the entity's own AbstractValidator<X> (if any) on create and update.
            // Closed here because AddValidatorsFromAssembly skips open generic validators.
            services.RegisterValidator(typeof(CreateRequest<>), typeof(CreateRequestValidator<>), entityType);
            services.RegisterValidator(typeof(UpdateRequest<>), typeof(UpdateRequestValidator<>), entityType);
        }
    }

    private static void RegisterValidator(
        this IServiceCollection services,
        Type openRequestType,
        Type openValidatorType,
        Type entityType)
    {
        var serviceType = typeof(IValidator<>).MakeGenericType(openRequestType.MakeGenericType(entityType));
        services.AddTransient(serviceType, openValidatorType.MakeGenericType(entityType));
    }

    private static void RegisterHandler(
        this IServiceCollection services,
        Type openRequestType,
        Type openHandlerType,
        Type entityType)
    {
        var requestType = openRequestType.MakeGenericType(entityType);
        // The response type is whatever the closed request declares through IRequest<TResponse>.
        var responseType = requestType.GetInterfaces()
            .Single(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequest<>))
            .GetGenericArguments()[0];
        var handlerType = openHandlerType.MakeGenericType(entityType);
        var serviceType = typeof(IRequestHandler<,>).MakeGenericType(requestType, responseType);

        services.AddTransient(serviceType, handlerType);
    }
}
