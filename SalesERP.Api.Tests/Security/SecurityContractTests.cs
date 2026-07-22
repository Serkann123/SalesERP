using System.Net;
using System.Net.Http.Json;
using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using SalesERP.Api.Controllers;
using SalesERP.Api.Tests.Infrastructure;

namespace SalesERP.Api.Tests.Security;

public sealed class SecurityContractTests : IClassFixture<SalesErpApiFactory>
{
    private readonly SalesErpApiFactory _factory;
    public SecurityContractTests(SalesErpApiFactory factory) => _factory = factory;

    [Fact]
    public void EveryControllerExceptAuth_HasAuthorizationAtClassOrEveryAction()
    {
        var controllers = typeof(AuthController).Assembly.GetTypes()
            .Where(t => !t.IsAbstract && typeof(ControllerBase).IsAssignableFrom(t) && t != typeof(AuthController));

        foreach (var controller in controllers)
        {
            var classAuthorized = controller.GetCustomAttributes<AuthorizeAttribute>(true).Any();
            var publicActions = controller.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
                .Where(m => m.GetCustomAttributes<HttpMethodAttribute>(true).Any() || m.GetBaseDefinition().DeclaringType != m.DeclaringType);
            (classAuthorized || publicActions.All(m => m.GetCustomAttributes<AuthorizeAttribute>(true).Any()))
                .Should().BeTrue($"{controller.Name} korumasiz endpoint birakmamalidir");
        }
    }

    [Fact]
    public async Task ApiResponses_ContainSecurityHeaders()
    {
        var response = await _factory.CreateAuthenticatedClient().GetAsync("/api/Category");
        response.Headers.GetValues("X-Content-Type-Options").Should().ContainSingle("nosniff");
        response.Headers.GetValues("X-Frame-Options").Should().ContainSingle("DENY");
        response.Headers.GetValues("Referrer-Policy").Should().ContainSingle("no-referrer");
        response.Headers.GetValues("Content-Security-Policy").Single().Should().Contain("default-src 'none'");
    }

    [Fact]
    public async Task MalformedJson_DoesNotExposeStackTrace()
    {
        var client = _factory.CreateAuthenticatedClient();
        var response = await client.PostAsync("/api/Category", new StringContent("{not-json", System.Text.Encoding.UTF8, "application/json"));
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await response.Content.ReadAsStringAsync()).Should().NotContain("System.").And.NotContain(" at SalesERP");
    }

    [Fact]
    public async Task LoginUserEnumeration_ReturnsSameStatusAndMessage()
    {
        var client = _factory.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
        var a = await client.PostAsJsonAsync("/api/auth/login", new { userName = "missing-user", password = "Wrong1!", rememberMe = false });
        var b = await client.PostAsJsonAsync("/api/auth/login", new { userName = "missing2-user", password = "Wrong1!", rememberMe = false });
        a.StatusCode.Should().Be(b.StatusCode).And.Be(HttpStatusCode.Unauthorized);
        (await a.Content.ReadAsStringAsync()).Should().Be(await b.Content.ReadAsStringAsync());
    }
}
