using SalesERP.UI.Services.Implementations;
using SalesERP.UI.Services.Interfaces;

namespace SalesERP.UI.Extensions
{
    public static class ServiceExtensions
    {
        public static void AddServiceExtensions(this IServiceCollection services) 
        {
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IOrderDetailService, OrderDetailService>();
            services.AddScoped<IInvoiceService, InvoiceService>();
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<IInstallmentService, InstallmentService>();
            services.AddScoped<IProductEntryService, ProductEntryService>();
            services.AddScoped<IStockMovementService, StockMovementService>();
            services.AddScoped<IRoleService, RoleService>();
        }
    }
}
