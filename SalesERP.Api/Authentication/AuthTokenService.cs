using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SalesERP.DataAccess.Concrete;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Authentication;

public sealed class AuthTokenService : IAuthTokenService
{
    private readonly SalesERPContext _context;
    private readonly UserManager<AppUser> _userManager;
    private readonly JwtOptions _options;

    public AuthTokenService(SalesERPContext context, UserManager<AppUser> userManager,
        IOptions<JwtOptions> options)
    {
        _context = context;
        _userManager = userManager;
        _options = options.Value;
    }

    public async Task<TokenResponse> CreateTokenPairAsync(AppUser user, bool rememberMe,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        var accessExpires = now.AddMinutes(_options.AccessTokenMinutes);

        var refreshExpires = now.AddDays(rememberMe ? 30 : _options.RefreshTokenDays);

        var refreshToken = CreateSecureToken();

        var refreshTokenEntity = new RefreshToken
        {
            UserId = user.Id,
            TokenHash = HashToken(refreshToken),
            CreatedAtUtc = now,
            ExpiresAtUtc = refreshExpires
        };

        _context.RefreshTokens.Add(refreshTokenEntity);

        await _context.SaveChangesAsync(cancellationToken);

        var accessToken = await CreateAccessTokenAsync(
            user,
            now,
            accessExpires
        );

        return new TokenResponse(
            accessToken,
            refreshToken,
            accessExpires,
            refreshExpires
        );
    }

    public async Task<TokenResponse?> RotateAsync(string refreshToken,
        CancellationToken cancellationToken)
    {
        var tokenHash = HashToken(refreshToken);

        var storedToken = await _context.RefreshTokens
            .Include(x => x.User)
            .SingleOrDefaultAsync(
                x => x.TokenHash == tokenHash,
                cancellationToken
            );

        if (storedToken is null)
            return null;

        if (!storedToken.IsActive)
        {
            // Daha önce yenilenmiş token tekrar kullanılıyorsa
            // token çalınmış olabilir.
            if (storedToken.RevokedAtUtc != null &&
                storedToken.ReplacedByTokenHash != null)
            {
                var activeTokens = await _context.RefreshTokens
                        .Where(x =>
                            x.UserId == storedToken.UserId &&
                            x.RevokedAtUtc == null &&
                            x.ExpiresAtUtc > DateTime.UtcNow)
                        .ToListAsync(cancellationToken);

                foreach (var activeToken in activeTokens)
                {
                    activeToken.RevokedAtUtc = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync(cancellationToken);
            }
            return null;
        }

        var now = DateTime.UtcNow;

        var newRefreshToken = CreateSecureToken();
        var newRefreshHash = HashToken(newRefreshToken);

        var accessExpires =
            now.AddMinutes(_options.AccessTokenMinutes);

        // İlk login sırasında belirlenen mutlak
        // oturum bitiş süresini korur.
        var refreshExpires =
            storedToken.ExpiresAtUtc;

        storedToken.RevokedAtUtc = now;
        storedToken.ReplacedByTokenHash =
            newRefreshHash;

        var newRefreshTokenEntity = new RefreshToken
        {
            UserId = storedToken.UserId,
            TokenHash = newRefreshHash,
            CreatedAtUtc = now,
            ExpiresAtUtc = refreshExpires
        };

        _context.RefreshTokens.Add(
            newRefreshTokenEntity
        );

        await _context.SaveChangesAsync(cancellationToken );

        var accessToken = await CreateAccessTokenAsync(
            storedToken.User,
            now,
            accessExpires
        );

        return new TokenResponse(
            accessToken,
            newRefreshToken,
            accessExpires,
            refreshExpires
        );
    }

    public async Task<bool> RevokeAsync(
        string refreshToken,
        CancellationToken cancellationToken)
    {
        var tokenHash = HashToken(refreshToken);

        var storedToken = await _context.RefreshTokens
            .SingleOrDefaultAsync(
                x => x.TokenHash == tokenHash,
                cancellationToken
            );

        if (storedToken is null ||
            storedToken.RevokedAtUtc != null)
        {
            return false;
        }

        storedToken.RevokedAtUtc =
            DateTime.UtcNow;

        await _context.SaveChangesAsync(
            cancellationToken
        );

        return true;
    }

    private async Task<string> CreateAccessTokenAsync(
        AppUser user,
        DateTime now,
        DateTime expires)
    {
        var roles = await _userManager.GetRolesAsync(user);

        var claims = new List<Claim>
        {
            new(
                JwtRegisteredClaimNames.Sub,
                user.Id.ToString()
            ),

            new(
                ClaimTypes.NameIdentifier,
                user.Id.ToString()
            ),

            new(
                ClaimTypes.Name,
                user.UserName ?? user.Id.ToString()
            ),

            new(
                JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString("N")
            )
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role)
            );
        }

        var signingKey =
            new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    _options.SigningKey
                )
            );

        var credentials =
            new SigningCredentials(
                signingKey,
                SecurityAlgorithms.HmacSha256
            );

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: now,
            expires: expires,
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler()
            .WriteToken(token);
    }

    private static string CreateSecureToken()
    {
        var randomBytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToBase64String(randomBytes);
    }

    private static string HashToken(string token)
    {
        var bytes = Encoding.UTF8.GetBytes(token);
        var hash = SHA256.HashData(bytes);
        return Convert.ToHexString(hash);
    }
}