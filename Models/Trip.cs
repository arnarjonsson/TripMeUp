namespace TripMeUp.Models;

public enum TripStatus { Planning, Active, Completed }

public class Trip
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Destination { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string OwnerId { get; set; } = string.Empty;
    public TripStatus Status { get; set; } = TripStatus.Planning;
    public string CoverColor { get; set; } = "from-indigo-500 to-violet-600";
    public string? Slug { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser Owner { get; set; } = null!;
    public ICollection<TripMember> Members { get; set; } = new List<TripMember>();
    public ICollection<TripInvite> Invites { get; set; } = new List<TripInvite>();
    public ICollection<Flight> Flights { get; set; } = new List<Flight>();
    public ICollection<Hotel> Hotels { get; set; } = new List<Hotel>();
    public ICollection<Activity> Activities { get; set; } = new List<Activity>();
    public ICollection<RentalCar> RentalCars { get; set; } = new List<RentalCar>();
    public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
}
