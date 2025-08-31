using System.Collections.Generic;
using FitnessTracker.Models;
using System.ComponentModel.DataAnnotations;

namespace FitnessTracker.Models.ViewModels
{
    public class WorkoutCreateViewModel
    {
        public WorkoutViewModel Workout { get; set; } = new WorkoutViewModel();
        public List<ExerciseSelectViewModel> Exercises { get; set; } = new List<ExerciseSelectViewModel>();
        
        [Required(ErrorMessage = "Sets is required")]
        [Range(1, 100, ErrorMessage = "Sets must be between 1 and 100")]
        public int Sets { get; set; } = 3;

        [Required(ErrorMessage = "Reps is required")]
        [Range(1, 1000, ErrorMessage = "Reps must be between 1 and 1000")]
        public int Reps { get; set; } = 10;
    }
} 