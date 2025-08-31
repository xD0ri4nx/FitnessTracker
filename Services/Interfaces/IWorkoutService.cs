using FitnessTracker.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FitnessTracker.Services.Interfaces
{
    public interface IWorkoutService
    {
        Task<IEnumerable<Workout>> GetAllWorkoutsAsync();
        Task<Workout?> GetWorkoutByIdAsync(int id);
        Task<Workout> CreateWorkoutAsync(Workout workout);
        Task<Workout> UpdateWorkoutAsync(Workout workout);
        Task DeleteWorkoutAsync(int id);
        Task<IEnumerable<Exercise>> GetAllExercisesAsync();
        Task AddExerciseAsync(int workoutId, int exerciseId, int sets, int reps);
        Task RemoveExerciseAsync(int workoutId, int exerciseId);
    }
}

