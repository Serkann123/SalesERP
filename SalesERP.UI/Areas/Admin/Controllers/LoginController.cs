using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.Authentication;
using SalesERP.UI.Dtos.IdentityDto;
using SalesERP.UI.Services.Interfaces.Business;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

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
            return RedirectToAction("Index", "Dashboard", new { area = "Admin" });

        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginDto());
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Index(LoginDto loginDto, string? returnUrl = null,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(loginDto);
        }

        var tokenResponse = await _authApiService.LoginAsync(loginDto, cancellationToken);

        if (tokenResponse is null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            ModelState.AddModelError(string.Empty, "Kullanıcı adı veya şifre hatalı.");
            return View(loginDto);
        }

        _authCookieService.WriteTokenCookies(tokenResponse);

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);

        if (HasRole(tokenResponse.AccessToken, "SalesRepresentative"))
            return RedirectToAction("Index", "Customer", new { area = "FieldSales" });

        return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
    }

    [HttpPost]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        var refreshToken = _authCookieService.GetRefreshToken();

        if (!string.IsNullOrWhiteSpace(refreshToken))
            await _authApiService.RevokeAsync(refreshToken, cancellationToken);

        _authCookieService.DeleteTokenCookies();

        return RedirectToAction("Index", "Login", new { area = "Admin" });
    }

    private static bool HasRole(string accessToken, string role)
    {
        var jwtToken = new JwtSecurityTokenHandler().ReadJwtToken(accessToken);

        return jwtToken.Claims.Any(x =>
            (x.Type == ClaimTypes.Role || x.Type == "role") &&
            x.Value == role);
    }
}