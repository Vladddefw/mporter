using System.Reflection;
using Application.Common.Behaviors;
using Application.ImportStrategies;
using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using MediatR;
using SharedLib.Dtos;

namespace Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();
        
        services.AddScoped<IImportStrategy<ProductImportDto>, ProductsImportStrategy>();

        services.AddMediatR(x => x.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);

        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ExceptionBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(PerformanceBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidatorBehavior<,>));
        return services;
    }
}

