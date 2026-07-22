using System.Net;
using SalesERP.Api.Tests.Infrastructure;

namespace SalesERP.Api.Tests.Security;

public sealed class ForbiddenEndpointTests : IClassFixture<SalesErpApiFactory>
{
    private readonly SalesErpApiFactory _factory;
    public ForbiddenEndpointTests(SalesErpApiFactory factory) => _factory = factory;

    [Theory]
    [InlineData("GET", "/api/Category")]
    [InlineData("POST", "/api/Category")]
    [InlineData("GET", "/api/Product")]
    [InlineData("GET", "/api/Customer")]
    [InlineData("GET", "/api/Order")]
    [InlineData("POST", "/api/Order/1/confirm")]
    [InlineData("GET", "/api/OrderDetail")]
    [InlineData("GET", "/api/Invoice")]
    [InlineData("GET", "/api/Payment")]
    [InlineData("GET", "/api/Installment")]
    [InlineData("GET", "/api/ProductEntry")]
    [InlineData("GET", "/api/StockMovement")]
    [InlineData("GET", "/api/Users")]
    [InlineData("GET", "/api/Roles")]
    [InlineData("GET", "/api/RolePermission")]
    [InlineData("GET", "/api/Restore")]
    public async Task AuthenticatedButUnauthorizedUser_Returns403(string method, string path)
    {
        using var client = _factory.CreateForbiddenClient();
        var response = await client.SendAsync(new HttpRequestMessage(new HttpMethod(method), path));
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
