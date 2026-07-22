using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using SalesERP.DTO.PermissionDto;
using SalesERP.DTO.RolesDto;
using SalesERP.DTO.UserDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Tests.PostgreSql;

[Collection(PostgreSqlCollection.Name)]
public sealed class PostgreSqlUserRolePermissionEndpointTests
{
    private readonly PostgreSqlApiFactory _factory;
    public PostgreSqlUserRolePermissionEndpointTests(PostgreSqlApiFactory factory) => _factory = factory;

    [Fact]
    public async Task Role_AllSixEndpoints_CreateReadOptionsUpdateDeleteAndValidation()
    {
        using var client = await _factory.CreateAdminClientAsync();
        var name = "PG-ROLE-" + Guid.NewGuid().ToString("N");
        (await client.PostAsJsonAsync("/api/Roles", new CreateRoleDto { Name = name, Description = "ilk" })).StatusCode.Should().Be(HttpStatusCode.Created);
        (await client.PostAsJsonAsync("/api/Roles", new CreateRoleDto { Name = name, Description = "tekrar" })).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var id = await _factory.DbAsync(db => db.Roles.Where(x => x.Name == name).Select(x => x.Id).SingleAsync());
        (await client.GetAsync("/api/Roles?page=1&pageSize=10")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await client.GetAsync("/api/Roles/options")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await client.GetAsync($"/api/Roles/{id}")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await client.PutAsJsonAsync($"/api/Roles/{id + 1}", new UpdateRoleDto { Id = id, Name = name, Description = "x", Status = true })).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await client.PutAsJsonAsync($"/api/Roles/{id}", new UpdateRoleDto { Id = id, Name = name + "-UP", Description = "güncel", Status = true })).StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await client.DeleteAsync($"/api/Roles/{id}")).StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await _factory.DbAsync(db => db.Roles.IgnoreQueryFilters().SingleAsync(x => x.Id == id))).Status.Should().BeFalse();
        (await client.GetAsync("/api/Roles/0")).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await client.GetAsync("/api/Roles/2147483647")).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task User_AllFiveEndpoints_CreateReadUpdateDeleteDuplicateAndMismatch()
    {
        using var client = await _factory.CreateAdminClientAsync();
        var role = "PG-USER-ROLE-" + Guid.NewGuid().ToString("N");
        (await client.PostAsJsonAsync("/api/Roles", new CreateRoleDto { Name = role })).StatusCode.Should().Be(HttpStatusCode.Created);
        var username = "pg" + Guid.NewGuid().ToString("N")[..12];
        var email = username + "@test.local";
        var create = new CreateUserDto { Name = "Test", Surname = "Kullanıcı", UserName = username, Email = email, Password = "Strong!12345", PhoneNumber = "05551234567", RoleName = role };
        var created = await client.PostAsJsonAsync("/api/Users", create);
        created.StatusCode.Should().Be(HttpStatusCode.Created);
        (await client.PostAsJsonAsync("/api/Users", create)).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var id = await _factory.DbAsync(db => db.Users.Where(x => x.UserName == username).Select(x => x.Id).SingleAsync());
        (await client.GetAsync("/api/Users?page=1&pageSize=10")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await client.GetAsync($"/api/Users/{id}")).StatusCode.Should().Be(HttpStatusCode.OK);
        var update = new UpdateUserDto { Id = id, Name = "PG2", Surname = "Kullanıcı2", UserName = username + "x", Email = "x" + email, PhoneNumber = "05559876543", RoleName = role, Status = true };
        (await client.PutAsJsonAsync($"/api/Users/{id + 1}", update)).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await client.PutAsJsonAsync($"/api/Users/{id}", update)).StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await client.DeleteAsync($"/api/Users/{id}")).StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await _factory.DbAsync(db => db.Users.IgnoreQueryFilters().SingleAsync(x => x.Id == id))).Status.Should().BeFalse();
        (await client.GetAsync("/api/Users/0")).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await client.GetAsync("/api/Users/2147483647")).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task RolePermission_AllThreeEndpoints_ReadUpdateReplaceRejectInvalidAndProtectAdmin()
    {
        using var client = await _factory.CreateAdminClientAsync();
        var roleName = "PG-PERM-" + Guid.NewGuid().ToString("N");
        (await client.PostAsJsonAsync("/api/Roles", new CreateRoleDto { Name = roleName })).EnsureSuccessStatusCode();
        var roleId = await _factory.DbAsync(db => db.Roles.Where(x => x.Name == roleName).Select(x => x.Id).SingleAsync());
        var permissionIds = await _factory.DbAsync(db => db.Permissions.OrderBy(x => x.PermissionId).Select(x => x.PermissionId).Take(3).ToListAsync());
        (await client.GetAsync("/api/RolePermission")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await client.GetAsync($"/api/RolePermission/{roleId}")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await client.PutAsJsonAsync($"/api/RolePermission/{roleId}", new UpdateRolePermissionDto { PermissionIds = permissionIds })).StatusCode.Should().Be(HttpStatusCode.OK);
        var stored = await _factory.DbAsync(db => db.RolePermissions.Where(x => x.RoleId == roleId).Select(x => x.PermissionId).OrderBy(x => x).ToListAsync());
        stored.Should().Equal(permissionIds.OrderBy(x => x));
        (await client.PutAsJsonAsync($"/api/RolePermission/{roleId}", new UpdateRolePermissionDto { PermissionIds = [int.MaxValue] })).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await client.GetAsync("/api/RolePermission/2147483647")).StatusCode.Should().Be(HttpStatusCode.NotFound);
        var adminId = await _factory.DbAsync(db => db.Roles.Where(x => x.Name == "Admin").Select(x => x.Id).SingleAsync());
        (await client.PutAsJsonAsync($"/api/RolePermission/{adminId}", new UpdateRolePermissionDto { PermissionIds = [] })).StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
