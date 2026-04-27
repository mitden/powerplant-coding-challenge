using Microsoft.Extensions.DependencyInjection;
using PowerplantPlan.Application.Interfaces;

using FluentValidation;
using PowerplantPlan.Application.Services;
namespace PowerplantPlan.Application;

public static class DependencyInjection
{

    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IProductionPlanService, ProductionPlanService>();
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly,ServiceLifetime.Singleton);
        return services;
    }   

}
