namespace SalesERP.Entity.Concrete;

public class RefreshToken
{
    public long RefreshTokenId { get; set; }

    public int UserId { get; set; }
    public string TokenHash { get; set; } = null!;
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? RevokedAtUtc { get; set; }
    public string? ReplacedByTokenHash { get; set; }
    public AppUser User { get; set; } = null!;

    public bool IsActive =>
        RevokedAtUtc == null &&
        ExpiresAtUtc > DateTime.UtcNow;
}