using FitnessTracker.Models;
using FitnessTracker.Repositories;
using FitnessTracker.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Services
{
    public class WorkoutService : IWorkoutService
    {
        private readonly WorkoutRepository _workoutRepository;
        private readonly WorkoutExerciseRepository _workoutExerciseRepository;

        public WorkoutService(WorkoutRepository workoutRepository, WorkoutExerciseRepository workoutExerciseRepository)
        {
            _workoutRepository = workoutRepository;
            _workoutExerciseRepository = workoutExerciseRepository;
        }

        public async Task<IEnumerable<Workout>> GetWorkoutsByUserIdAsync(string userId)
        {
            return await _workoutRepository.GetAll()
                .Where(w => w.UserId == userId)
                .Include(w => w.WorkoutExercises)
                .ThenInclude(we => we.Exercise)
                .OrderByDescending(w => w.Date)
                .ToListAsync();
        }

        public async Task<Workout?> GetWorkoutByIdAsync(int id)
        {
            return await _workoutRepository.GetAll()
                .Include(w => w.WorkoutExercises)
                .ThenInclude(we => we.Exercise)
                .FirstOrDefaultAsync(w => w.Id == id);
        }

        public async Task<Workout> CreateWorkoutAsync(Workout workout)
        {
            return await _workoutRepository.AddAsync(workout);
        }

        public async Task<Workout> UpdateWorkoutAsync(Workout workout)
        {
            var existingWorkout = await _workoutRepository.GetByIdAsync(workout.Id);
            if (existingWorkout == null)
            {
                throw new KeyNotFoundException($"Workout with ID {workout.Id} not found.");
            }

            return await _workoutRepository.UpdateAsync(workout);
        }

        public async Task DeleteWorkoutAsync(int id)
        {
            var workout = await _workoutRepository.GetByIdAsync(id);
            if (workout == null)
            {
                throw new KeyNotFoundException($"Workout with ID {id} not found.");
            }

            await _workoutRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<Workout>> GetRecentWorkoutsAsync(string userId, int count = 5)
        {
            return await _workoutRepository.GetAll()
                .Where(w => w.UserId == userId)
                .OrderByDescending(w => w.Date)
                .Take(count)
                .ToListAsync();
        }

        public async Task<int> GetTotalWorkoutsCountAsync(string userId)
        {
            return await _workoutRepository.GetAll()
                .CountAsync(w => w.UserId == userId);
        }

        public async Task<int> GetTotalCaloriesBurnedAsync(string userId)
        {
            return await _workoutRepository.GetAll()
                .Where(w => w.UserId == userId)
                .SumAsync(w => w.CaloriesBurned);
        }

        public async Task AddExerciseAsync(int workoutId, int exerciseId, int sets, int reps)
        {
            var workout = await _workoutRepository._context.Workouts
                .Include(w => w.WorkoutExercises)
                .FirstOrDefaultAsync(w => w.Id == workoutId);

            if (workout == null)
            {
                throw new KeyNotFoundException($"Workout with ID {workoutId} not found");
            }

            var exercise = await _workoutRepository._context.Exercises.FindAsync(exerciseId);
            if (exercise == null)
            {
                throw new KeyNotFoundException($"Exercise with ID {exerciseId} not found");
            }

            var workoutExercise = new WorkoutExercise
            {
                WorkoutId = workoutId,
                ExerciseId = exerciseId,
                Sets = sets,
                Reps = reps
            };

            workout.WorkoutExercises.Add(workoutExercise);
            await _workoutRepository._context.SaveChangesAsync();
        }

        public async Task RemoveExerciseAsync(int workoutId, int exerciseId)
        {
            var workoutExercise = await _workoutExerciseRepository.GetAll()
                .FirstOrDefaultAsync(we => we.WorkoutId == workoutId && we.ExerciseId == exerciseId);

            if (workoutExercise == null)
                throw new KeyNotFoundException($"Exercise {exerciseId} not found in workout {workoutId}");

            await _workoutExerciseRepository.DeleteAsync(workoutExercise);
        }

        public async Task<IEnumerable<Workout>> GetAllWorkoutsAsync()
        {
            return await _workoutRepository.GetAll().ToListAsync();
        }

        public async Task<IEnumerable<Exercise>> GetAllExercisesAsync()
        {
            // Query all exercises directly from the context
            return await _workoutRepository._context.Exercises.ToListAsync();
        }
    }
}
