using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Models
{
    public class WorkoutExercise
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ExerciseId { get; set; }

        [Required]
        public int WorkoutId { get; set; }

        [Required(ErrorMessage = "Sets is required")]
        [Range(1, 100, ErrorMessage = "Sets must be between 1 and 100")]
        public int Sets { get; set; } = 3;

        [Required(ErrorMessage = "Reps is required")]
        [Range(1, 1000, ErrorMessage = "Reps must be between 1 and 1000")]
        public int Reps { get; set; } = 10;

        // Navigation properties
        [ForeignKey("ExerciseId")]
        public virtual Exercise? Exercise { get; set; }
        
        [ForeignKey("WorkoutId")]
        public virtual Workout? Workout { get; set; }
    }
}