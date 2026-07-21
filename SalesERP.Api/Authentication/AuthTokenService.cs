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
    private const string SecurityStampClaim = "sst";

    private readonly SalesERPContext _context;
    private readonly UserManager<AppUser> _userManager;
    private readonly JwtOptions _options;

    public AuthTokenService(
        SalesERPContext context,
        UserManager<AppUser> userManager,
        IOptions<JwtOptions> options)
    {
        _context = context;
        _userManager = userManager;
        _options = options.Value;
    }

    public async Task<TokenResponse> CreateTokenPairAsync(
        AppUser user,
        bool rememberMe,
        CancellationToken cancellationToken)
    {
        if (!user.Status)
        {
            throw new InvalidOperationException(
                "Pasif kullanıcı için token üretilemez.");
        }

        var now = DateTime.UtcNow;
        var accessExpires =
            now.AddMinutes(_options.AccessTokenMinutes);

        var refreshExpires =
            now.AddDays(
                rememberMe
                    ? 30
                    : _options.RefreshTokenDays);

        var refreshToken = CreateSecureToken();

        _context.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = HashToken(refreshToken),
            CreatedAtUtc = now,
            ExpiresAtUtc = refreshExpires
        });

        await _context.SaveChangesAsync(cancellationToken);

        var accessToken = await CreateAccessTokenAsync(
            user,
            now,
            accessExpires);

        return new TokenResponse(
            accessToken,
            refreshToken,
            accessExpires,
            refreshExpires);
    }

    public async Task<TokenResponse?> RotateAsync(
        string refreshToken,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return null;

        var tokenHash = HashToken(refreshToken);
        var now = DateTime.UtcNow;

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        var storedToken = await _context.RefreshTokens
            .Include(x => x.User)
            .SingleOrDefaultAsync(
                x => x.TokenHash == tokenHash,
                cancellationToken);

        if (storedToken is null)
        {
            await transaction.RollbackAsync(cancellationToken);
            return null;
        }

        if (!storedToken.User.Status)
        {
            await RevokeUserTokensAsync(
                storedToken.UserId,
                now,
                cancellationToken);

            await transaction.CommitAsync(cancellationToken);
            return null;
        }

        if (!storedToken.IsActive)
        {
            // Yenilenmiş bir token yeniden kullanıldı.
            // Token ailesinin tamamını iptal et.
            if (storedToken.RevokedAtUtc.HasValue &&
                !string.IsNullOrWhiteSpace(
                    storedToken.ReplacedByTokenHash))
            {
                await RevokeUserTokensAsync(
                    storedToken.UserId,
                    now,
                    cancellationToken);

                await transaction.CommitAsync(
                    cancellationToken);
            }
            else
            {
                await transaction.RollbackAsync(
                    cancellationToken);
            }

            return null;
        }

        var newRefreshToken = CreateSecureToken();
        var newRefreshHash = HashToken(newRefreshToken);

        var accessExpires =
            now.AddMinutes(_options.AccessTokenMinutes);

        // İlk oturum açılışındaki mutlak bitiş tarihi korunur.
        var refreshExpires = storedToken.ExpiresAtUtc;

        storedToken.RevokedAtUtc = now;
        storedToken.ReplacedByTokenHash = newRefreshHash;

        _context.RefreshTokens.Add(new RefreshToken
        {
            UserId = storedToken.UserId,
            TokenHash = newRefreshHash,
            CreatedAtUtc = now,
            ExpiresAtUtc = refreshExpires
        });

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync(cancellationToken);
            _context.ChangeTracker.Clear();

            // Başka bir istek bu tokenı önce yenilemiş.
            return null;
        }

        var accessToken = await CreateAccessTokenAsync(
            storedToken.User,
            now,
            accessExpires);

        return new TokenResponse(
            accessToken,
            newRefreshToken,
            accessExpires,
            refreshExpires);
    }

    public async Task<bool> RevokeAsync(
        string refreshToken,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return false;

        var tokenHash = HashToken(refreshToken);

        var storedToken = await _context.RefreshTokens
            .SingleOrDefaultAsync(
                x => x.TokenHash == tokenHash,
                cancellationToken);

        if (storedToken is null ||
            storedToken.RevokedAtUtc.HasValue)
        {
            return false;
        }

        storedToken.RevokedAtUtc = DateTime.UtcNow;

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            _context.ChangeTracker.Clear();
            return false;
        }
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
                user.Id.ToString()),

            new(
                ClaimTypes.NameIdentifier,
                user.Id.ToString()),

            new(
                ClaimTypes.Name,
                user.UserName ?? user.Id.ToString()),

            new(
                JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString("N")),

            new(
                SecurityStampClaim,
                user.SecurityStamp ?? string.Empty)
        };

        foreach (var role in roles)
        {
            claims.Add(
                new Claim(ClaimTypes.Role, role));
        }

        var signingKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_options.SigningKey));

        var credentials = new SigningCredentials(
            signingKey,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: now,
            expires: expires,
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler()
            .WriteToken(token);
    }

    private async Task RevokeUserTokensAsync(
        int userId,
        DateTime revokedAtUtc,
        CancellationToken cancellationToken)
    {
        await _context.RefreshTokens
            .Where(x =>
                x.UserId == userId &&
                x.RevokedAtUtc == null &&
                x.ExpiresAtUtc > revokedAtUtc)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    x => x.RevokedAtUtc,
                    revokedAtUtc),
                cancellationToken);
    }

    private static string CreateSecureToken()
    {
        var randomBytes =
            RandomNumberGenerator.GetBytes(64);

        return Base64UrlEncoder.Encode(randomBytes);
    }

    private static string HashToken(string token)
    {
        var bytes = Encoding.UTF8.GetBytes(token);
        var hash = SHA256.HashData(bytes);

        return Convert.ToHexString(hash);
    }
}