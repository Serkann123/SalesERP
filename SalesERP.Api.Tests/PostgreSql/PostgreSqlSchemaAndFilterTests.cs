using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using SalesERP.DTO.CategoryDto;
using SalesERP.DTO.CustomerDto;
using SalesERP.DTO.ProductDto;
using SalesERP.Entity.Concrete;
using SalesERP.Entity.Enum;

namespace SalesERP.Api.Tests.PostgreSql;

[Collection(PostgreSqlCollection.Name)]
public sealed class PostgreSqlSchemaAndFilterTests
{
    private readonly PostgreSqlApiFactory _factory;
    public PostgreSqlSchemaAndFilterTests(PostgreSqlApiFactory factory) => _factory = factory;

    [Fact]
    public async Task Migrations_CreateExpectedPostgreSqlSchema()
    {
        var pending = await _factory.DbAsync(db => db.Database.GetPendingMigrationsAsync());
        pending.Should().BeEmpty();
        var applied = await _factory.DbAsync(db => db.Database.GetAppliedMigrationsAsync());
        applied.Should().NotBeEmpty();
        await using var connection = new NpgsqlConnection(_factory.ConnectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand("select count(*) from information_schema.tables where table_schema='public'", connection);
        Convert.ToInt32(await command.ExecuteScalarAsync()).Should().BeGreaterThan(10);
    }

    [Fact]
    public async Task Database_EnforcesForeignKeys()
    {
        var action = () => _factory.DbAsync(async db =>
        {
            db.Products.Add(new Product { Name = Unique("FK"), Price = 1, CategoryId = int.MaxValue, Status = true });
            await db.SaveChangesAsync();
        });
        await action.Should().ThrowAsync<DbUpdateException>();
    }

    [Fact]
    public async Task RolePermission_CompositeKeyRejectsDuplicate()
    {
        var pair = await _factory.DbAsync(db => db.RolePermissions.AsNoTracking().Select(x => new { x.RoleId, x.PermissionId }).FirstAsync());
        var action = () => _factory.DbAsync(async db =>
        {
            db.RolePermissions.Add(new RolePermission { RoleId = pair.RoleId, PermissionId = pair.PermissionId });
            await db.SaveChangesAsync();
        });
        await action.Should().ThrowAsync<DbUpdateException>();
    }

    [Fact]
    public async Task CategoryCrud_UsesRealPostgreSqlAndSoftDelete()
    {
        using var client = await _factory.CreateAdminClientAsync();
        var name = Unique("PG-Kategori");
        (await client.PostAsJsonAsync("/api/Category", new CreateCategoryDto { Name = name, Description = " PostgreSQL " })).StatusCode.Should().Be(HttpStatusCode.OK);
        var id = await _factory.DbAsync(db => db.Categories.IgnoreQueryFilters().Where(x => x.Name == name).Select(x => x.CategoryId).SingleAsync());
        (await client.GetAsync($"/api/Category/{id}")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await client.PutAsJsonAsync("/api/Category", new UpdateCategoryDto { CategoryId = id, Name = name + "-G", Description = "güncel", Status = true })).StatusCode.Should().Be(HttpStatusCode.OK);
        (await client.DeleteAsync($"/api/Category/{id}")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await client.GetAsync($"/api/Category/{id}")).StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await _factory.DbAsync(db => db.Categories.IgnoreQueryFilters().SingleAsync(x => x.CategoryId == id))).Status.Should().BeFalse();
    }

