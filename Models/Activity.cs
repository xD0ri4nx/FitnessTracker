using System.ComponentModel.DataAnnotations;

namespace FitnessTracker.Models
{
    public class Activity
    {
        public int Id { get; set; }
        
        [Required]
        public string Name { get; set; } = string.Empty;
        
        public DateTime? ScheduledTime { get; set; }
        
        public int? Duration { get; set; } // in minutes
        
        public string? Type { get; set; } // Personal Training, Group Session, etc.
        
        public string? TrainerName { get; set; }
        
        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }
    }
} 