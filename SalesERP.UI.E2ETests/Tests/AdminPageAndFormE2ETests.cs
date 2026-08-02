using SalesERP.UI.E2ETests.Infrastructure;

namespace SalesERP.UI.E2ETests.Tests;

[Collection(UiE2ECollection.Name)]
public sealed class AdminPageAndFormE2ETests
{
    private readonly UiE2EFixture _fixture;
    public AdminPageAndFormE2ETests(UiE2EFixture fixture) => _fixture = fixture;

    public static IEnumerable<object[]> AdminPages()
    {
        yield return ["Dashboard"];
        yield return ["Category"];
        yield return ["Customer"];
        yield return ["Product"];
        yield return ["ProductEntry"];
        yield return ["Order"];
        yield return ["OrderDetail"];
        yield return ["Invoice"];
        yield return ["Payment"];
        yield return ["Installment"];
        yield return ["StockMovement"];
        yield return ["Users"];
        yield return ["Roles"];
        yield return ["Restore"];
    }

    [Theory]
    [MemberData(nameof(AdminPages))]
    public async Task EveryAdminIndex_RendersWithLayoutAssetsAndNoBrowserError(string controller)
    {
        await using var browser = await _fixture.NewAuthenticatedPageAsync();
        var response = await browser.Page.GotoAsync($"/Admin/{controller}/Index", new() { WaitUntil = Microsoft.Playwright.WaitUntilState.NetworkIdle });
        response!.Status.Should().BeLessThan(400);
        (await browser.Page.Locator("body.admin-layout").CountAsync()).Should().Be(1);
        (await browser.Page.Locator(".admin-topbar").CountAsync()).Should().Be(1);
        (await browser.Page.Locator(".admin-sidebar").CountAsync()).Should().Be(1);
        (await browser.Page.TitleAsync()).Should().NotBeNullOrWhiteSpace();
        browser.AssertNoBrowserErrors();
    }

    public static IEnumerable<object[]> CreatePages()
    {
        yield return ["Category", "CreateCategory"];
        yield return ["Customer", "CreateCustomer"];
        yield return ["Product", "CreateProduct"];
        yield return ["ProductEntry", "CreateProductEntry"];
        yield return ["Invoice", "CreateInvoice"];
        yield return ["Payment", "CreatePayment"];
        yield return ["Installment", "CreateInstallment"];
        yield return ["Users", "CreateUsers"];
        yield return ["Roles", "CreateRoles"];
    }

    [Theory]
    [MemberData(nameof(CreatePages))]
    public async Task EveryCreateForm_HasCsrfSubmitCancelAndRejectsEmptySubmission(string controller, string action)
    {
        await using var browser = await _fixture.NewAuthenticatedPageAsync();
        var page = browser.Page;
        var response = await page.GotoAsync($"/Admin/{controller}/{action}", new() { WaitUntil = Microsoft.Playwright.WaitUntilState.NetworkIdle });
        response!.Status.Should().BeLessThan(400);
        (await page.Locator("form.entity-form-body input[name='__RequestVerificationToken']").CountAsync()).Should().Be(1);
        (await page.Locator("form.entity-form-body button[type='submit']").CountAsync()).Should().Be(1);
        (await page.Locator("form.entity-form-body").GetByRole(Microsoft.Playwright.AriaRole.Link, new() { Name = "Vazgeç" }).CountAsync()).Should().Be(1);
        await page.Locator("form.entity-form-body button[type='submit']").ClickAsync();
        await page.WaitForTimeoutAsync(250);
        page.Url.Should().Contain($"/Admin/{controller}/{action}");
        var validationTexts = await page.Locator(".text-danger").AllTextContentsAsync();
        validationTexts.Should().Contain(x => !string.IsNullOrWhiteSpace(x), $"{controller} boş formu validation göstermelidir");
        browser.AssertNoBrowserErrors();
    }

    public static IEnumerable<object[]> EditableLists()
    {
        yield return ["Category"];
        yield return ["Customer"];
        yield return ["Product"];
        yield return ["ProductEntry"];
        yield return ["Invoice"];
        yield return ["Payment"];
        yield return ["Installment"];
        yield return ["Users"];
        yield return ["Roles"];
    }

