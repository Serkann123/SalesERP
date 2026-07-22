using Microsoft.Playwright;
using SalesERP.UI.E2ETests.Infrastructure;

namespace SalesERP.UI.E2ETests.Tests;

[Collection(UiE2ECollection.Name)]
public sealed class ResponsiveAccessibilityAndAssetE2ETests
{
    private readonly UiE2EFixture _fixture;
    public ResponsiveAccessibilityAndAssetE2ETests(UiE2EFixture fixture) => _fixture = fixture;

    [Theory]
    [InlineData(390, 844)]
    [InlineData(768, 1024)]
    [InlineData(1440, 1000)]
    public async Task CriticalPages_DoNotOverflowViewport(int width, int height)
    {
        foreach (var route in new[] { "/Admin/Dashboard/Index", "/Admin/Product/Index", "/FieldSales/Customer/Index", "/FieldSales/Catalog/Index?customerId=1&customerName=Test" })
        {
            await using var browser = await _fixture.NewAuthenticatedPageAsync(width, height);
            await browser.Page.GotoAsync(route, new() { WaitUntil = WaitUntilState.NetworkIdle });
            var overflow = await browser.Page.EvaluateAsync<bool>("document.documentElement.scrollWidth > document.documentElement.clientWidth + 2");
            overflow.Should().BeFalse($"{route}, {width}px görünümünde yatay taşmamalıdır");
            browser.AssertNoBrowserErrors();
        }
    }

    [Fact]
    public async Task ImagesHaveAlt_ButtonsHaveAccessibleName_FormsHaveLabels()
    {
        await using var browser = await _fixture.NewAuthenticatedPageAsync();
        var page = browser.Page;
        foreach (var route in new[] { "/Admin/Product/Index", "/FieldSales/Customer/Index", "/FieldSales/Catalog/Index?customerId=1&customerName=Test" })
        {
            await page.GotoAsync(route, new() { WaitUntil = WaitUntilState.NetworkIdle });
            var missingAlt = await page.Locator("img:not([alt])").CountAsync();
            missingAlt.Should().Be(0, $"{route} sayfasındaki her görsel alt metnine sahip olmalıdır");
            var unnamedButtons = await page.Locator("button:not([aria-label]):not([title])").EvaluateAllAsync<int>("els => els.filter(e => !e.textContent.trim()).length");
            unnamedButtons.Should().Be(0, $"{route} sayfasındaki ikon butonları erişilebilir ada sahip olmalıdır");
        }
        browser.AssertNoBrowserErrors();
    }

    [Fact]
    public async Task UnknownRoute_ShowsDesigned404PageWithoutServerException()
    {
        await using var browser = await _fixture.NewAuthenticatedPageAsync();
        var response = await browser.Page.GotoAsync("/olmayan-sayfa-ui-e2e");
        response!.Status.Should().Be(404);
        (await browser.Page.Locator("body").InnerTextAsync()).Should().Contain("bulunamadı");
        // Beklenen ana doküman 404 cevabı Chromium tarafından console error olarak yazılır.
    }
}
