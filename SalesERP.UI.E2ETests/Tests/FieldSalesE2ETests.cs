using Microsoft.Playwright;
using SalesERP.UI.E2ETests.Infrastructure;

namespace SalesERP.UI.E2ETests.Tests;

[Collection(UiE2ECollection.Name)]
public sealed class FieldSalesE2ETests
{
    private readonly UiE2EFixture _fixture;
    public FieldSalesE2ETests(UiE2EFixture fixture) => _fixture = fixture;

    public static IEnumerable<object[]> Pages()
    {
        yield return ["/FieldSales/Dashboard/Index", "Saha"];
        yield return ["/FieldSales/Customer/Index", "Müşteri"];
        yield return ["/FieldSales/Catalog/Index?customerId=1&customerName=Test", "Ürün Kataloğu"];
        yield return ["/FieldSales/Cart/Index?customerId=1", "Sipariş"];
    }

    [Theory]
    [MemberData(nameof(Pages))]
    public async Task EveryFieldSalesPage_RendersResponsiveLayoutAndAssetsWithoutErrors(string route, string expected)
    {
        await using var browser = await _fixture.NewAuthenticatedPageAsync();
        var response = await browser.Page.GotoAsync(route, new() { WaitUntil = WaitUntilState.NetworkIdle });
        response!.Status.Should().BeLessThan(400);
        (await browser.Page.Locator("body").InnerTextAsync()).Should().Contain(expected);
        (await browser.Page.TitleAsync()).Should().Contain("FieldSales");
        browser.AssertNoBrowserErrors();
    }

    [Fact]
    public async Task Customer_SearchIconFocusesInput_FilterAndGridListSwitchWork()
    {
        await using var browser = await _fixture.NewAuthenticatedPageAsync();
        var page = browser.Page;
        await page.GotoAsync("/FieldSales/Customer/Index", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await page.Locator("[data-search-focus='searchInput']").ClickAsync();
        (await page.EvaluateAsync<string>("document.activeElement?.id")).Should().Be("searchInput");
        await page.Locator("#searchInput").FillAsync("Market");
        await page.GetByRole(AriaRole.Button, new() { Name = "Filtrele" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        page.Url.Should().Contain("Search=Market");
        if (await page.Locator("#viewList").CountAsync() > 0)
        {
            await page.Locator("#viewList").ClickAsync();
            await page.Locator("#tableWrap:not(.d-none)").WaitForAsync();
            await page.Locator("#viewGrid").ClickAsync();
            await page.Locator("#cardGrid:not(.d-none)").WaitForAsync();
        }
        browser.AssertNoBrowserErrors();
    }

    [Fact]
    public async Task Catalog_CategoryFilterProductModalAndSearchIconWork()
    {
        await using var browser = await _fixture.NewAuthenticatedPageAsync();
        var page = browser.Page;
        await page.GotoAsync("/FieldSales/Catalog/Index?customerId=1&customerName=Test", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await page.Locator("[data-search-focus='searchInput']").ClickAsync();
        (await page.EvaluateAsync<string>("document.activeElement?.id")).Should().Be("searchInput");
        var category = page.Locator("#categoryFilter option").Nth(1);
        if (await category.CountAsync() > 0)
        {
            var value = await category.GetAttributeAsync("value");
            await page.Locator("#categoryFilter").SelectOptionAsync(value!);
            await page.Locator("#filterForm button[type='submit']").ClickAsync();
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            page.Url.Should().Contain("categoryId=");
        }
        var product = page.Locator(".js-product-detail").First;
        if (await product.CountAsync() > 0)
        {
            await product.ClickAsync();
            await page.Locator("#productDetailModal").WaitForAsync();
            (await page.Locator("#modalQuantityInput").CountAsync()).Should().Be(1);
            await page.Locator("#productDetailModal .close-modal").ClickAsync();
            (await page.Locator("#productDetailModal").CountAsync()).Should().Be(0);
        }
        browser.AssertNoBrowserErrors();
    }

    [Fact]
    public async Task CatalogCart_AddDoesNotAutoOpen_IconOpens_QuantityAndClearWork()
    {
        await using var browser = await _fixture.NewAuthenticatedPageAsync();
        var page = browser.Page;
        await page.GotoAsync("/FieldSales/Catalog/Index?customerId=1&customerName=Test", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await page.EvaluateAsync("CatalogCart.clear(); CatalogCart.addItem({ id: 987654, name: 'UI Test Ürünü', price: 12.5, quantity: 2, image: '', maxStock: 10 });");
        (await page.Locator("#catalogCartToggle").GetAttributeAsync("class")).Should().Contain("is-visible");
        (await page.Locator("#catalogCartSidebar").GetAttributeAsync("class")).Should().NotContain("is-open");
        await page.Locator("#catalogCartToggle").ClickAsync();
        (await page.Locator("#catalogCartSidebar").GetAttributeAsync("class")).Should().Contain("is-open");
        (await page.Locator("#catalogCartToggleBadge").InnerTextAsync()).Should().Be("2");
        await page.Locator("[data-clear-cart]").ClickAsync();
        (await page.Locator("#catalogCartToggle").GetAttributeAsync("class")).Should().Contain("is-hidden");
        (await page.EvaluateAsync<int>("CatalogCart.getItems().length")).Should().Be(0);
        browser.AssertNoBrowserErrors();
    }

    [Fact]
    public async Task Cart_EmptyCartDoesNotSendRequestOrLeavePage()
    {
        await using var browser = await _fixture.NewAuthenticatedPageAsync();
        var page = browser.Page;
        await page.GotoAsync("/FieldSales/Cart/Index?customerId=1", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await page.EvaluateAsync("CatalogCart.clear()");
        var requestCount = 0;
        page.Request += (_, request) => { if (request.Url.Contains("/FieldSales/Cart/Submit")) requestCount++; };
        (await page.Locator("#sendOrderButton").IsDisabledAsync()).Should().BeTrue();
        await page.WaitForTimeoutAsync(200);
        requestCount.Should().Be(0);
        page.Url.Should().Contain("/FieldSales/Cart/Index");
        browser.AssertNoBrowserErrors();
    }

    [Fact]
    public async Task CustomerPhone_IsPlainTextOnDesktopAndTelephoneLinkOnMobile()
    {
        await using (var desktop = await _fixture.NewAuthenticatedPageAsync(1440, 1000))
        {
            await desktop.Page.GotoAsync("/FieldSales/Customer/Index");
            var phoneLink = desktop.Page.Locator("a.customer-phone-link").First;
            if (await phoneLink.CountAsync() > 0) (await phoneLink.IsVisibleAsync()).Should().BeFalse();
        }
        await using (var mobile = await _fixture.NewAuthenticatedPageAsync(390, 844))
        {
            await mobile.Page.GotoAsync("/FieldSales/Customer/Index");
            var phoneLink = mobile.Page.Locator("a.customer-phone-link").First;
            if (await phoneLink.CountAsync() > 0)
            {
                (await phoneLink.IsVisibleAsync()).Should().BeTrue();
                (await phoneLink.GetAttributeAsync("href")).Should().StartWith("tel:");
            }
        }
    }
}