    [Theory]
    [MemberData(nameof(EditableLists))]
    public async Task EveryUpdatePage_OpensFromRealHashedTableLinkAndContainsProtectedForm(string controller)
    {
        await using var browser = await _fixture.NewAuthenticatedPageAsync();
        var page = browser.Page;
        await page.GotoAsync($"/Admin/{controller}/Index", new() { WaitUntil = Microsoft.Playwright.WaitUntilState.NetworkIdle });
        var updateLink = page.Locator("a.entity-action-btn[href*='Update']").First;
        (await updateLink.CountAsync()).Should().Be(1, $"{controller} tablosunda güncelleme bağlantısı olmalıdır");
        var href = await updateLink.GetAttributeAsync("href");
        href.Should().NotBeNullOrWhiteSpace().And.NotContain("id=1", "UI ham ID yerine hashli route kullanmalıdır");
        await updateLink.ClickAsync();
        await page.WaitForLoadStateAsync(Microsoft.Playwright.LoadState.NetworkIdle);
        (await page.Locator("form.entity-form-body").CountAsync()).Should().Be(1);
        (await page.Locator("form.entity-form-body input[name='__RequestVerificationToken']").CountAsync()).Should().Be(1);
        (await page.Locator("input[type='hidden']").CountAsync()).Should().BeGreaterThan(0);
        browser.AssertNoBrowserErrors();
    }

    [Fact]
    public async Task RolePermissionPage_OpensFromHashedLinkAndPermissionGroupsRender()
    {
        await using var browser = await _fixture.NewAuthenticatedPageAsync();
        var page = browser.Page;
        await page.GotoAsync("/Admin/Roles/Index", new() { WaitUntil = Microsoft.Playwright.WaitUntilState.NetworkIdle });
        var link = page
            .Locator("tbody tr:not(:has-text('Admin')) a[href*='ManagePermissions']")
            .First;
        (await link.CountAsync()).Should().Be(1);
        await link.ClickAsync();
        await page.WaitForLoadStateAsync(Microsoft.Playwright.LoadState.NetworkIdle);
        (await page.Locator(".permission-checkbox").CountAsync()).Should().BeGreaterThan(0);
        (await page.Locator(".permission-group").CountAsync()).Should().BeGreaterThan(0);
        (await page.Locator("form input[name='__RequestVerificationToken']").CountAsync()).Should().Be(1);
        browser.AssertNoBrowserErrors();
    }

    [Fact]
    public async Task ThemeToggle_ChangesThemePersistsAfterNavigationAndDarkCssIsApplied()
    {
        await using var browser = await _fixture.NewAuthenticatedPageAsync();
        var page = browser.Page;
        await page.GotoAsync("/Admin/Dashboard/Index");
        await page.Locator("label[for='themeToggle']").ClickAsync();
        (await page.Locator("html").GetAttributeAsync("class")).Should().Contain("dark-theme");
        (await page.EvaluateAsync<string>("localStorage.getItem('saleserp-dark-theme')")).Should().Be("true");
        await page.GotoAsync("/Admin/Product/Index");
        (await page.Locator("html").GetAttributeAsync("class")).Should().Contain("dark-theme");
        var background = await page.Locator("body").EvaluateAsync<string>("e => getComputedStyle(e).backgroundColor");
        background.Should().NotBe("rgba(0, 0, 0, 0)");
        browser.AssertNoBrowserErrors();
    }

    [Fact]
    public async Task SidebarToggle_UserMenuAndNavigationWorkWithRealClicks()
    {
        await using var browser = await _fixture.NewAuthenticatedPageAsync();
        var page = browser.Page;
        await page.GotoAsync("/Admin/Dashboard/Index");
        await page.Locator("#sidebar-toggle").ClickAsync();
        var sidebarClass = await page.Locator(".admin-sidebar").GetAttributeAsync("class");
        sidebarClass.Should().NotBeNull();
        await page.Locator("#userMenuToggle").ClickAsync();
        (await page.Locator("#userDropdown").GetAttributeAsync("class")).Should().Contain("show");
        await page.GetByRole(Microsoft.Playwright.AriaRole.Link, new() { Name = "Ürünler" }).ClickAsync();
        await page.WaitForURLAsync("**/Admin/Product**");
        browser.AssertNoBrowserErrors();
    }
}
