using System.ComponentModel.DataAnnotations;

namespace SalesERP.UI.Dtos.Authentication;

public sealed record RefreshRequest([Required] string RefreshToken);