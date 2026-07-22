using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace SalesERP.Api.Tests.PostgreSql;

[Collection(PostgreSqlCollection.Name)]
public sealed class PostgreSqlAllEndpointManifestTests
{
    private readonly PostgreSqlApiFactory _factory;
    public PostgreSqlAllEndpointManifestTests(PostgreSqlApiFactory factory) => _factory = factory;

    public static IEnumerable<object[]> ProtectedEndpoints()
    {
        foreach (var item in Manifest().Where(x => !x.Route.StartsWith("api/auth/", StringComparison.OrdinalIgnoreCase)))
            yield return new object[] { item.Method, Materialize(item.Route) };
    }

    public static IEnumerable<object[]> PermissionProtectedEndpoints()
    {
        foreach (var item in Manifest().Where(x =>
                     !x.Route.StartsWith("api/auth/", StringComparison.OrdinalIgnoreCase) &&
                     !x.Route.StartsWith("api/Lookup/", StringComparison.OrdinalIgnoreCase)))
            yield return new object[] { item.Method, Materialize(item.Route) };
    }

    [Theory]
    [MemberData(nameof(ProtectedEndpoints))]
    public async Task EveryProtectedEndpoint_RejectsAnonymousRequest(string method, string route)
    {
        using var request = new HttpRequestMessage(new HttpMethod(method), "/" + route);
        if (method is "POST" or "PUT") request.Content = JsonContent.Create(new { });
        using var response = await _factory.CreateClient().SendAsync(request);
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized, $"{method} /{route} korumalı olmalıdır");
    }

    [Theory]
    [MemberData(nameof(PermissionProtectedEndpoints))]
    public async Task EveryProtectedEndpoint_RejectsAuthenticatedUserWithoutPermission(string method, string route)
    {
        using var client = await _factory.CreateLimitedClientAsync();
        using var request = new HttpRequestMessage(new HttpMethod(method), "/" + route);
        if (method is "POST" or "PUT") request.Content = JsonContent.Create(new { });
        using var response = await client.SendAsync(request);
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden,
            $"{method} /{route} ilgili permission olmadan çalışmamalıdır");
    }

    [Fact]
    public async Task RuntimeRouteTable_ExactlyMatchesAuditedEndpointManifest()
    {
        _ = _factory.CreateClient();
        var source = _factory.Services.GetRequiredService<EndpointDataSource>();
        var actual = source.Endpoints.OfType<RouteEndpoint>()
            .SelectMany(endpoint => endpoint.Metadata.GetMetadata<HttpMethodMetadata>()?.HttpMethods
                .Select(method => Key(method, endpoint.RoutePattern.RawText!)) ?? [])
            .Where(x => x.Contains(" api/", StringComparison.OrdinalIgnoreCase))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var expected = Manifest().Select(x => Key(x.Method, x.Route)).ToHashSet(StringComparer.OrdinalIgnoreCase);
        actual.Should().BeEquivalentTo(expected,
            "eklenen veya kaldırılan her API endpointi test manifestinde açıkça denetlenmelidir");
    }

    [Theory]
    [InlineData("login")]
    [InlineData("refresh")]
    [InlineData("revoke")]
    public async Task EveryAnonymousAuthEndpoint_IsMappedAndValidatesBody(string action)
    {
        var response = await _factory.CreateClient().PostAsJsonAsync("/api/auth/" + action, new { });
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    private static string Key(string method, string route) => $"{method.ToUpperInvariant()} {route.TrimStart('/')}";
    private static string Materialize(string route) => route
        .Replace("{id:int}", "1", StringComparison.OrdinalIgnoreCase)
        .Replace("{id}", "1", StringComparison.OrdinalIgnoreCase)
        .Replace("{roleId:int}", "1", StringComparison.OrdinalIgnoreCase)
        .Replace("{entityType}", "category", StringComparison.OrdinalIgnoreCase);

    private static IReadOnlyList<(string Method, string Route)> Manifest() =>
    [
        ("GET","api/Category"),("GET","api/Category/{id}"),("POST","api/Category"),("PUT","api/Category"),("DELETE","api/Category/{id:int}"),
        ("GET","api/Customer"),("GET","api/Customer/{id}"),("POST","api/Customer"),("PUT","api/Customer"),("DELETE","api/Customer/{id}"),
        ("GET","api/Product"),("GET","api/Product/{id}"),("POST","api/Product"),("PUT","api/Product"),("DELETE","api/Product/{id}"),
        ("GET","api/ProductEntry"),("GET","api/ProductEntry/{id}"),("POST","api/ProductEntry"),("PUT","api/ProductEntry"),("DELETE","api/ProductEntry/{id}"),
        ("GET","api/Invoice"),("GET","api/Invoice/{id}"),("POST","api/Invoice"),("PUT","api/Invoice"),("DELETE","api/Invoice/{id}"),
        ("GET","api/Payment"),("GET","api/Payment/{id}"),("POST","api/Payment"),("PUT","api/Payment"),("DELETE","api/Payment/{id}"),
        ("GET","api/Installment"),("GET","api/Installment/{id}"),("POST","api/Installment"),("PUT","api/Installment"),("DELETE","api/Installment/{id}"),
        ("GET","api/Users"),("GET","api/Users/{id:int}"),("POST","api/Users"),("PUT","api/Users/{id:int}"),("DELETE","api/Users/{id:int}"),
        ("GET","api/Roles"),("GET","api/Roles/options"),("GET","api/Roles/{id:int}"),("POST","api/Roles"),("PUT","api/Roles/{id:int}"),("DELETE","api/Roles/{id:int}"),
        ("GET","api/RolePermission"),("GET","api/RolePermission/{roleId:int}"),("PUT","api/RolePermission/{roleId:int}"),
        ("GET","api/Order"),("GET","api/Order/{id:int}"),("POST","api/Order/checkout"),("POST","api/Order/{id:int}/confirm"),("POST","api/Order/{id:int}/cancel"),("POST","api/Order/{id:int}/ship"),("POST","api/Order/{id:int}/deliver"),
        ("GET","api/OrderDetail"),("GET","api/OrderDetail/{id:int}"),
        ("GET","api/StockMovement"),("GET","api/StockMovement/{id:int}"),
        ("GET","api/Inventory/consistency"),
        ("GET","api/Restore"),("POST","api/Restore/{entityType}/{id:int}"),
        ("GET","api/Lookup/product/categories"),("GET","api/Lookup/order/customers"),("GET","api/Lookup/order/users"),
        ("GET","api/Lookup/installment/invoices"),("GET","api/Lookup/payment/invoices"),("GET","api/Lookup/invoice/orders"),
        ("GET","api/Lookup/order-detail/orders"),("GET","api/Lookup/order-detail/products"),("GET","api/Lookup/product-entry/products"),
        ("GET","api/Lookup/stock-movement/products"),("GET","api/Lookup/users/roles"),
        ("POST","api/auth/login"),("POST","api/auth/refresh"),("POST","api/auth/revoke")
    ];
}
