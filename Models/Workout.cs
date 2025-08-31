using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessTracker.Models
{
    public class Workout
    {
        //internal int workout_ID;

        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Workout Name is required")]
        [StringLength(100)]
        public string WorkoutName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? WorkoutDescription { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime Date { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Duration is required")]
        [Range(1, 480, ErrorMessage = "Duration must be between 1 and 480 minutes")]
        public int Duration { get; set; }

        [Range(0, 10000, ErrorMessage = "Calories burned must be between 0 and 10000")]
        public int CaloriesBurned { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Range(0, 1000, ErrorMessage = "Weight must be between 0 and 1000")]
        public decimal ExerciseWeight { get; set; }

        public string? UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual ApplicationUser? User { get; set; }

        public virtual ICollection<WorkoutExercise> WorkoutExercises { get; set; } = new List<WorkoutExercise>();

        [NotMapped]
        public TimeSpan DurationTimeSpan => TimeSpan.FromMinutes(Duration);
    }
}
