using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SalesERP.DataAccess.Concrete;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;
using SalesERP.UI.Authentication;
using SalesERP.UI.Authorization;
using SalesERP.UI.Services.Authorization;
using SalesERP.UI.Services.Implementations.Authentication;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.Services.Interfaces.Infrastructure;
using SalesERP.UI.Validators.CategoryValidator;
using SalesERP.UI.ViewModel.Comon;
using System.Security.Claims;
using System.Text;

namespace SalesERP.UI.Extensions;

public static class UiServiceExtensions
{
    public static IServiceCollection AddUiLayerServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // 1. MVC
        services.AddControllersWithViews(options =>
        {
            // POST, PUT, PATCH ve DELETE isteklerinde
            // CSRF token doğrulamasını merkezi olarak zorunlu yapar.
            options.Filters.Add(
                new AutoValidateAntiforgeryTokenAttribute());

            options.ModelBinderProviders.Insert(
                0,
                new TrimStringModelBinderProvider());
        });

        // 2. API adresi
        var apiBaseUrl = configuration["ApiSettings:BaseUrl"]
            ?? throw new InvalidOperationException("ApiSettings:BaseUrl bulunamadı.");

        // 3. HttpContext ve token handler
        services.AddHttpContextAccessor();
        services.AddTransient<AccessTokenHandler>();

        // Normal API istekleri: access token otomatik eklenir.
        services.AddHttpClient("SalesERPAPI", client =>
        {
            client.BaseAddress = new Uri(apiBaseUrl);
        })
        .AddHttpMessageHandler<AccessTokenHandler>();

        // Login, refresh ve revoke istekleri
        services.AddHttpClient("SalesERPAuthAPI", client =>
        {
            client.BaseAddress = new Uri(apiBaseUrl);
        });

        // 4. Authentication servisleri
        services.AddScoped<IAuthApiService, AuthApiService>();
        services.AddScoped<AuthCookieService>();

        // 5. Katman servisleri
        services.AddServiceExtensions();

        // 6. Veritabanı
        services.AddDbContext<SalesERPContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))
                .UseSnakeCaseNamingConvention());

        // 7. FluentValidation
        services.AddFluentValidationAutoValidation();
        services.AddFluentValidationClientsideAdapters();
        services.AddValidatorsFromAssemblyContaining<CreateCategoryValidator>();

        // 8. Altyapı servisleri
        services.AddSingleton<ILocationProvider, LocationProvider>();
        services.AddSingleton<IHashProvider, HashProvider>();

        // 9. Identity: kullanıcı, parola ve rol yönetimi için kalıyor.
        services.AddIdentity<AppUser, AppRole>(options =>
        {
            options.Password.RequiredLength = 6;
            options.Password.RequireUppercase = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireDigit = true;
            options.Password.RequireNonAlphanumeric = true;
        })
        .AddEntityFrameworkStores<SalesERPContext>();

        // 10. JWT ayarları
        var issuer = configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException("Jwt:Issuer bulunamadı.");

        var audience = configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException("Jwt:Audience bulunamadı.");

        var signingKey = configuration["Jwt:SigningKey"]
            ?? throw new InvalidOperationException("Jwt:SigningKey bulunamadı.");

        services.AddAuthentication(options =>
        {
            options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = issuer,

                ValidateAudience = true,
                ValidAudience = audience,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(signingKey)),

                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,

                NameClaimType = ClaimTypes.Name,
                RoleClaimType = ClaimTypes.Role
            };

            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    var authorization =
                        context.Request.Headers.Authorization.ToString();

                    if (!authorization.StartsWith(
                            "Bearer ",
                            StringComparison.OrdinalIgnoreCase))
                    {
                        context.Token = context.Request.Cookies[
                            AuthCookieNames.AccessToken];
                    }

                    return Task.CompletedTask;
                },

                OnChallenge = context =>
                {
                    if (!context.Response.HasStarted)
                    {
                        context.HandleResponse();

                        var returnUrl = context.Request.PathBase
                                        + context.Request.Path
                                        + context.Request.QueryString;

                        var loginUrl = "/Admin/Login/Index?returnUrl="
                                       + Uri.EscapeDataString(returnUrl);

                        context.Response.Redirect(loginUrl);
                    }

                    return Task.CompletedTask;
                }
            };
        });

        // 11. Dinamik permission sistemi
        services.AddSingleton<IAuthorizationPolicyProvider,
            PermissionPolicyProvider>();

        services.AddScoped<IAuthorizationHandler,
            PermissionAuthorizationHandler>();

        // 12. Rol politikaları
        services.AddAuthorization(options =>
        {
            options.AddPolicy("OnlyAdmin",
                policy => policy.RequireRole("Admin"));

            options.AddPolicy("SuperAdminOnly",
                policy => policy.RequireRole("Admin"));

            options.AddPolicy("AdminOrFieldSales", policy =>
                policy.RequireRole("Admin", "SalesRepresentative"));
        });

        // 13. Dosya ayarları
        services.Configure<FileUploadOptions>(
            configuration.GetSection("FileUpload"));

        services.AddScoped<TableActionAuthorizationService>();

        return services;
    }
}