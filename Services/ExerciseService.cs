using FitnessTracker.Data;
using FitnessTracker.Models;
using Microsoft.EntityFrameworkCore;
using FitnessTracker.Services.Interfaces;
using FitnessTracker.Repositories;

namespace FitnessTracker.Services
{
    public class ExerciseService : IExerciseService
    {
        private readonly ExerciseRepository _exerciseRepository;

        public ExerciseService(ExerciseRepository exerciseRepository)
        {
            _exerciseRepository = exerciseRepository;
        }

        public async Task<IEnumerable<Exercise>> GetAllExercisesAsync()
        {
            return await _exerciseRepository.GetAllExercisesAsync();
        }

        public async Task<Exercise?> GetExerciseByIdAsync(int id)
        {
            return await _exerciseRepository.GetByIdAsync(id);
        }

        public async Task<Exercise> CreateExerciseAsync(Exercise exercise)
        {
            // Validate exercise name uniqueness
            var existingExercise = await _exerciseRepository.GetAllExercisesAsync();
            if (existingExercise.Any(e => e.ExerciseName.Equals(exercise.ExerciseName, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException($"An exercise with the name '{exercise.ExerciseName}' already exists.");
            }

            // Add the exercise using the repository
            await _exerciseRepository.AddAsync(exercise);
            return exercise;
        }

        public async Task<Exercise> UpdateExerciseAsync(Exercise exercise)
        {
            // Check if exercise exists
            var existingExercise = await _exerciseRepository.GetByIdAsync(exercise.ExerciseId);
            if (existingExercise == null)
            {
                throw new KeyNotFoundException($"Exercise with ID {exercise.ExerciseId} not found.");
            }

            // Check for name uniqueness if name is being changed
            if (!existingExercise.ExerciseName.Equals(exercise.ExerciseName, StringComparison.OrdinalIgnoreCase))
            {
                var allExercises = await _exerciseRepository.GetAllExercisesAsync();
                if (allExercises.Any(e => e.ExerciseName.Equals(exercise.ExerciseName, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new InvalidOperationException($"An exercise with the name '{exercise.ExerciseName}' already exists.");
                }
            }

            // Update the exercise using the repository
            await _exerciseRepository.UpdateAsync(exercise);
            return exercise;
        }

        public async Task DeleteExerciseAsync(int id)
        {
            var exercise = await _exerciseRepository.GetByIdAsync(id);
            if (exercise == null)
            {
                throw new KeyNotFoundException($"Exercise with ID {id} not found.");
            }

            await _exerciseRepository.DeleteAsync(id);
        }

        public async Task<bool> ExerciseExistsAsync(int id)
        {
            return await _exerciseRepository.ExerciseExistsAsync(id);
        }
    }
}