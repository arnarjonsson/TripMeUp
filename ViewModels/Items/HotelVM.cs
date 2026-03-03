using System.ComponentModel.DataAnnotations;

namespace TripMeUp.ViewModels.Items;

public class HotelVM
{
    public int TripId { get; set; }
    public int? HotelId { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Address { get; set; } = string.Empty;

    [Required, DataType(DataType.Date)]
    [Display(Name = "Check-In Date")]
    public DateTime CheckInDate { get; set; }

    [Required, DataType(DataType.Date)]
    [Display(Name = "Check-Out Date")]
    public DateTime CheckOutDate { get; set; }

    [Display(Name = "Room Type")]
    public string? RoomType { get; set; }

    [Range(0, 100000)]
    [Display(Name = "Price Per Night")]
    public decimal PricePerNight { get; set; }

    [Display(Name = "Booking Reference")]
    public string? BookingReference { get; set; }

    public string? Notes { get; set; }
}
