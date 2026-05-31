using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using SalesERP.DataAccess.Concrete;
using SalesERP.Entity.Concrete;
using SalesERP.UI.Mappings;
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

        // 6. AutoMapper
        services.AddAutoMapper(typeof(UserMapiing).Assembly);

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
            options.AddPolicy("AdminOrManager", policy => policy.RequireRole("Admin", "Manager"));
            options.AddPolicy("OnlyAdmin", policy => policy.RequireRole("Admin"));
            options.AddPolicy("SuperAdminOnly", policy => policy.RequireRole("Admin"));
            options.AddPolicy("AdminOrFieldSales", policy => policy.RequireRole("Admin", "SalesRepresentative"));
        });

        // 11. Options Pattern Kontrolleri (FileUpload)
        services.Configure<FileUploadOptions>(configuration.GetSection("FileUpload"));

        return services;
    }
}