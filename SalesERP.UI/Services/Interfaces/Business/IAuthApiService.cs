using SalesERP.UI.Dtos.Authentication;
using SalesERP.UI.Dtos.IdentityDto;

namespace SalesERP.UI.Services.Interfaces.Business;

public interface IAuthApiService
{
    Task<TokenResponse?> LoginAsync(LoginDto loginDto,
        CancellationToken cancellationToken = default
    );

    Task<TokenResponse?> RefreshAsync(string refreshToken,
        CancellationToken cancellationToken = default
    );

    Task RevokeAsync(string refreshToken,
        CancellationToken cancellationToken = default
    );
}