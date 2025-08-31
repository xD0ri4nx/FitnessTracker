using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessTracker.Models
{
    public class Exercise
    {
        [Key]
        public int ExerciseId { get; set; } 

        [Required]
        public string ExerciseName { get; set; } = string.Empty;

        public string? Video { get; set; } = string.Empty;

        public string? ExerciseDescription { get; set; } = string.Empty;

        public string? Equipment { get; set; } = string.Empty;

        // Navigation properties
        public virtual ICollection<WorkoutExercise> WorkoutExercises { get; set; } = new List<WorkoutExercise>();
    }
}
