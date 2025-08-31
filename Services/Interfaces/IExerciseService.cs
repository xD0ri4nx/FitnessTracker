// IExerciseService.cs
using FitnessTracker.Models;

namespace FitnessTracker.Services.Interfaces
{
    public interface IExerciseService
    {
        Task<IEnumerable<Exercise>> GetAllExercisesAsync();
        Task<Exercise?> GetExerciseByIdAsync(int id);
        Task<Exercise> CreateExerciseAsync(Exercise exercise);
        Task<Exercise> UpdateExerciseAsync(Exercise exercise);
        Task DeleteExerciseAsync(int id);
        Task<bool> ExerciseExistsAsync(int id);
    }
}

// ExerciseService.cs