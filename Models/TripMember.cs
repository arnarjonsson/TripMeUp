namespace TripMeUp.Models;

public enum MemberRole { Owner, Member }
public enum InviteStatus { Pending, Accepted, Declined }

public class TripMember
{
    public int Id { get; set; }
    public int TripId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public MemberRole Role { get; set; } = MemberRole.Member;
    public InviteStatus InviteStatus { get; set; } = InviteStatus.Accepted;
    public DateTime InvitedAt { get; set; } = DateTime.UtcNow;
    public DateTime? RespondedAt { get; set; }

    public Trip Trip { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
}
