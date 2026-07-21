using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SalesERP.DataAccess.Authorization;
using SalesERP.DataAccess.Concrete;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;
using SalesERP.UI.Authentication;
using SalesERP.UI.Services.Authorization;
using SalesERP.UI.Services.Implementations.Authentication;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.Services.Interfaces.Infrastructure;
using SalesERP.UI.Validators.CategoryValidator;
using SalesERP.UI.ViewModels.Common;
using System.Security.Claims;
using System.Text;

namespace SalesERP.UI.DependencyInjection;

public static class UiServiceCollectionExtensions
{
    public static IServiceCollection AddUiLayerServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        AddMvcServices(services);
        AddApiClients(services, configuration);
        AddAuthenticationServices(services);
        AddBusinessServices(services);
        AddDatabaseServices(services, configuration);
        AddValidationServices(services);
        AddInfrastructureServices(services);
        AddIdentityServices(services);
        AddJwtAuthentication(services, configuration);
        AddPermissionAuthorization(services);
        AddFileUploadOptions(services, configuration);

        return services;
    }

    private static void AddMvcServices(
        IServiceCollection services)
    {
        services.AddControllersWithViews(options =>
        {
            options.Filters.Add(
                new AutoValidateAntiforgeryTokenAttribute());

            options.ModelBinderProviders.Insert(
                0,
                new TrimStringModelBinderProvider());
        });
    }

    private static void AddApiClients(
        IServiceCollection services,
        IConfiguration configuration)
    {
        var apiBaseUrl =
            configuration["ApiSettings:BaseUrl"]
            ?? throw new InvalidOperationException(
                "ApiSettings:BaseUrl bulunamadı.");

        services.AddHttpContextAccessor();
        services.AddTransient<AccessTokenHandler>();

        services
            .AddHttpClient("SalesERPAPI", client =>
            {
                client.BaseAddress = new Uri(apiBaseUrl);
            })
            .AddHttpMessageHandler<AccessTokenHandler>();

        services.AddHttpClient(
            "SalesERPAuthAPI",
            client =>
            {
                client.BaseAddress = new Uri(apiBaseUrl);
            });
    }

    private static void AddAuthenticationServices(
        IServiceCollection services)
    {
        services.AddScoped<
            IAuthApiService,
            AuthApiService>();

        services.AddScoped<
            IPermissionChecker,
            EfPermissionChecker>();

        services.AddScoped<AuthCookieService>();
        services.AddSingleton<TokenRefreshCoordinator>();
    }

    private static void AddBusinessServices(
        IServiceCollection services)
    {
        services.AddBusinessApiServices();
    }

    private static void AddDatabaseServices(
        IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString(
                "DefaultConnection")
            ?? throw new InvalidOperationException(
                "DefaultConnection bağlantısı bulunamadı.");

        services.AddDbContext<SalesERPContext>(
            options => options
                .UseNpgsql(connectionString)
                .UseSnakeCaseNamingConvention());
    }

    private static void AddValidationServices(
        IServiceCollection services)
    {
        services.AddFluentValidationAutoValidation();
        services.AddFluentValidationClientsideAdapters();

        services.AddValidatorsFromAssemblyContaining<
            CreateCategoryValidator>();
    }

    private static void AddInfrastructureServices(
    IServiceCollection services)
    {
        services.AddScoped<IFileService, FileService>();

        services.AddSingleton<ILocationProvider, LocationProvider>();

        services.AddSingleton<IHashProvider, HashProvider>();

        services.AddScoped<TableActionAuthorizationService>();
    }

    private static void AddIdentityServices(
        IServiceCollection services)
    {
        services.AddIdentity<AppUser, AppRole>(
            options =>
            {
                options.Password.RequiredLength = 6;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireDigit = true;
                options.Password.RequireNonAlphanumeric = true;
            })
            .AddEntityFrameworkStores<SalesERPContext>();
    }

    private static void AddJwtAuthentication(
        IServiceCollection services,
        IConfiguration configuration)
    {
        var issuer =
            configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException(
                "Jwt:Issuer bulunamadı.");

        var audience =
            configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException(
                "Jwt:Audience bulunamadı.");

        var signingKey =
            configuration["Jwt:SigningKey"]
            ?? throw new InvalidOperationException(
                "Jwt:SigningKey bulunamadı.");

        services
            .AddAuthentication(options =>
            {
                options.DefaultScheme =
                    JwtBearerDefaults.AuthenticationScheme;

                options.DefaultAuthenticateScheme =
                    JwtBearerDefaults.AuthenticationScheme;

                options.DefaultChallengeScheme =
                    JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = issuer,

                        ValidateAudience = true,
                        ValidAudience = audience,

                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey =
                            new SymmetricSecurityKey(
                                Encoding.UTF8.GetBytes(
                                    signingKey)),

                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero,

                        NameClaimType = ClaimTypes.Name,
                        RoleClaimType = ClaimTypes.Role
                    };

                options.Events =
                    CreateJwtBearerEvents();
            });
    }

    private static JwtBearerEvents
        CreateJwtBearerEvents()
    {
        return new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var authorization =
                    context.Request.Headers
                        .Authorization
                        .ToString();

                if (!authorization.StartsWith(
                    "Bearer ",
                    StringComparison.OrdinalIgnoreCase))
                {
                    context.Token =
                        context.Request.Cookies[
                            AuthCookieNames.AccessToken];
                }

                return Task.CompletedTask;
            },

            OnChallenge = context =>
            {
                if (context.Response.HasStarted)
                    return Task.CompletedTask;

                context.HandleResponse();

                var returnUrl =
                    context.Request.PathBase +
                    context.Request.Path +
                    context.Request.QueryString;

                var loginUrl =
                    "/Admin/Login/Index?returnUrl=" +
                    Uri.EscapeDataString(returnUrl);

                context.Response.Redirect(loginUrl);

                return Task.CompletedTask;
            }
        };
    }

    private static void AddPermissionAuthorization(
        IServiceCollection services)
    {
        services.AddAuthorization();

        services.AddSingleton<
            IAuthorizationPolicyProvider,
            PermissionPolicyProvider>();

        services.AddScoped<
            IAuthorizationHandler,
            PermissionAuthorizationHandler>();
    }

    private static void AddFileUploadOptions(
        IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<FileUploadOptions>(
            configuration.GetSection("FileUpload"));
    }
}