using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Authentication;

public interface IAuthTokenService
{
    Task<TokenResponse> CreateTokenPairAsync(AppUser user,bool rememberMe,
        CancellationToken cancellationToken
    );

    Task<TokenResponse?> RotateAsync(string refreshToken,CancellationToken cancellationToken);

    Task<bool> RevokeAsync( string refreshToken, CancellationToken cancellationToken);
}