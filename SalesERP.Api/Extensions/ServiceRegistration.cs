using SalesERP.Business.Abstract;
using SalesERP.DataAccess.EntityFramework;

namespace SalesERP.Api.Extensions
{
    public static class ServiceRegistration
    {
        public static void AddRepositoryServices(this IServiceCollection services)
        {
            services.AddScoped<ICategoryDal, EFCategoryDal>();
            services.AddScoped<ICustomerDal, EFCustomerDal>();
            services.AddScoped<IInstallmentDal, EFInstallmentDal>();
            services.AddScoped<IInvoiceDal, EFInvoiceDal>();
            services.AddScoped<IOrderDal, EFOrderDal>();
            services.AddScoped<IProductDal, EFProductDal>();
            services.AddScoped<IOrderDetailDal, EFOrderDetailDal>();
            services.AddScoped<IPaymentDal, EFPaymentDal>();
            services.AddScoped<IProductEntryDal, EFProductEntryDal>();
            services.AddScoped<IStockMovementDal, EFStockMovementDal>();
            services.AddScoped<IRolePermissionDal, EFRolePermissionDal>();
            services.AddScoped<ILookupDal, EFLookupDal>();
        }
    }
}
