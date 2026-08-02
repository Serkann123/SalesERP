using Microsoft.Playwright;
using SalesERP.UI.E2ETests.Infrastructure;

namespace SalesERP.UI.E2ETests.Tests;

[Collection(UiE2ECollection.Name)]
public sealed class AdminCrudAndJavaScriptE2ETests
{
    private readonly UiE2EFixture _fixture;
    public AdminCrudAndJavaScriptE2ETests(UiE2EFixture fixture) => _fixture = fixture;

    [Fact]
    public async Task Category_UserCanCreateSearchUpdateAndDeleteThroughUI()
    {
        var token = "UI-E2E-" + Guid.NewGuid().ToString("N")[..10];
        await using var browser = await _fixture.NewAuthenticatedPageAsync();
        var page = browser.Page;
        await page.GotoAsync("/Admin/Category/CreateCategory");
        await page.Locator("input[name='Name']").FillAsync(token);
        await page.Locator("textarea[name='Description']").FillAsync("Playwright canlı UI testi");
        await page.Locator("form.entity-form-body button[type='submit']").ClickAsync();
        await page.WaitForURLAsync("**/Admin/Category**");
        await Search(page, token);
        var row = page.Locator("tbody tr").Filter(new() { HasText = token });
        (await row.CountAsync()).Should().Be(1);

        await row.Locator("a.entity-action-btn").First.ClickAsync();
        await page.Locator("input[name='Name']").FillAsync(token + "-G");
        await page.Locator("form.entity-form-body button[type='submit']").ClickAsync();
        await page.WaitForURLAsync("**/Admin/Category**");
        await Search(page, token + "-G");
        row = page.Locator("tbody tr").Filter(new() { HasText = token + "-G" });
        (await row.CountAsync()).Should().Be(1);

        await row.Locator("button.js-delete").ClickAsync();
        await page.Locator("#confirmDeleteModal.show").WaitForAsync();
        await page.Locator("#confirmDeleteOk").ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Search(page, token + "-G");
        (await page.Locator("tbody tr").Filter(new() { HasText = token + "-G" }).CountAsync()).Should().Be(0);
        browser.AssertNoBrowserErrors();
    }

    [Fact]
    public async Task TableSearch_UsesAjaxUpdatesUrlBadgeAndClearButton()
    {
        await using var browser = await _fixture.NewAuthenticatedPageAsync();
        var page = browser.Page;
        await page.GotoAsync("/Admin/Product/Index");
        await page.Locator("#searchInput").FillAsync("Pil");
        await page.Locator("#searchForm").EvaluateAsync("f => f.requestSubmit()");
        await page.Locator("#tableAjaxContent[aria-busy='false']").WaitForAsync();
        page.Url.Should().Contain("Search=Pil");
        (await page.Locator("#totalBadge").InnerTextAsync()).Should().Contain("kayıt");
        await page.Locator("#searchClearBtn").ClickAsync();
        await page.Locator("#tableAjaxContent[aria-busy='false']").WaitForAsync();
        page.Url.Should().NotContain("Search=Pil");
        browser.AssertNoBrowserErrors();
    }

    [Fact]
    public async Task ProductDescription_OnlyExpandsClickedCellWithoutOpeningPopup()
    {
        await using var browser = await _fixture.NewAuthenticatedPageAsync();
        var page = browser.Page;
        await page.GotoAsync("/Admin/Product/Index");
        var cell = page.Locator(".description-cell").First;
        if (await cell.CountAsync() == 0) return;
        var before = await cell.GetAttributeAsync("class");
        await cell.ClickAsync();
        var after = await cell.GetAttributeAsync("class");
        after.Should().NotBe(before);
        (await page.Locator(".modal.show").CountAsync()).Should().Be(0);
        browser.AssertNoBrowserErrors();
    }

    private static async Task Search(IPage page, string value)
    {
        await page.Locator("#searchInput").FillAsync(value);
        await page.Locator("#searchForm button[aria-label='Ara']").ClickAsync();
        await page.WaitForURLAsync(url => new Uri(url).Query.Contains("Search=", StringComparison.OrdinalIgnoreCase));
        await page.WaitForFunctionAsync("() => document.querySelector('#tableAjaxContent')?.getAttribute('aria-busy') !== 'true'");
    }
}
