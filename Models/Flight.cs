namespace TripMeUp.Models;

public class Flight
{
    public int Id { get; set; }
    public int TripId { get; set; }
    public string AddedById { get; set; } = string.Empty;
    public string Airline { get; set; } = string.Empty;
    public string FlightNumber { get; set; } = string.Empty;
    public string DepartureAirport { get; set; } = string.Empty;
    public string ArrivalAirport { get; set; } = string.Empty;
    public DateTime DepartureTime { get; set; }
    public DateTime ArrivalTime { get; set; }
    public decimal Price { get; set; }
    public string? BookingReference { get; set; }
    public string? Notes { get; set; }

    public Trip Trip { get; set; } = null!;
    public ApplicationUser AddedBy { get; set; } = null!;
}
