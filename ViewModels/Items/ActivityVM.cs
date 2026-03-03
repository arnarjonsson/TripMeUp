using System.ComponentModel.DataAnnotations;

namespace TripMeUp.ViewModels.Items;

public class ActivityVM
{
    public int TripId { get; set; }
    public int? ActivityId { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }
    public string? Location { get; set; }

    [Required, DataType(DataType.Date)]
    public DateTime Date { get; set; }

    [DataType(DataType.Time)]
    [Display(Name = "Start Time")]
    public TimeSpan? StartTime { get; set; }

    [DataType(DataType.Time)]
    [Display(Name = "End Time")]
    public TimeSpan? EndTime { get; set; }

    [Range(0, 100000)]
    public decimal Price { get; set; }

    [Display(Name = "Booking Reference")]
    public string? BookingReference { get; set; }

    public string? Notes { get; set; }
}
