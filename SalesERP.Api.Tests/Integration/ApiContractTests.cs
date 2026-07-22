using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Api.Tests.Infrastructure;
using SalesERP.DTO.CategoryDto;

namespace SalesERP.Api.Tests.Integration;

public sealed class ApiContractTests : IClassFixture<SalesErpApiFactory>
{
    private readonly SalesErpApiFactory _factory;
    public ApiContractTests(SalesErpApiFactory factory) => _factory = factory;

    [Theory]
    [InlineData("/api/Category")]
    [InlineData("/api/Product")]
    [InlineData("/api/Customer")]
    [InlineData("/api/Order")]
    [InlineData("/api/Invoice")]
    [InlineData("/api/Payment")]
    [InlineData("/api/Installment")]
    [InlineData("/api/ProductEntry")]
    [InlineData("/api/StockMovement")]
    [InlineData("/api/Users")]
    [InlineData("/api/Roles")]
    [InlineData("/api/RolePermission")]
    [InlineData("/api/Restore")]
    public async Task ProtectedEndpoints_WithoutToken_Return401(string path)
    {
        var response = await _factory.CreateClient(new() { BaseAddress = new Uri("https://localhost") }).GetAsync(path);
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Category_WithAuthentication_ReturnsPagedContract()
    {
        var response = await _factory.CreateAuthenticatedClient().GetAsync("/api/Category?page=1&pageSize=10");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var json = await response.Content.ReadAsStringAsync();
        json.Should().Contain("data").And.Contain("totalCount");
    }

    [Fact]
    public async Task UnknownEntityId_Returns404()
    {
        var response = await _factory.CreateAuthenticatedClient().GetAsync("/api/Category/2147483647");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task InvalidCreateBody_ReturnsValidationProblem()
    {
        var response = await _factory.CreateAuthenticatedClient().PostAsJsonAsync(
            "/api/Category", new CreateCategoryDto { Name = "<script>" });
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/problem+json");
        (await response.Content.ReadFromJsonAsync<ValidationProblemDetails>())!.Errors.Should().ContainKey("Name");
    }

    [Fact]
    public async Task UnsupportedRestoreType_Returns400()
    {
        var response = await _factory.CreateAuthenticatedClient().PostAsync("/api/Restore/not-an-entity/1", null);
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task InvalidRestoreId_Returns400()
    {
        var response = await _factory.CreateAuthenticatedClient().PostAsync("/api/Restore/category/0", null);
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
