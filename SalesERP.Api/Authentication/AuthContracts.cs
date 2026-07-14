using System.ComponentModel.DataAnnotations;

namespace SalesERP.Api.Authentication;

public sealed record LoginRequest(
    [Required] string UserName,
    [Required] string Password,
    bool RememberMe = false
);

public sealed record RefreshRequest(
    [Required] string RefreshToken
);

public sealed record RevokeRequest(
    [Required] string RefreshToken
);

public sealed record TokenResponse(
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiresAtUtc,
    DateTime RefreshTokenExpiresAtUtc
);