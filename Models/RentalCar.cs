namespace TripMeUp.Models;

public class RentalCar
{
    public int Id { get; set; }
    public int TripId { get; set; }
    public string AddedById { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string CarType { get; set; } = string.Empty;
    public string PickupLocation { get; set; } = string.Empty;
    public string DropoffLocation { get; set; } = string.Empty;
    public DateTime PickupDate { get; set; }
    public DateTime DropoffDate { get; set; }
    public decimal PricePerDay { get; set; }
    public string? BookingReference { get; set; }
    public string? Notes { get; set; }

    public int TotalDays => (DropoffDate - PickupDate).Days;
    public decimal TotalPrice => PricePerDay * TotalDays;

    public Trip Trip { get; set; } = null!;
    public ApplicationUser AddedBy { get; set; } = null!;
}
