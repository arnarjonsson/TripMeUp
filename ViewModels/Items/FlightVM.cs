using System.ComponentModel.DataAnnotations;

namespace TripMeUp.ViewModels.Items;

public class FlightVM
{
    public int TripId { get; set; }
    public int? FlightId { get; set; }

    [Required, MaxLength(100)]
    public string Airline { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    [Display(Name = "Flight Number")]
    public string FlightNumber { get; set; } = string.Empty;

    [Required, MaxLength(10)]
    [Display(Name = "Departure Airport")]
    public string DepartureAirport { get; set; } = string.Empty;

    [Required, MaxLength(10)]
    [Display(Name = "Arrival Airport")]
    public string ArrivalAirport { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Departure Time")]
    public DateTime DepartureTime { get; set; }

    [Required]
    [Display(Name = "Arrival Time")]
    public DateTime ArrivalTime { get; set; }

    [Range(0, 100000)]
    public decimal Price { get; set; }

    [Display(Name = "Booking Reference")]
    public string? BookingReference { get; set; }

    public string? Notes { get; set; }
}
