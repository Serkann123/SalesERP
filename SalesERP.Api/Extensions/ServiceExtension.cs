using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SalesERP.Api.Authentication;
using SalesERP.Api.Authorization;
using SalesERP.Api.BackgroundServices;
using SalesERP.Api.Mappings;
using SalesERP.Business.Validators.CategoryValidators;
using SalesERP.DataAccess.Concrete;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;
using SalesERP.Shared.Serialization;
using System.Text;

namespace SalesERP.Api.Extensions
{
    public static class ServiceExtension
    {
        public static IServiceCollection AddApiServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {

            // Gridify EntityFramework uyumluluk katmanını etkinleştir
            Gridify.GridifyGlobalConfiguration
                   .EnableEntityFrameworkCompatibilityLayer();

            // 1. Veritabanı
            services.AddDbContext<SalesERPContext>(options =>
                options.UseNpgsql(
                        configuration.GetConnectionString(
                            "DefaultConnection"
                        )
                    )
                    .UseSnakeCaseNamingConvention()
            );

            // 2. Repository ve Business servisleri
            services.AddRepositoryServices();
            services.AddBusinessServices();

            // 3. AutoMapper
            services.AddAutoMapper(
                typeof(CategoryMapping).Assembly
            );

            // 4. FluentValidation
            services.AddFluentValidationAutoValidation();

            services.AddValidatorsFromAssemblyContaining<
                CreateCategoryValidator
            >();

            // 5. Identity
            // Kullanıcı, parola ve rol yönetimi için kalıyor.
            services.AddIdentityCore<AppUser>()
                .AddRoles<AppRole>()
                .AddEntityFrameworkStores<SalesERPContext>();

            // 6. JWT ayarlarını configuration'dan oku
            services.AddOptions<JwtOptions>()
                .Bind(
                    configuration.GetSection(
                        JwtOptions.SectionName
                    )
                )
                .ValidateDataAnnotations()
                .ValidateOnStart();

            // Jwt bölümünü doğrudan al
            var jwtOptions =
                configuration
                    .GetSection(JwtOptions.SectionName)
                    .Get<JwtOptions>()
                ?? throw new InvalidOperationException(
                    "JWT ayarları bulunamadı."
                );

            // 7. JWT Authentication
            services.AddAuthentication(options =>
            {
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
                        // Token'ı doğru API mi üretmiş?
                        ValidateIssuer = true,
                        // Token doğru istemciler için mi?
                        ValidateAudience = true,
                        // Token'ın süresi devam ediyor mu?
                        ValidateLifetime = true,
                        // Token imzası doğru mu?
                        ValidateIssuerSigningKey = true,
                        ValidIssuer =
                            jwtOptions.Issuer,
                        ValidAudience =
                            jwtOptions.Audience,

                        IssuerSigningKey =
                            new SymmetricSecurityKey(
                                Encoding.UTF8.GetBytes(
                                    jwtOptions.SigningKey
                                )
                            ),

                        // Token bittiğinde fazladan
                        // uzun tolerans verilmesin.
                        ClockSkew =
                            TimeSpan.FromSeconds(30)
                    };
            });

            // 8. Authorization
            services.AddAuthorization();

            // 9. Token servisi
            services.AddScoped<
                IAuthTokenService,
                AuthTokenService
            >();

            // 10. Controller ve JSON ayarları
            services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.Converters.Add(
                        new UniversalDateTimeConverter());

                    options.JsonSerializerOptions.Converters.Add(
                        new UniversalNullableDateTimeConverter());

                    options.JsonSerializerOptions.Converters.Add(
                        new TrimStringJsonConverter());
                });

            // 11. Refresh token temizlik servisi
            services.AddHostedService<
                RefreshTokenCleanupService
            >();

            // 12. Swagger
            services.AddEndpointsApiExplorer();

            services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition(
                    "Bearer",
                    new OpenApiSecurityScheme
                    {
                        Name = "Authorization",
                        Type = SecuritySchemeType.Http,
                        Scheme = "bearer",
                        BearerFormat = "JWT",
                        In = ParameterLocation.Header,
                        Description =
                            "Login endpointinden aldığınız access token'ı girin."
                    }
                );

                options.AddSecurityRequirement(
                    new OpenApiSecurityRequirement
                    {
                        {
                            new OpenApiSecurityScheme
                            {
                                Reference =
                                    new OpenApiReference
                                    {
                                        Type =
                                            ReferenceType.SecurityScheme,

                                        Id = "Bearer"
                                    }
                            },
                            Array.Empty<string>()
                        }
                    }
                );
            });

            services.AddSingleton<IAuthorizationPolicyProvider,
                 PermissionPolicyProvider>();

            services.AddScoped<IAuthorizationHandler,
                PermissionAuthorizationHandler>();
         
            return services;
        }
    }
}