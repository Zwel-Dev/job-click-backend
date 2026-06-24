namespace JobClick.Domain.Models;

public class JwtAuth
{
    public string? Key { get; set; }
    public string? Issuer { get; set; }
    /// <summary>Access-token lifetime in minutes.</summary>
    public int TokenLifeTime { get; set; } = 60;
    /// <summary>Refresh-token lifetime in minutes.</summary>
    public int RefreshTokenExpiryMinutes { get; set; } = 60 * 24 * 7;
    public string? CookieDomain { get; set; }
}
