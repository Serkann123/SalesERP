using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SalesERP.Api.Authentication;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Controllers;

[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public sealed class AuthController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IAuthTokenService _tokenService;

    public AuthController(UserManager<AppUser> userManager,
        IAuthTokenService tokenService)
    {
        _userManager = userManager;
        _tokenService = tokenService;
    }

    [HttpPost("login")]
    [EnableRateLimiting("LoginPolicy")]
    public async Task<ActionResult<TokenResponse>> Login(LoginRequest request,
        CancellationToken cancellationToken)
    {
        var normalizedLogin = request.UserName.Trim();

        var user = await _userManager.FindByNameAsync(normalizedLogin);

        if (user is null)
        {
            user = await _userManager.FindByEmailAsync(request.UserName);
        }

        if (user is null)
        {
            return Unauthorized(new
            {
                message =
                    "Kullanıcı adı veya şifre hatalı."
            });
        }

        var passwordIsCorrect =
            await _userManager.CheckPasswordAsync(user, request.Password);

        if (!passwordIsCorrect)
        {
            return Unauthorized(new
            {
                message =
                    "Kullanıcı adı veya şifre hatalı."
            });
        }

        var tokenResponse =
            await _tokenService.CreateTokenPairAsync(
                user,
                request.RememberMe,
                cancellationToken
            );

        return Ok(tokenResponse);
    }

    [HttpPost("refresh")]
    [EnableRateLimiting("RefreshPolicy")]
    public async Task<ActionResult<TokenResponse>> Refresh(
        RefreshRequest request,
        CancellationToken cancellationToken)
    {
        var result =
            await _tokenService.RotateAsync(
                request.RefreshToken,
                cancellationToken
            );

        if (result is null)
        {
            return Unauthorized(new
            {
                message =
                    "Refresh token geçersiz veya süresi dolmuş."
            });
        }

        return Ok(result);
    }

    [HttpPost("revoke")]

    public async Task<IActionResult> Revoke(
        RevokeRequest request,
        CancellationToken cancellationToken)
    {
        await _tokenService.RevokeAsync(
            request.RefreshToken,
            cancellationToken
        );

        return NoContent();
    }
}