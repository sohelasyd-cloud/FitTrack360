using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessTracker.Models
{
    public class Workout
    {
        [Key]
        public int WorkoutId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string ExerciseType { get; set; } = string.Empty;

        [Required]
        [Range(1, 1440)] // Max 24 hours in minutes
        public int DurationMinutes { get; set; }

        [Range(0, 10000)]
        public int CaloriesBurned { get; set; }

        public DateTime WorkoutDate { get; set; } = DateTime.Now;

        [StringLength(500)]
        public string? Notes { get; set; }

        [Required]
        public string Intensity { get; set; } = "Medium"; // Low, Medium, High

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation property
        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;
    }
}