using System.ComponentModel.DataAnnotations;

namespace FitnessTracker.Models
{
    public class GoalViewModel
    {
        public int GoalId { get; set; }

        [Required(ErrorMessage = "Goal name is required")]
        [StringLength(200, ErrorMessage = "Goal name cannot exceed 200 characters")]
        [Display(Name = "Goal Name")]
        public string GoalName { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Please select a goal type")]
        [Display(Name = "Goal Type")]
        public string GoalType { get; set; } = "Weight";

        [Required(ErrorMessage = "Target value is required")]
        [Range(0.1, double.MaxValue, ErrorMessage = "Target value must be greater than 0")]
        [Display(Name = "Target Value")]
        public double TargetValue { get; set; }

        [Display(Name = "Current Progress")]
        public double CurrentValue { get; set; } = 0;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; } = DateTime.Now;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Target Date")]
        public DateTime TargetDate { get; set; }

        [Display(Name = "Completed")]
        public bool IsCompleted { get; set; }

        public double ProgressPercentage 
        { 
            get 
            {
                if (TargetValue <= 0) return 0;
                var percentage = (CurrentValue / TargetValue) * 100;
                return Math.Min(percentage, 100);
            }
        }

        public int DaysRemaining 
        { 
            get 
            {
                return (TargetDate - DateTime.Now).Days;
            }
        }
    }
}