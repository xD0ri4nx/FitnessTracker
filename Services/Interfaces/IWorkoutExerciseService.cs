using FitnessTracker.Models;

namespace FitnessTracker.Services
{
    public interface IWorkoutExerciseService
    {
        Task<IEnumerable<WorkoutExercise>> GetAllAsync();
        Task<WorkoutExercise> GetByIdsAsync(int exerciseId, int workoutId);
        Task<IEnumerable<WorkoutExercise>> GetByWorkoutIdAsync(int workoutId);
        Task CreateAsync(WorkoutExercise workoutExercise);
        Task UpdateAsync(WorkoutExercise workoutExercise);
        Task DeleteAsync(int exerciseId, int workoutId);
    }
}

