
using SalesERP.Business.Abstract;
using SalesERP.Business.Concrete;

namespace SalesERP.Api.Extensions
{
    public static class BusinessServiceRegistration
    {
        public static void AddBusinessServices(this IServiceCollection services)
        {
            services.AddScoped<ICategoryService, CategoryManager>();
            services.AddScoped<ICustomerService, CustomerManager>();
            services.AddScoped<IInstallmentService, InstallmentManager>();
            services.AddScoped<IInvoiceService, InvoiceManager>();
            services.AddScoped<IOrderDetailService, OrderDetailManager>();
            services.AddScoped<IOrderService, OrderManager>();
            services.AddScoped<IPaymentService, PaymentManager>();
            services.AddScoped<IProductEntryService, ProductEntryManager>();
            services.AddScoped<IProductService, ProductManager>();
            services.AddScoped<IStockMovementService, StockMovementManager>();
            services.AddScoped<IRolePermissionService, RolePermissionManager>();
            services.AddScoped<IUserManagementService, UserManagementManager>();
            services.AddScoped<IRoleManagementService, RoleManagementManager>();
            services.AddScoped<ILookupService, LookupManager>();
            services.AddScoped<IInventoryService, InventoryManager>();
        }
    }
}
