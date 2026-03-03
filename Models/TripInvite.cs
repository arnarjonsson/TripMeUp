namespace TripMeUp.Models;

public class TripInvite
{
    public int Id { get; set; }
    public int TripId { get; set; }
    public string InvitedEmail { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public bool IsUsed { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Trip Trip { get; set; } = null!;
}
