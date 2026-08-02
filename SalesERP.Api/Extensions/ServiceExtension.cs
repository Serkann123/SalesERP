using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SalesERP.Api.Authentication;
using SalesERP.Api.BackgroundServices;
using SalesERP.Api.Identity;
using SalesERP.Api.Mappings;
using SalesERP.Business.Validators.CategoryValidators;
using SalesERP.DataAccess.Authorization;
using SalesERP.DataAccess.Concrete;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;
using SalesERP.Shared.Serialization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Threading.RateLimiting;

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
                 cfg => { },
                 typeof(CategoryMapping).Assembly
             );

            // 4. FluentValidation
            services.AddFluentValidationAutoValidation();

            services.AddValidatorsFromAssemblyContaining<
                CreateCategoryValidator
            >();

            // 5. Identity
            // Kullanıcı, parola ve rol yönetimi

            services.AddIdentityCore<AppUser>()
                .AddRoles<AppRole>()
                .AddErrorDescriber<TurkishIdentityErrorDescriber>()
                .AddEntityFrameworkStores<SalesERPContext>()
                .AddDefaultTokenProviders();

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
                options.MapInboundClaims = false;

                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwtOptions.Issuer,

                        ValidateAudience = true,
                        ValidAudience = jwtOptions.Audience,

                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        IssuerSigningKey =
                            new SymmetricSecurityKey(
                                Encoding.UTF8.GetBytes(
                                    jwtOptions.SigningKey)),

                        ClockSkew = TimeSpan.FromSeconds(30),

                        NameClaimType = ClaimTypes.Name,
                        RoleClaimType = ClaimTypes.Role
                    };

                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async context =>
                    {
                        var principal = context.Principal;

                        var userIdValue =
                            principal?.FindFirstValue(
                                ClaimTypes.NameIdentifier)
                            ?? principal?.FindFirstValue(
                                JwtRegisteredClaimNames.Sub);

                        if (!int.TryParse(userIdValue, out var userId))
                        {
                            context.Fail("Kullanıcı kimliği bulunamadı.");
                            return;
                        }

                        var userManager =
                            context.HttpContext.RequestServices
                                .GetRequiredService<UserManager<AppUser>>();

                        var user = await userManager.FindByIdAsync(
                            userId.ToString());

                        if (user is null || !user.Status)
                        {
                            context.Fail(
                                "Kullanıcı bulunamadı veya pasif.");
                            return;
                        }

                        var tokenSecurityStamp =
                            principal?.FindFirstValue("sst");

                        if (string.IsNullOrWhiteSpace(tokenSecurityStamp) ||
                            !string.Equals(
                                tokenSecurityStamp,
                                user.SecurityStamp,
                                StringComparison.Ordinal))
                        {
                            context.Fail(
                                "Kullanıcı güvenlik bilgisi değişmiş.");
                        }
                    }
                };
            });

            // 8. Authorization
            services.AddAuthorization();

            // 9. Token servisi
            services.AddScoped<IAuthTokenService, AuthTokenService>();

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

            services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();

            services.AddScoped<IPermissionChecker, EfPermissionChecker>();

            services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();

            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                options.OnRejected = async (context, token) =>
                {
                    context.HttpContext.Response.ContentType = "application/json";
                    await context.HttpContext.Response.WriteAsJsonAsync(new
                    {
                        message = "Çok fazla istekte bulundunuz. Lütfen daha sonra tekrar deneyin."
                    }, cancellationToken: token);
                };

                options.AddPolicy(policyName: "LoginPolicy", httpContext =>
                {
                    var ipAddress = httpContext.Connection.RemoteIpAddress?.ToString() ?? "anonymous";
                    var username = "unknown_user";

                    // DÜZELTİLDİ: HasJsonContentType sonuna () eklendi
                    if (httpContext.Request.Method == HttpMethods.Post && httpContext.Request.HasJsonContentType())
                    {
                        httpContext.Request.EnableBuffering();
                        using (var reader = new StreamReader(httpContext.Request.Body, Encoding.UTF8, leaveOpen: true))
                        {
                            var body = reader.ReadToEndAsync().GetAwaiter().GetResult();
                            httpContext.Request.Body.Position = 0;

                            try
                            {
                                using (var jsonDoc = JsonDocument.Parse(body))
                                {
                                    if (jsonDoc.RootElement.TryGetProperty("userName", out var userProp) ||
                                        jsonDoc.RootElement.TryGetProperty("username", out userProp))
                                    {
                                        username = userProp.GetString() ?? "unknown_user";
                                    }
                                }
                            }
                            catch { }
                        }
                    }

                    return RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: $"{ipAddress}_{username}",
                        factory: _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 5,
                            Window = TimeSpan.FromMinutes(1),
                            QueueLimit = 0
                        });
                });

                options.AddPolicy(policyName: "RefreshPolicy", httpContext =>
                {
                    var tokenKey = "anonymous_refresh";

                    // DÜZELTİLDİ: HasJsonContentType sonuna () eklendi
                    if (httpContext.Request.Method == HttpMethods.Post && httpContext.Request.HasJsonContentType())
                    {
                        httpContext.Request.EnableBuffering();
                        using (var reader = new StreamReader(httpContext.Request.Body, Encoding.UTF8, leaveOpen: true))
                        {
                            var body = reader.ReadToEndAsync().GetAwaiter().GetResult();
                            httpContext.Request.Body.Position = 0;

                            try
                            {
                                using (var jsonDoc = JsonDocument.Parse(body))
                                {
                                    if (jsonDoc.RootElement.TryGetProperty("refreshToken", out var tokenProp) ||
                                        jsonDoc.RootElement.TryGetProperty("refreshtoken", out tokenProp))
                                    {
                                        tokenKey = tokenProp.GetString() ?? "anonymous_refresh";
                                    }
                                }
                            }
                            catch { }
                        }
                    }

                    return RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: tokenKey,
                        factory: _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 3,
                            Window = TimeSpan.FromMinutes(1),
                            QueueLimit = 0
                        });
                });
            });

            services.AddCors(options =>
            {
                options.AddPolicy("UiCorsPolicy", policy =>
                {
                    var allowedOrigins = configuration
                        .GetSection("Cors:AllowedOrigins")
                        .Get<string[]>()
                        ?? ["https://localhost:7153"];

                    policy
                        .WithOrigins(allowedOrigins)
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });

            return services;
        }
    }
}
