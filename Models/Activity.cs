namespace TripMeUp.Models;

public class Activity
{
    public int Id { get; set; }
    public int TripId { get; set; }
    public string AddedById { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Location { get; set; }
    public DateTime Date { get; set; }
    public TimeSpan? StartTime { get; set; }
    public TimeSpan? EndTime { get; set; }
    public decimal Price { get; set; }
    public string? BookingReference { get; set; }
    public string? Notes { get; set; }

    public Trip Trip { get; set; } = null!;
    public ApplicationUser AddedBy { get; set; } = null!;
}
