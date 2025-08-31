using FitnessTracker.Models;

namespace FitnessTracker.Repositories;

public interface IWorkoutRepository
{
    Task AddAsync(Workout workout);
    Task DeleteAsync(int id);
    Task<IEnumerable<Workout>> GetAllAsync();
    Task<Workout> GetByIdAsync(int id);
    Task<IEnumerable<Workout>> GetByUserIdAsync(string userId);
    Task UpdateAsync(Workout workout);
    Task AddExerciseAsync(int workoutId, Exercise exercise);
    Task RemoveExerciseAsync(int workoutId, int exerciseId);
}