using Microsoft.AspNetCore.Identity;

namespace TripMeUp.Models;

public class ApplicationUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string AvatarInitials => string.IsNullOrWhiteSpace(DisplayName)
        ? (Email?.Substring(0, 2).ToUpper() ?? "??")
        : string.Join("", DisplayName.Split(' ').Take(2).Select(w => w[0])).ToUpper();

    public ICollection<Trip> OwnedTrips { get; set; } = new List<Trip>();
    public ICollection<TripMember> TripMemberships { get; set; } = new List<TripMember>();
}
