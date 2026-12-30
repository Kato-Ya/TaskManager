namespace AuthenticationService.Entities;

public class RefreshTokenRecord
{
    public string TokenHash { get; set; } = null!;
    public int UserId { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
}
