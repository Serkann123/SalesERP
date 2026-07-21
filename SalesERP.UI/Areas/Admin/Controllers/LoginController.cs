using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.Authentication;
using SalesERP.UI.Dtos.IdentityDto;
using SalesERP.UI.Services.Interfaces.Business;

namespace SalesERP.UI.Areas.Admin.Controllers;

[Area("Admin")]
public class LoginController : Controller
{
    private readonly IAuthApiService _authApiService;
    private readonly AuthCookieService _authCookieService;

    public LoginController(IAuthApiService authApiService, AuthCookieService authCookieService)
    {
        _authApiService = authApiService;
        _authCookieService = authCookieService;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Index(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
        }

        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginDto());
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(LoginDto loginDto, string? returnUrl = null, CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(loginDto);
        }

        try
        {
            var tokenResponse = await _authApiService.LoginAsync(loginDto, cancellationToken);

            if (tokenResponse is null)
            {
                ViewData["ReturnUrl"] = returnUrl;
                ModelState.AddModelError(string.Empty, "Kullanıcı adı veya şifre hatalı.");
                return View(loginDto);
            }

            _authCookieService.WriteTokenCookies(tokenResponse);

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
        }
        catch (HttpRequestException ex) when (ex.Message == "RateLimitExceeded")
        {
            ViewData["ReturnUrl"] = returnUrl;
            ModelState.AddModelError(string.Empty, "Çok fazla deneme yaptınız. Lütfen 1 dakika sonra tekrar deneyin.");
            return View(loginDto);
        }
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout(
      CancellationToken cancellationToken)
    {
        var refreshToken = _authCookieService.GetRefreshToken();

        try
        {
            if (!string.IsNullOrWhiteSpace(refreshToken))
            {
                await _authApiService.RevokeAsync(refreshToken, cancellationToken);
            }
        }
        catch (HttpRequestException)
        {
            // API ulaşılamasa bile yerel oturum kapatılır.
        }
        finally
        {
            _authCookieService.DeleteTokenCookies();
        }

        return RedirectToAction(
            "Index",
            "Login",
            new { area = "Admin" });
    }
}