    [Fact]
    public async Task CategoryDuplicate_AndPassiveReactivation_AreEnforced()
    {
        using var client = await _factory.CreateAdminClientAsync();
        var name = Unique("PG-Tekil");
        var dto = new CreateCategoryDto { Name = name, Description = "test" };
        (await client.PostAsJsonAsync("/api/Category", dto)).StatusCode.Should().Be(HttpStatusCode.OK);
        (await client.PostAsJsonAsync("/api/Category", dto)).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var id = await _factory.DbAsync(db => db.Categories.Where(x => x.Name == name).Select(x => x.CategoryId).SingleAsync());
        (await client.DeleteAsync($"/api/Category/{id}")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await client.PostAsJsonAsync("/api/Category", dto)).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _factory.DbAsync(db => db.Categories.SingleAsync(x => x.CategoryId == id))).Status.Should().BeTrue();
    }

    [Fact]
    public async Task CustomerPhone_IsNormalizedAndDuplicateIsRejected()
    {
        using var client = await _factory.CreateAdminClientAsync();
        var digits = "05" + Random.Shared.NextInt64(100000000, 999999999);
        var dto = new CreateCustomerDto { Name = Unique("Müşteri"), Phone = $"{digits[..4]} {digits[4..7]} {digits[7..9]} {digits[9..]}", Address = "Adres", City = "İstanbul", District = "Şişli", CustomerType = CustomerTypeEnum.Other };
        (await client.PostAsJsonAsync("/api/Customer", dto)).StatusCode.Should().Be(HttpStatusCode.OK);
        (await client.PostAsJsonAsync("/api/Customer", dto)).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await _factory.DbAsync(db => db.Customers.SingleAsync(x => x.Phone == digits))).Phone.Should().Be(digits);
    }

    [Fact]
    public async Task ProductCrud_ExecuteUpdateAndStockDeleteRule_WorkOnPostgreSql()
    {
        using var client = await _factory.CreateAdminClientAsync();
        var categoryId = await CreateCategoryAsync();
        var name = Unique("PG-Ürün");
        (await client.PostAsJsonAsync("/api/Product", new CreateProductDto { Name = name, Price = 19.95m, CategoryId = categoryId })).StatusCode.Should().Be(HttpStatusCode.OK);
        var id = await _factory.DbAsync(db => db.Products.Where(x => x.Name == name).Select(x => x.ProductId).SingleAsync());
        (await client.PutAsJsonAsync("/api/Product", new UpdateProductDto { ProductId = id, Name = name + "-G", Price = 29.95m, CategoryId = categoryId, Status = true })).StatusCode.Should().Be(HttpStatusCode.OK);
        (await client.DeleteAsync($"/api/Product/{id}")).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Gridify_NameContains_OrderAndPaging_WorkWithPostgreSql()
    {
        using var client = await _factory.CreateAdminClientAsync();
        var prefix = Unique("FILTER");
        for (var i = 0; i < 25; i++)
            (await client.PostAsJsonAsync("/api/Category", new CreateCategoryDto { Name = $"{prefix}-{i:00}" })).EnsureSuccessStatusCode();

        var first = await client.GetStringAsync($"/api/Category?filter=Name=*{Uri.EscapeDataString(prefix)}&orderBy=Name%20desc&page=1&pageSize=10");
        first.Should().Contain($"{prefix}-24").And.NotContain($"{prefix}-00");
        var third = await client.GetStringAsync($"/api/Category?filter=Name=*{Uri.EscapeDataString(prefix)}&orderBy=Name%20desc&page=3&pageSize=10");
        third.Should().Contain($"{prefix}-00");
        first.Should().Contain("\"totalCount\":25");
    }

    [Theory]
    [InlineData("page=0&pageSize=10")]
    [InlineData("page=-1&pageSize=10")]
    [InlineData("page=1&pageSize=101")]
    public async Task Gridify_InvalidPaging_IsSafelyNormalized(string query)
    {
        using var client = await _factory.CreateAdminClientAsync();

        var response = await client.GetAsync("/api/Category?" + query);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Gridify_InvalidColumn_ReturnsBadRequest()
    {
        using var client = await _factory.CreateAdminClientAsync();

        var response = await client.GetAsync(
            "/api/Category?filter=NotAColumn=x&page=1&pageSize=10");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task TurkishAndSpecialCharacterFilter_DoesNotFail()
    {
        using var client = await _factory.CreateAdminClientAsync();
        var name = "İçecek-Şeker-'" + Guid.NewGuid().ToString("N")[..8];
        (await client.PostAsJsonAsync("/api/Category", new CreateCategoryDto { Name = name })).EnsureSuccessStatusCode();
        var response = await client.GetAsync($"/api/Category?filter=Name=*{Uri.EscapeDataString("İçecek")}&page=1&pageSize=100");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.Content.ReadAsStringAsync()).Should().Contain("İçecek");
    }

    private async Task<int> CreateCategoryAsync() => await _factory.DbAsync(async db =>
    {
        var category = new Category { Name = Unique("Kategori"), Status = true };
        db.Categories.Add(category); await db.SaveChangesAsync(); return category.CategoryId;
    });

    private static string Unique(string prefix) => $"{prefix}-{Guid.NewGuid():N}";
}
