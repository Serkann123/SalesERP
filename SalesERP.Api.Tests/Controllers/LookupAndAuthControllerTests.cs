using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using SalesERP.Api.Authentication;
using SalesERP.Api.Controllers;
using SalesERP.Business.Abstract;
using SalesERP.DTO.LookupDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Tests.Controllers;

public sealed class LookupAndAuthControllerTests
{
    public static IEnumerable<object[]> LookupActions()
    {
        yield return new object[] { "product/categories" };
        yield return new object[] { "order/customers" };
        yield return new object[] { "order/users" };
        yield return new object[] { "installment/invoices" };
        yield return new object[] { "payment/invoices" };
        yield return new object[] { "invoice/orders" };
        yield return new object[] { "order-detail/orders" };
        yield return new object[] { "order-detail/products" };
        yield return new object[] { "product-entry/products" };
        yield return new object[] { "stock-movement/products" };
        yield return new object[] { "users/roles" };
    }

    [Theory]
    [MemberData(nameof(LookupActions))]
    public async Task EveryLookup_WithoutEitherPermission_ReturnsForbid(string action)
    {
        var authorization = new Mock<IAuthorizationService>();
        authorization.Setup(x => x.AuthorizeAsync(It.IsAny<System.Security.Claims.ClaimsPrincipal>(), It.IsAny<object?>(), It.IsAny<string>()))
            .ReturnsAsync(AuthorizationResult.Failed());
        (await Invoke(new LookupController(Mock.Of<ILookupService>(), authorization.Object), action))
            .Should().BeOfType<ForbidResult>();
    }

    [Theory]
    [MemberData(nameof(LookupActions))]
    public async Task EveryLookup_WithAtLeastOnePermission_ReturnsData(string action)
    {
        var authorization = new Mock<IAuthorizationService>();
        authorization.Setup(x => x.AuthorizeAsync(It.IsAny<System.Security.Claims.ClaimsPrincipal>(), It.IsAny<object?>(), It.IsAny<string>()))
            .ReturnsAsync(AuthorizationResult.Success());
        (await Invoke(new LookupController(LookupService(), authorization.Object), action))
            .Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task Refresh_InvalidTokenReturns401_ValidTokenReturns200()
    {
        var tokens = new Mock<IAuthTokenService>();
        tokens.Setup(x => x.RotateAsync("bad", It.IsAny<CancellationToken>())).ReturnsAsync((TokenResponse?)null);
        tokens.Setup(x => x.RotateAsync("good", It.IsAny<CancellationToken>())).ReturnsAsync(Token());
        var controller = new AuthController(UserManager(), tokens.Object);
        var bad = await controller.Refresh(new RefreshRequest("bad"), default);
        var good = await controller.Refresh(new RefreshRequest("good"), default);
        bad.Result.Should().BeOfType<UnauthorizedObjectResult>();
        good.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task Revoke_AlwaysCallsServiceAndReturns204()
    {
        var tokens = new Mock<IAuthTokenService>();
        var controller = new AuthController(UserManager(), tokens.Object);
        (await controller.Revoke(new RevokeRequest("token"), default)).Should().BeOfType<NoContentResult>();
        tokens.Verify(x => x.RevokeAsync("token", It.IsAny<CancellationToken>()), Times.Once);
    }

    private static async Task<IActionResult> Invoke(LookupController c, string action)
    {
        c.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };
        return action switch
        {
        "product/categories" => await c.GetProductCategories(default),
        "order/customers" => await c.GetOrderCustomers(default),
        "order/users" => await c.GetOrderUsers(default),
        "installment/invoices" => await c.GetInstallmentInvoices(default),
        "payment/invoices" => await c.GetPaymentInvoices(default),
        "invoice/orders" => await c.GetInvoiceOrders(default),
        "order-detail/orders" => await c.GetOrderDetailOrders(default),
        "order-detail/products" => await c.GetOrderDetailProducts(default),
        "product-entry/products" => await c.GetProductEntryProducts(default),
        "stock-movement/products" => await c.GetStockMovementProducts(default),
        _ => await c.GetUserRoles(default)
        };
    }

    private static ILookupService LookupService()
    {
        var data = new List<LookupItemDto>(); var mock = new Mock<ILookupService>();
        mock.Setup(x => x.GetProductCategoriesAsync(default)).ReturnsAsync(data);
        mock.Setup(x => x.GetOrderCustomersAsync(default)).ReturnsAsync(data);
        mock.Setup(x => x.GetOrderUsersAsync(default)).ReturnsAsync(data);
        mock.Setup(x => x.GetInstallmentInvoicesAsync(default)).ReturnsAsync(data);
        mock.Setup(x => x.GetPaymentInvoicesAsync(default)).ReturnsAsync(data);
        mock.Setup(x => x.GetInvoiceOrdersAsync(default)).ReturnsAsync(data);
        mock.Setup(x => x.GetOrderDetailOrdersAsync(default)).ReturnsAsync(data);
        mock.Setup(x => x.GetOrderDetailProductsAsync(default)).ReturnsAsync(data);
        mock.Setup(x => x.GetProductEntryProductsAsync(default)).ReturnsAsync(data);
        mock.Setup(x => x.GetStockMovementProductsAsync(default)).ReturnsAsync(data);
        mock.Setup(x => x.GetUserRolesAsync(default)).ReturnsAsync(data);
        return mock.Object;
    }

    private static TokenResponse Token() => new("access", "refresh", DateTime.UtcNow.AddMinutes(1), DateTime.UtcNow.AddDays(1));
    private static UserManager<AppUser> UserManager() => new(
        Mock.Of<IUserStore<AppUser>>(), Options.Create(new IdentityOptions()),
        Mock.Of<IPasswordHasher<AppUser>>(), Array.Empty<IUserValidator<AppUser>>(), Array.Empty<IPasswordValidator<AppUser>>(),
        Mock.Of<ILookupNormalizer>(), new IdentityErrorDescriber(), Mock.Of<IServiceProvider>(), Mock.Of<ILogger<UserManager<AppUser>>>());
}
