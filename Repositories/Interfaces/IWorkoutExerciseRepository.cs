// IWorkoutExerciseRepository.cs
using FitnessTracker.Models;

namespace FitnessTracker.Repositories
{
    public interface IWorkoutExerciseRepository
    {
        Task<IEnumerable<WorkoutExercise>> GetAllAsync();
        Task<WorkoutExercise> GetByIdsAsync(int exerciseId, int workoutId);
        Task AddAsync(WorkoutExercise workoutExercise);
        Task UpdateAsync(WorkoutExercise workoutExercise);
        Task DeleteAsync(int exerciseId, int workoutId);
        Task<IEnumerable<WorkoutExercise>> GetByWorkoutIdAsync(int workoutId);
    }
}

