using System.Net;
using System.Text;

namespace SalesERP.Api.Tests.PostgreSql;

[Collection(PostgreSqlCollection.Name)]
public sealed class PostgreSqlMutationInputContractTests
{
    private readonly PostgreSqlApiFactory _factory;
    public PostgreSqlMutationInputContractTests(PostgreSqlApiFactory factory) => _factory = factory;

    public static IEnumerable<object[]> BodyEndpoints()
    {
        yield return ["POST", "/api/Category"];
        yield return ["PUT", "/api/Category"];
        yield return ["POST", "/api/Customer"];
        yield return ["PUT", "/api/Customer"];
        yield return ["POST", "/api/Product"];
        yield return ["PUT", "/api/Product"];
        yield return ["POST", "/api/ProductEntry"];
        yield return ["PUT", "/api/ProductEntry"];
        yield return ["POST", "/api/Invoice"];
        yield return ["PUT", "/api/Invoice"];
        yield return ["POST", "/api/Payment"];
        yield return ["PUT", "/api/Payment"];
        yield return ["POST", "/api/Installment"];
        yield return ["PUT", "/api/Installment"];
        yield return ["POST", "/api/Users"];
        yield return ["PUT", "/api/Users/1"];
        yield return ["POST", "/api/Roles"];
        yield return ["PUT", "/api/Roles/1"];
        yield return ["PUT", "/api/RolePermission/1"];
        yield return ["POST", "/api/Order/checkout"];
    }

    [Theory]
    [MemberData(nameof(BodyEndpoints))]
    public async Task EveryBodyMutation_MalformedJson_Returns400InsteadOfCrashing(string method, string route)
    {
        using var client = await _factory.CreateAdminClientAsync();
        using var request = new HttpRequestMessage(new HttpMethod(method), route)
        {
            Content = new StringContent("{ malformed-json", Encoding.UTF8, "application/json")
        };

        using var response = await client.SendAsync(request);
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest,
            $"{method} {route} bozuk JSON aldığında kontrollü validation yanıtı vermelidir");
    }

    public static IEnumerable<object[]> MissingIdMutations()
    {
        yield return ["DELETE", "/api/Category/2147483647"];
        yield return ["DELETE", "/api/Customer/2147483647"];
        yield return ["DELETE", "/api/Product/2147483647"];
        yield return ["DELETE", "/api/ProductEntry/2147483647"];
        yield return ["DELETE", "/api/Invoice/2147483647"];
        yield return ["DELETE", "/api/Payment/2147483647"];
        yield return ["DELETE", "/api/Installment/2147483647"];
        yield return ["DELETE", "/api/Users/2147483647"];
        yield return ["DELETE", "/api/Roles/2147483647"];
        yield return ["POST", "/api/Order/2147483647/confirm"];
        yield return ["POST", "/api/Order/2147483647/cancel"];
        yield return ["POST", "/api/Order/2147483647/ship"];
        yield return ["POST", "/api/Order/2147483647/deliver"];
        yield return ["POST", "/api/Restore/category/2147483647"];
    }

    [Theory]
    [MemberData(nameof(MissingIdMutations))]
    public async Task EveryIdMutation_MissingRecord_ReturnsControlled4xx(string method, string route)
    {
        using var client = await _factory.CreateAdminClientAsync();
        using var response = await client.SendAsync(new HttpRequestMessage(new HttpMethod(method), route));
        ((int)response.StatusCode).Should().BeInRange(400, 499,
            $"{method} {route} bulunmayan kayıtta 500 üretmemelidir");
    }
}
