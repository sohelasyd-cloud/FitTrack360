using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace FitnessTracker.Models
{
    // IMPORTANT: User MUST inherit from IdentityUser for ASP.NET Core Identity
    public class User : IdentityUser
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }

        [Range(0, 300)]
        public double? Weight { get; set; } // in kg

        [Range(0, 300)]
        public double? Height { get; set; } // in cm

        public string? Gender { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual ICollection<Workout> Workouts { get; set; } = new List<Workout>();
        public virtual ICollection<Goal> Goals { get; set; } = new List<Goal>();
        public virtual ICollection<Friendship> FriendshipsInitiated { get; set; } = new List<Friendship>();
        public virtual ICollection<Friendship> FriendshipsReceived { get; set; } = new List<Friendship>();
    }
}