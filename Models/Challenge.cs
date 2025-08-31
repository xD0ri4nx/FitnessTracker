using System.ComponentModel.DataAnnotations;

namespace FitnessTracker.Models
{
    public class Challenge
    {
        public int Id { get; set; }
        
        [Required]
        public string Name { get; set; } = string.Empty;
        
        public string? Description { get; set; }
        
        public string? ImageUrl { get; set; }
        
        public int ParticipantCount { get; set; }
        
        public DateTime? StartDate { get; set; }
        
        public DateTime? EndDate { get; set; }
        
        public ICollection<ApplicationUser>? Participants { get; set; }
    }
} 