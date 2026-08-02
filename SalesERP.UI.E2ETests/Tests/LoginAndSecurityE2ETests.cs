using Microsoft.Playwright;
using SalesERP.UI.E2ETests.Infrastructure;

namespace SalesERP.UI.E2ETests.Tests;

[Collection(UiE2ECollection.Name)]
public sealed class LoginAndSecurityE2ETests
{
    private readonly UiE2EFixture _fixture;
    public LoginAndSecurityE2ETests(UiE2EFixture fixture) => _fixture = fixture;

    [Fact]
    public async Task ProtectedPage_RedirectsToLoginAndPreservesReturnUrl()
    {
        await using var browser = await _fixture.NewAnonymousPageAsync();
        await browser.Page.GotoAsync("/Admin/Product/Index");
        browser.Page.Url.Should().Contain("/Admin/Login/Index").And.Contain("returnUrl");
        browser.AssertNoBrowserErrors();
    }

    [Fact]
    public async Task Login_FormHasCsrfClientValidationAndPasswordToggle()
    {
        await using var browser = await _fixture.NewAnonymousPageAsync();
        var page = browser.Page;
        await page.GotoAsync("/Admin/Login/Index");
        (await page.Locator("input[name='__RequestVerificationToken']").CountAsync()).Should().Be(1);
        (await page.Locator("#loginPasswordInput").GetAttributeAsync("type")).Should().Be("password");
        await page.Locator("#togglePasswordBtn").ClickAsync();
        (await page.Locator("#loginPasswordInput").GetAttributeAsync("type")).Should().Be("text");
        await page.Locator("#loginSubmitBtn").ClickAsync();
        await page.WaitForTimeoutAsync(150);
        page.Url.Should().Contain("/Admin/Login/Index");
        browser.AssertNoBrowserErrors();
    }

    [Fact]
    public async Task Login_WrongPasswordShowsTurkishErrorWithoutLeakingDetails()
    {
        await using var browser = await _fixture.NewAnonymousPageAsync();
        var page = browser.Page;
        await page.GotoAsync("/Admin/Login/Index");
        await page.Locator("input[name='UserName']").FillAsync("admin");
        await page.Locator("#loginPasswordInput").FillAsync("Yanlis!123");
        await page.GetByRole(AriaRole.Button, new() { Name = "Giriş Yap" }).ClickAsync();
        await page.Locator(".alert-danger").WaitForAsync();
        (await page.Locator(".alert-danger").InnerTextAsync()).Should().Contain("Kullanıcı adı veya şifre hatalı");
        browser.AssertNoBrowserErrors();
    }

    [Fact]
    public async Task Logout_DeletesSessionAndProtectedPageRedirectsAgain()
    {
        await using var browser = await _fixture.NewAuthenticatedPageAsync();
        var page = browser.Page;
        await page.GotoAsync("/Admin/Dashboard/Index");
        await page.Locator("#userMenuToggle").ClickAsync();
        var loginRedirect = page.WaitForURLAsync(
            url => url.Contains("/Admin/Login", StringComparison.OrdinalIgnoreCase),
            new() { WaitUntil = WaitUntilState.DOMContentLoaded });
        await page.Locator("#userDropdown button[type='submit']").ClickAsync();
        await loginRedirect;
        await page.GotoAsync("/Admin/Dashboard/Index");
        page.Url.Should().Contain("/Admin/Login/Index");
    }
}
