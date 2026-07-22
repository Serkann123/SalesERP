using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SalesERP.Api.Authentication;
using SalesERP.DataAccess.Concrete;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;

namespace SalesERP.Api.Tests.PostgreSql;

[Collection(PostgreSqlCollection.Name)]
public sealed class PostgreSqlAuthenticationAndPermissionTests
{
    private readonly PostgreSqlApiFactory _factory;
    public PostgreSqlAuthenticationAndPermissionTests(PostgreSqlApiFactory factory) => _factory = factory;

    [Fact]
    public async Task Login_CreatesSignedJwtAndHashedRefreshToken()
    {
        var (client, user, password) = await CreateUserAsync("Admin");
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(user.UserName!, password, false));
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var pair = await response.Content.ReadFromJsonAsync<TokenResponse>();
        pair!.AccessToken.Should().NotBeNullOrWhiteSpace();
        pair.RefreshToken.Should().NotBeNullOrWhiteSpace();
        new JwtSecurityTokenHandler().ReadJwtToken(pair.AccessToken).Claims.Should().Contain(x => x.Type == "sst");
        var rows = await _factory.DbAsync(db => db.RefreshTokens.Where(x => x.UserId == user.Id).ToListAsync());
        rows.Should().ContainSingle();
        rows[0].TokenHash.Should().NotBe(pair.RefreshToken).And.HaveLength(64);
    }

    [Fact]
    public async Task Login_WrongPasswordAndUnknownUser_ReturnSameUnauthorizedContract()
    {
        var client = _factory.CreateClient();
        var a = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest("does-not-exist-" + Guid.NewGuid(), "Wrong!123", false));
        var b = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest("admin", "Wrong!123", false));
        a.StatusCode.Should().Be(HttpStatusCode.Unauthorized).And.Be(b.StatusCode);
        (await a.Content.ReadAsStringAsync()).Should().Be(await b.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Refresh_RotatesToken_AndReuseRevokesFamily()
    {
        var (client, user, password) = await CreateUserAsync("Admin");
        var login = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(user.UserName!, password, false));
        var first = await login.Content.ReadFromJsonAsync<TokenResponse>();
        var rotatedResponse = await client.PostAsJsonAsync("/api/auth/refresh", new RefreshRequest(first!.RefreshToken));
        rotatedResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var second = await rotatedResponse.Content.ReadFromJsonAsync<TokenResponse>();
        second!.RefreshToken.Should().NotBe(first.RefreshToken);
        (await client.PostAsJsonAsync("/api/auth/refresh", new RefreshRequest(first.RefreshToken))).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await client.PostAsJsonAsync("/api/auth/refresh", new RefreshRequest(second.RefreshToken))).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Revoke_MakesRefreshTokenUnusable()
    {
        var (client, user, password) = await CreateUserAsync("Admin");
        var login = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(user.UserName!, password, false));
        var pair = await login.Content.ReadFromJsonAsync<TokenResponse>();
        (await client.PostAsJsonAsync("/api/auth/revoke", new RevokeRequest(pair!.RefreshToken))).StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await client.PostAsJsonAsync("/api/auth/refresh", new RefreshRequest(pair.RefreshToken))).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task TamperedJwt_IsRejected()
    {
        using var client = await _factory.CreateAdminClientAsync();
        var token = client.DefaultRequestHeaders.Authorization!.Parameter!;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token[..^1] + (token[^1] == 'a' ? 'b' : 'a'));
        (await client.GetAsync("/api/Category?page=1&pageSize=10")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task DeactivatedUser_ExistingJwtIsRejected()
    {
        var (plain, user, password) = await CreateUserAsync("Admin");
        var login = await plain.PostAsJsonAsync("/api/auth/login", new LoginRequest(user.UserName!, password, false));
        var token = (await login.Content.ReadFromJsonAsync<TokenResponse>())!.AccessToken;
        await _factory.DbAsync(async db =>
        {
            await db.Users.Where(x => x.Id == user.Id).ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, false));
        });
        plain.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        (await plain.GetAsync("/api/Category?page=1&pageSize=10")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Permission_IsReadFromRealRolePermissionTables()
    {
        var (client, user, _) = await CreateUserAsync("PgLimitedRole");
        var token = await _factory.ServiceAsync(async services =>
        {
            var tokens = services.GetRequiredService<IAuthTokenService>();
            return await tokens.CreateTokenPairAsync(user, false, default);
        });
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);
        (await client.GetAsync("/api/Category?page=1&pageSize=10")).StatusCode.Should().Be(HttpStatusCode.Forbidden);

        await _factory.DbAsync(async db =>
        {
            var roleId = await db.Roles.Where(x => x.Name == "PgLimitedRole").Select(x => x.Id).SingleAsync();
            var permissionId = await db.Permissions.Where(x => x.Name == AppPermissions.Category.Read).Select(x => x.PermissionId).SingleAsync();
            db.RolePermissions.Add(new RolePermission { RoleId = roleId, PermissionId = permissionId });
            await db.SaveChangesAsync();
        });
        (await client.GetAsync("/api/Category?page=1&pageSize=10")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await client.PostAsJsonAsync("/api/Category", new { name = "forbidden" })).StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task LoginRateLimit_IsPartitionedAndReturns429()
    {
        var client = _factory.CreateClient();
        var username = "rate-" + Guid.NewGuid().ToString("N");
        HttpResponseMessage? last = null;
        for (var i = 0; i < 6; i++)
            last = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(username, "Wrong!123", false));
        last!.StatusCode.Should().Be(HttpStatusCode.TooManyRequests);
        var other = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(username + "-other", "Wrong!123", false));
        other.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    private async Task<(HttpClient Client, AppUser User, string Password)> CreateUserAsync(string roleName)
    {
        var password = "RealPg!12345";
        var user = await _factory.ServiceAsync(async services =>
        {
            var users = services.GetRequiredService<UserManager<AppUser>>();
            var roles = services.GetRequiredService<RoleManager<AppRole>>();
            if (!await roles.RoleExistsAsync(roleName))
                (await roles.CreateAsync(new AppRole { Name = roleName, Status = true })).Succeeded.Should().BeTrue();
            var value = new AppUser { UserName = "pg-" + Guid.NewGuid().ToString("N"), Email = Guid.NewGuid().ToString("N") + "@test.local", Name = "PG", Surname = "User", Status = true };
            (await users.CreateAsync(value, password)).Succeeded.Should().BeTrue();
            (await users.AddToRoleAsync(value, roleName)).Succeeded.Should().BeTrue();
            return value;
        });
        return (_factory.CreateClient(), user, password);
    }
}
