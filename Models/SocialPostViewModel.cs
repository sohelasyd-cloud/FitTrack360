using System.ComponentModel.DataAnnotations;

namespace FitnessTracker.Models
{
    public class SocialPostViewModel
    {
        public int PostId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [Display(Name = "User Name")]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [StringLength(1000, ErrorMessage = "Post content cannot exceed 1000 characters")]
        [Display(Name = "Post Content")]
        public string PostContent { get; set; } = string.Empty;

        [Display(Name = "Post Date")]
        public DateTime PostDate { get; set; } = DateTime.Now;

        [Display(Name = "Likes")]
        public int LikesCount { get; set; } = 0;

        public bool IsLikedByCurrentUser { get; set; }

        public int? WorkoutId { get; set; }
        public string? WorkoutType { get; set; }
        public int? CaloriesBurned { get; set; }
        public int? DurationMinutes { get; set; }

        public int? GoalId { get; set; }
        public string? GoalName { get; set; }
        public bool? GoalCompleted { get; set; }

        public string TimeAgo
        {
            get
            {
                var timeSpan = DateTime.Now - PostDate;

                if (timeSpan.TotalMinutes < 1)
                    return "Just now";
                if (timeSpan.TotalMinutes < 60)
                    return $"{(int)timeSpan.TotalMinutes} minutes ago";
                if (timeSpan.TotalHours < 24)
                    return $"{(int)timeSpan.TotalHours} hours ago";
                if (timeSpan.TotalDays < 7)
                    return $"{(int)timeSpan.TotalDays} days ago";
                if (timeSpan.TotalDays < 30)
                    return $"{(int)(timeSpan.TotalDays / 7)} weeks ago";
                
                return PostDate.ToShortDateString();
            }
        }
    }
}