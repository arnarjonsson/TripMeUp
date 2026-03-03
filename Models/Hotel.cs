namespace TripMeUp.Models;

public class Hotel
{
    public int Id { get; set; }
    public int TripId { get; set; }
    public string AddedById { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public string? RoomType { get; set; }
    public decimal PricePerNight { get; set; }
    public string? BookingReference { get; set; }
    public string? Notes { get; set; }

    public int TotalNights => (CheckOutDate - CheckInDate).Days;
    public decimal TotalPrice => PricePerNight * TotalNights;

    public Trip Trip { get; set; } = null!;
    public ApplicationUser AddedBy { get; set; } = null!;
}
