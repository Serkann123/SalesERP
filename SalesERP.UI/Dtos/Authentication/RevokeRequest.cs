using System.ComponentModel.DataAnnotations;

namespace SalesERP.UI.Dtos.Authentication;

public sealed record RevokeRequest([Required] string RefreshToken);