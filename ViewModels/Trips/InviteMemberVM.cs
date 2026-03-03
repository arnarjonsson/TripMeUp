using System.ComponentModel.DataAnnotations;

namespace TripMeUp.ViewModels.Trips;

public class InviteMemberVM
{
    public int TripId { get; set; }

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;
}
