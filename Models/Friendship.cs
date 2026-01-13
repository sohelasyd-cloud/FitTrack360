using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessTracker.Models
{
    public class Friendship
    {
        [Key]
        public int FriendshipId { get; set; }

        [Required]
        public string RequesterId { get; set; } = string.Empty;

        [Required]
        public string ReceiverId { get; set; } = string.Empty;

        [Required]
        public string Status { get; set; } = "Pending"; // Pending, Accepted, Rejected

        public DateTime RequestedAt { get; set; } = DateTime.Now;

        public DateTime? AcceptedAt { get; set; }

        // Navigation properties
        [ForeignKey("RequesterId")]
        public virtual User Requester { get; set; } = null!;

        [ForeignKey("ReceiverId")]
        public virtual User Receiver { get; set; } = null!;
    }
}