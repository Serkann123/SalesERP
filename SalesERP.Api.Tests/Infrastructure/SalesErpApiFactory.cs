using System.Reflection;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SalesERP.DataAccess.Concrete;
using SalesERP.Shared.Authorization;

namespace SalesERP.Api.Tests.Infrastructure;

public sealed class SalesErpApiFactory
    : WebApplicationFactory<Program>
{
    private readonly string _databaseName =
        $"saleserp-api-{Guid.NewGuid()}";

    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.UseSetting(
            "Jwt:Issuer",
            "SalesERP.Tests");

        builder.UseSetting(
            "Jwt:Audience",
            "SalesERP.Tests");

        builder.UseSetting(
            "Jwt:SigningKey",
            "test-only-signing-key-at-least-32-characters-long");

        builder.UseSetting(
            "ConnectionStrings:DefaultConnection",
            "Host=unused;Database=unused;" +
            "Username=unused;Password=unused");

        builder.ConfigureServices(services =>
        {
            var oldDbRegistrations = services
                .Where(service =>
                    service.ServiceType.FullName?
                        .Contains(
                            "IDbContextOptionsConfiguration",
                            StringComparison.Ordinal) == true)
                .ToList();

            foreach (var registration
                     in oldDbRegistrations)
            {
                services.Remove(registration);
            }

            services.RemoveAll<
                DbContextOptions<SalesERPContext>>();

            services.RemoveAll<SalesERPContext>();

            services.AddDbContext<SalesERPContext>(
                options =>
                    options.UseInMemoryDatabase(
                        _databaseName));

            services.RemoveAll<
                IAuthorizationPolicyProvider>();

            services.AddAuthorization(options =>
            {
                foreach (var permission
                         in PermissionNames())
                {
                    options.AddPolicy(
                        permission,
                        policy =>
                        {
                            policy
                                .RequireAuthenticatedUser();

                            policy.RequireAssertion(
                                authorizationContext =>
                                {
                                    if (authorizationContext.Resource
                                        is not HttpContext httpContext)
                                    {
                                        return true;
                                    }

                                    return !httpContext.Request
                                        .Headers
                                        .ContainsKey(
                                            TestAuthHandler
                                                .DenyHeader);
                                });
                        });
                }
            });

            services
                .AddAuthentication(options =>
                {
                    options
                        .DefaultAuthenticateScheme =
                        TestAuthHandler.Scheme;

                    options
                        .DefaultChallengeScheme =
                        TestAuthHandler.Scheme;

                    options
                        .DefaultForbidScheme =
                        TestAuthHandler.Scheme;
                })
                .AddScheme<
                    AuthenticationSchemeOptions,
                    TestAuthHandler>(
                    TestAuthHandler.Scheme,
                    _ =>
                    {
                    });

            using var provider =
                services.BuildServiceProvider();

            using var scope =
                provider.CreateScope();

            var database =
                scope.ServiceProvider
                    .GetRequiredService<
                        SalesERPContext>();

            database.Database.EnsureCreated();
        });
    }

    public HttpClient CreateAuthenticatedClient()
    {
        var client = CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress =
                    new Uri("https://localhost")
            });

        client.DefaultRequestHeaders.Add(
            TestAuthHandler.Header,
            "1");

        return client;
    }

    public HttpClient CreateForbiddenClient()
    {
        var client =
            CreateAuthenticatedClient();

        client.DefaultRequestHeaders.Add(
            TestAuthHandler.DenyHeader,
            "1");

        return client;
    }

    public async Task<T> ExecuteDbAsync<T>(
        Func<SalesERPContext, Task<T>> action)
    {
        // Test sunucusunu ve gerçek test
        // service provider'ýný baþlatýr.
        _ = CreateClient();

        await using var scope =
            Services.CreateAsyncScope();

        var database =
            scope.ServiceProvider
                .GetRequiredService<
                    SalesERPContext>();

        await database.Database
            .EnsureCreatedAsync();

        return await action(database);
    }

    private static IEnumerable<string>
        PermissionNames()
    {
        return typeof(AppPermissions)
            .GetNestedTypes(
                BindingFlags.Public)
            .SelectMany(type =>
                type.GetFields(
                    BindingFlags.Public |
                    BindingFlags.Static))
            .Where(field =>
                field.FieldType ==
                typeof(string))
            .Select(field =>
                (string)field.GetValue(null)!)
            .Distinct(
                StringComparer.Ordinal);
    }
}

internal sealed class TestAuthHandler
    : AuthenticationHandler<
        AuthenticationSchemeOptions>
{
    public const string Scheme =
        "SalesERP-Test";

    public const string Header =
        "X-Test-Authenticated";

    public const string DenyHeader =
        "X-Test-Deny-Permissions";

    public TestAuthHandler(
        IOptionsMonitor<
            AuthenticationSchemeOptions>
            options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : base(
            options,
            logger,
            encoder)
    {
    }

    protected override Task<AuthenticateResult>
        HandleAuthenticateAsync()
    {
        if (!Request.Headers.ContainsKey(
                Header))
        {
            return Task.FromResult(
                AuthenticateResult.NoResult());
        }

        var claims = new[]
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                "1"),

            new Claim(
                ClaimTypes.Name,
                "integration-test")
        };

        var identity =
            new ClaimsIdentity(
                claims,
                Scheme);

        var principal =
            new ClaimsPrincipal(identity);

        var ticket =
            new AuthenticationTicket(
                principal,
                Scheme);

        return Task.FromResult(
            AuthenticateResult.Success(ticket));
    }
}