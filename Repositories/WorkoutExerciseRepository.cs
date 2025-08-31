using FitnessTracker.Data;
using FitnessTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Repositories
{
    public class WorkoutExerciseRepository : Repository<WorkoutExercise, (int ExerciseId, int WorkoutPlanId, int WorkoutId)>
    {
        public WorkoutExerciseRepository(ApplicationDbContext context) : base(context)
        {
        }

        public IQueryable<WorkoutExercise> GetAll()
        {
            return _context.WorkoutExercises;
        }

        public async Task<WorkoutExercise?> GetByIdAsync((int ExerciseId, int WorkoutPlanId, int WorkoutId) id)
        {
            return await _context.WorkoutExercises
                .FirstOrDefaultAsync(we =>
                    we.Exercise != null && we.Exercise.ExerciseId == id.ExerciseId &&
                    // we.WorkoutPlanId == id.WorkoutPlanId && 
                    we.Workout != null && we.Workout.Id == id.WorkoutId);
        }

        public async Task<WorkoutExercise> AddAsync(WorkoutExercise workoutExercise)
        {
            _context.WorkoutExercises.Add(workoutExercise);
            await _context.SaveChangesAsync();
            return workoutExercise;
        }

        public async Task<WorkoutExercise> UpdateAsync(WorkoutExercise workoutExercise)
        {
            _context.Entry(workoutExercise).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return workoutExercise;
        }

        public async Task DeleteAsync(WorkoutExercise workoutExercise)
        {
            _context.WorkoutExercises.Remove(workoutExercise);
            await _context.SaveChangesAsync();
        }
    }
}