using System.ComponentModel.DataAnnotations;

namespace TripMeUp.ViewModels.Items;

public class RentalCarVM
{
    public int TripId { get; set; }
    public int? RentalCarId { get; set; }

    [Required, MaxLength(100)]
    public string Company { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    [Display(Name = "Car Type")]
    public string CarType { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    [Display(Name = "Pickup Location")]
    public string PickupLocation { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    [Display(Name = "Drop-off Location")]
    public string DropoffLocation { get; set; } = string.Empty;

    [Required, DataType(DataType.Date)]
    [Display(Name = "Pickup Date")]
    public DateTime PickupDate { get; set; }

    [Required, DataType(DataType.Date)]
    [Display(Name = "Drop-off Date")]
    public DateTime DropoffDate { get; set; }

    [Range(0, 10000)]
    [Display(Name = "Price Per Day")]
    public decimal PricePerDay { get; set; }

    [Display(Name = "Booking Reference")]
    public string? BookingReference { get; set; }

    public string? Notes { get; set; }
}
