using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SalesERP.Api.Authentication;
using SalesERP.DataAccess.Concrete;
using SalesERP.Entity.Concrete;
using System.Net.Http.Json;
using Testcontainers.PostgreSql;

namespace SalesERP.Api.Tests.PostgreSql;

public sealed class PostgreSqlApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private const string TestUser = "docker-test-admin";
    private const string TestPassword = "DockerTest!12345";
    private const string LimitedUser = "docker-test-limited";
    private const string LimitedRole = "DockerLimited";
    private readonly PostgreSqlContainer _postgres =
    new PostgreSqlBuilder()
        .WithImage("postgres:16-alpine")
        .WithDatabase("saleserp_tests")
        .WithUsername("saleserp")
        .WithPassword("saleserp_test_password")
        .Build();

    public string ConnectionString => _postgres.GetConnectionString();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:DefaultConnection", ConnectionString);
        builder.UseSetting("Jwt:Issuer", "SalesERP.PostgreSql.Tests");
        builder.UseSetting("Jwt:Audience", "SalesERP.PostgreSql.Tests");
        builder.UseSetting("Jwt:SigningKey", "postgres-test-signing-key-at-least-32-characters");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<SalesERPContext>>();
            services.RemoveAll<SalesERPContext>();
            services.AddDbContext<SalesERPContext>(options => options
                .UseNpgsql(ConnectionString)
                .UseSnakeCaseNamingConvention());
        });
    }

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();
        _ = CreateClient();

        await using var scope = Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SalesERPContext>();
        await db.Database.MigrateAsync();

        var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<AppRole>>();
        if (!await roles.RoleExistsAsync("Admin"))
            (await roles.CreateAsync(new AppRole { Name = "Admin", Status = true })).Succeeded.Should().BeTrue();

        var user = await users.FindByNameAsync(TestUser);
        if (user is null)
        {
            user = new AppUser
            {
                UserName = TestUser,
                Email = "docker-tests@saleserp.local",
                Name = "Docker",
                Surname = "Test",
                Status = true,
                EmailConfirmed = true
            };
            (await users.CreateAsync(user, TestPassword)).Succeeded.Should().BeTrue();
            (await users.AddToRoleAsync(user, "Admin")).Succeeded.Should().BeTrue();
        }

        if (!await roles.RoleExistsAsync(LimitedRole))
            (await roles.CreateAsync(new AppRole { Name = LimitedRole, Status = true })).Succeeded.Should().BeTrue();

        var limited = await users.FindByNameAsync(LimitedUser);
        if (limited is null)
        {
            limited = new AppUser
            {
                UserName = LimitedUser,
                Email = "docker-limited@saleserp.local",
                Name = "Docker",
                Surname = "Limited",
                Status = true,
                EmailConfirmed = true
            };
            (await users.CreateAsync(limited, TestPassword)).Succeeded.Should().BeTrue();
            (await users.AddToRoleAsync(limited, LimitedRole)).Succeeded.Should().BeTrue();
        }
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        await _postgres.DisposeAsync();
    }

    public async Task<HttpClient> CreateAdminClientAsync()
    {
        var client = CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });

        var token = await ServiceAsync(async services =>
        {
            var userManager =
                services.GetRequiredService<UserManager<AppUser>>();

            var tokenService =
                services.GetRequiredService<IAuthTokenService>();

            var user = await userManager.FindByNameAsync(TestUser);

            user.Should().NotBeNull(
                "Docker test Admin kullanıcısı oluşturulmuş olmalıdır.");

            return await tokenService.CreateTokenPairAsync(
                user!,
                rememberMe: false,
                CancellationToken.None);
        });

        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue(
                "Bearer",
                token.AccessToken);

        return client;
    }

    public async Task<HttpClient> CreateLimitedClientAsync()
    {
        var client = CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });
        var token = await ServiceAsync(async services =>
        {
            var users = services.GetRequiredService<UserManager<AppUser>>();
            var tokens = services.GetRequiredService<IAuthTokenService>();
            var user = await users.FindByNameAsync(LimitedUser);
            user.Should().NotBeNull();
            return await tokens.CreateTokenPairAsync(user!, false, CancellationToken.None);
        });
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token.AccessToken);
        return client;
    }

    public async Task<T> DbAsync<T>(Func<SalesERPContext, Task<T>> action)
    {
        await using var scope = Services.CreateAsyncScope();
        return await action(scope.ServiceProvider.GetRequiredService<SalesERPContext>());
    }

    public async Task DbAsync(Func<SalesERPContext, Task> action)
    {
        await using var scope = Services.CreateAsyncScope();
        await action(scope.ServiceProvider.GetRequiredService<SalesERPContext>());
    }

    public async Task<T> ServiceAsync<T>(Func<IServiceProvider, Task<T>> action)
    {
        await using var scope = Services.CreateAsyncScope();
        return await action(scope.ServiceProvider);
    }
}
