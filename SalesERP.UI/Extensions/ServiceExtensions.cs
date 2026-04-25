using SalesERP.UI.Services.Interfaces;

namespace SalesERP.UI.Extensions
{
    public static class ServiceExtensions
    {
        public static void AddServiceExtensions(this IServiceCollection services)
        {
            services.Scan(scan => scan
               .FromAssemblyOf<ICategoryService>()
               .AddClasses(classes => classes
                   .Where(type => type.Name.EndsWith("Service")))
               .AsImplementedInterfaces()
               .WithScopedLifetime());
        }
    }
}