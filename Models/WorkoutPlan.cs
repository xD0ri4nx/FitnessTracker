using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessTracker.Models
{
    public class WorkoutPlan
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [StringLength(50)]
        public string Category { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Difficulty { get; set; } = string.Empty;

        [Range(1, 480)] // 1 minute to 8 hours
        public int? Duration { get; set; }

        [StringLength(200)]
        public string? ImageUrl { get; set; }

        public string? UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual ApplicationUser? User { get; set; }

        public virtual ICollection<WorkoutExercise> WorkoutExercises { get; set; } = new List<WorkoutExercise>();

        [NotMapped]
        public int Progress { get; set; } = 0;

        [NotMapped]
        public TimeSpan? DurationTimeSpan => Duration.HasValue ? TimeSpan.FromMinutes(Duration.Value) : null;
    }
} 