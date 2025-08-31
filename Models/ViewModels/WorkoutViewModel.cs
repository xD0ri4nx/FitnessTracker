using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FitnessTracker.Models.ViewModels
{
    public class WorkoutViewModel
    {
        // Workout properties
        public int Id { get; set; }

        [Required]
        [Display(Name = "Workout Name")]
        public string WorkoutName { get; set; } = string.Empty;

        [Display(Name = "Description")]
        public string? WorkoutDescription { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Today;

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Duration must be greater than 0.")]
        public int Duration { get; set; }

        [Range(0, int.MaxValue)]
        [Display(Name = "Calories Burned")]
        public int CaloriesBurned { get; set; }

        [Range(0, double.MaxValue)]
        [Display(Name = "Exercise Weight")]
        public decimal ExerciseWeight { get; set; }

        public string? UserId { get; set; }

        // For exercise selection in the UI
        [Required]
        [Display(Name = "Exercise")]
        public int ExerciseId { get; set; }

        // Dropdown list for exercises
        public IEnumerable<ExerciseItem>? Exercises { get; set; }

        // Exercise details (optional, for display or editing)
        public string? ExerciseName { get; set; }
        public string? ExerciseDescription { get; set; }
        public string? Equipment { get; set; }
        public string? Video { get; set; }

        public int Sets { get; set; }
        public int Reps { get; set; }
    }

    // Helper class for dropdowns
    public class ExerciseItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
