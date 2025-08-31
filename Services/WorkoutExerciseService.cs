using FitnessTracker.Models;
using FitnessTracker.Repositories;

namespace FitnessTracker.Services
{
    public class WorkoutExerciseService : IWorkoutExerciseService
    {
        private readonly IWorkoutExerciseRepository _workoutExerciseRepository;

        public WorkoutExerciseService(IWorkoutExerciseRepository workoutExerciseRepository)
        {
            _workoutExerciseRepository = workoutExerciseRepository;
        }

        public async Task<IEnumerable<WorkoutExercise>> GetAllAsync()
        {
            return await _workoutExerciseRepository.GetAllAsync();
        }

        public async Task<WorkoutExercise> GetByIdsAsync(int exerciseId, int workoutId)
        {
            return await _workoutExerciseRepository.GetByIdsAsync(exerciseId, workoutId);
        }

        public async Task<IEnumerable<WorkoutExercise>> GetByWorkoutIdAsync(int workoutId)
        {
            return await _workoutExerciseRepository.GetByWorkoutIdAsync(workoutId);
        }

        public async Task CreateAsync(WorkoutExercise workoutExercise)
        {
            await _workoutExerciseRepository.AddAsync(workoutExercise);
        }

        public async Task UpdateAsync(WorkoutExercise workoutExercise)
        {
            await _workoutExerciseRepository.UpdateAsync(workoutExercise);
        }

        public async Task DeleteAsync(int exerciseId, int workoutId)
        {
            await _workoutExerciseRepository.DeleteAsync(exerciseId, workoutId);
        }
    }
}