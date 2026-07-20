using SalesERP.UI.Services.Interfaces.Business;

namespace SalesERP.UI.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddBusinessApiServices(
        this IServiceCollection services)
    {
        services.Scan(scan => scan
            .FromAssemblyOf<ICategoryService>()
            .AddClasses(classes => classes.Where(type =>
                type.Namespace ==
                    "SalesERP.UI.Services.Implementations.Business" &&
                type.Name.EndsWith(
                    "Service",
                    StringComparison.Ordinal)))
            .AsImplementedInterfaces()
            .WithScopedLifetime());

        return services;
    }
}