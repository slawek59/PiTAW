using System.ComponentModel.DataAnnotations;
using PiTAW.Core.Domain;

namespace PiTAW.Models;

// Data typed by the user in the movie form
public class MovieFormModel
{
    [Required(ErrorMessage = "Title is required.")]
    public string Title { get; set; } = "";

    public Genre Genre { get; set; }

    // Nullable, so an empty field is reported as missing and not as 0
    [Display(Name = "Duration (minutes)")]
    [Required(ErrorMessage = "Duration is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Duration must be at least 1 minute.")]
    public int? DurationMinutes { get; set; }
}
