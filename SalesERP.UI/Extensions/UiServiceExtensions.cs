using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using SalesERP.DataAccess.Concrete;
using SalesERP.Entity.Concrete;
using SalesERP.UI.Services.Authorization;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Infrastructure;
using SalesERP.UI.Validators.CategoryValidator;
using SalesERP.UI.ViewModel.Comon;

namespace SalesERP.UI.Extensions;

public static class UiServiceExtensions
{
    public static IServiceCollection AddUiLayerServices(this IServiceCollection services, IConfiguration configuration)
    {
        // 1. Temel MVC Servisleri
        services.AddControllersWithViews();

        // 2. HttpClient Kayıtları
        services.AddHttpClient("SalesERPAPI", client =>
        {
            client.BaseAddress = new Uri("https://localhost:7177/api/");
        });

        // 3. Katman Servisleri
        services.AddServiceExtensions();

        // 4. Veritabanı Bağlantısı
        services.AddDbContext<SalesERPContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))
                   .UseSnakeCaseNamingConvention());

        // 5. FluentValidation
        services.AddFluentValidationAutoValidation();
        services.AddFluentValidationClientsideAdapters();
        services.AddValidatorsFromAssemblyContaining<CreateCategoryValidator>();

        // 7. Singleton Altyapı Servisleri
        services.AddSingleton<ILocationProvider, LocationProvider>();
        services.AddSingleton<IHashProvider, HashProvider>();

        // 8. Identity Ayarları (Şifre Politikaları)
        services.AddIdentity<AppUser, AppRole>(options =>
        {
            options.Password.RequiredLength = 6;
            options.Password.RequireUppercase = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireDigit = true;
            options.Password.RequireNonAlphanumeric = true;
        })
        .AddEntityFrameworkStores<SalesERPContext>();

        // 9. Cookie Yapılandırması
        services.ConfigureApplicationCookie(options =>
        {
            options.LoginPath = "/Admin/Login/Index";
            options.LogoutPath = "/Admin/Login/Logout";
            options.ExpireTimeSpan = TimeSpan.FromDays(30);
        });

        // 10. Yetkilendirme Politikaları (Authorization Policies)
        services.AddAuthorization(options =>
        {
            options.AddPolicy("OnlyAdmin", policy =>
                policy.RequireRole("Admin"));

            options.AddPolicy("SuperAdminOnly", policy =>
                policy.RequireRole("Admin"));

            options.AddPolicy("AdminOrFieldSales", policy =>
                 policy.RequireRole("Admin", "SalesRepresentative"));


            // Category
            options.AddPolicy("Category.Create", policy =>
                policy.RequireRole("Admin", "Manager"));

            options.AddPolicy("Category.Update", policy =>
                policy.RequireRole("Admin", "Manager"));

            // Product
            options.AddPolicy("Product.Create", policy =>
                policy.RequireRole("Admin", "Manager", "PurchasingOfficer"));

            options.AddPolicy("Product.Update", policy =>
                policy.RequireRole("Admin", "Manager", "PurchasingOfficer"));

            // Customer
            options.AddPolicy("Customer.Create", policy =>
                policy.RequireRole("Admin", "Manager", "SalesRepresentative"));

            options.AddPolicy("Customer.Update", policy =>
                policy.RequireRole("Admin", "Manager", "SalesRepresentative"));

            // Order
            options.AddPolicy("Order.Create", policy =>
                policy.RequireRole("Admin", "Manager", "SalesRepresentative"));

            options.AddPolicy("Order.Update", policy =>
                policy.RequireRole("Admin", "Manager"));

            // Invoice
            options.AddPolicy("Invoice.Create", policy =>
                policy.RequireRole("Admin", "Manager", "AccountingOfficer"));

            options.AddPolicy("Invoice.Update", policy =>
                policy.RequireRole("Admin", "Manager", "AccountingOfficer"));

            // Payment
            options.AddPolicy("Payment.Create", policy =>
                policy.RequireRole("Admin", "Manager", "AccountingOfficer"));

            options.AddPolicy("Payment.Update", policy =>
                policy.RequireRole("Admin", "Manager", "AccountingOfficer"));

            // ProductEntry
            options.AddPolicy("ProductEntry.Create", policy =>
                policy.RequireRole("Admin", "Manager", "WarehouseOfficer", "PurchasingOfficer"));

            options.AddPolicy("ProductEntry.Update", policy =>
                policy.RequireRole("Admin", "Manager", "WarehouseOfficer"));

            // StockMovement
            options.AddPolicy("StockMovement.Create", policy =>
                policy.RequireRole("Admin", "Manager", "WarehouseOfficer"));

            options.AddPolicy("StockMovement.Update", policy =>
                policy.RequireRole("Admin", "Manager", "WarehouseOfficer"));

            // Installment
            options.AddPolicy("Installment.Create", policy =>
                policy.RequireRole("Admin", "Manager", "AccountingOfficer"));

            options.AddPolicy("Installment.Update", policy =>
                policy.RequireRole("Admin", "Manager", "AccountingOfficer"));

            // OrderDetail
            options.AddPolicy("OrderDetail.Create", policy =>
                policy.RequireRole("Admin", "Manager"));

            options.AddPolicy("OrderDetail.Update", policy =>
                policy.RequireRole("Admin", "Manager"));
        });

        // 11. Options Pattern Kontrolleri (FileUpload)
        services.Configure<FileUploadOptions>(configuration.GetSection("FileUpload"));

       services.AddScoped<TableActionAuthorizationService>();

        return services;
    }
}