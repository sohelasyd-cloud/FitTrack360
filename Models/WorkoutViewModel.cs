using System.ComponentModel.DataAnnotations;

namespace FitnessTracker.Models
{
    public class WorkoutViewModel
    {
        public int WorkoutId { get; set; }

        [Required(ErrorMessage = "Please select an exercise type")]
        [Display(Name = "Exercise Type")]
        public string ExerciseType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Duration is required")]
        [Range(1, 1440, ErrorMessage = "Duration must be between 1 and 1440 minutes")]
        [Display(Name = "Duration (minutes)")]
        public int DurationMinutes { get; set; }

        [Required(ErrorMessage = "Calories burned is required")]
        [Range(0, 10000, ErrorMessage = "Calories must be between 0 and 10000")]
        [Display(Name = "Calories Burned")]
        public int CaloriesBurned { get; set; }

        [Required]
        [Display(Name = "Workout Date")]
        [DataType(DataType.Date)]
        public DateTime WorkoutDate { get; set; } = DateTime.Now;

        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
        [Display(Name = "Notes")]
        public string? Notes { get; set; }

        [Required]
        [Display(Name = "Intensity Level")]
        public string Intensity { get; set; } = "Medium";
    }
}