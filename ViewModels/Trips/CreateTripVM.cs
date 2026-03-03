using System.ComponentModel.DataAnnotations;
using TripMeUp.Models;

namespace TripMeUp.ViewModels.Trips;

public class CreateTripVM
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required, MaxLength(100)]
    public string Destination { get; set; } = string.Empty;

    [Required, DataType(DataType.Date)]
    [Display(Name = "Start Date")]
    public DateTime StartDate { get; set; } = DateTime.Today;

    [Required, DataType(DataType.Date)]
    [Display(Name = "End Date")]
    public DateTime EndDate { get; set; } = DateTime.Today.AddDays(7);

    public string CoverColor { get; set; } = "from-indigo-500 to-violet-600";
}
