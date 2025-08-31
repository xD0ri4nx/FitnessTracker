using FitnessTracker.Data;
using FitnessTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Repositories
{
    public class WorkoutRepository : Repository<Workout, int>
    {
        public readonly ApplicationDbContext _context;
       
        public IQueryable<Exercise> GetAllExercises()
        {
            return _context.Exercises;
        }


        public WorkoutRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public IQueryable<Workout> GetAll()
        {
            return _context.Workouts;
        }

        public async Task<Workout?> GetByIdAsync(int id)
        {
            return await _context.Workouts.FindAsync(id);
        }

        public async Task<Workout> AddAsync(Workout workout)
        {
            _context.Workouts.Add(workout);
            await _context.SaveChangesAsync();
            return workout;
        }

        public async Task<Workout> UpdateAsync(Workout workout)
        {
            _context.Entry(workout).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return workout;
        }

        public async Task DeleteAsync(int id)
        {
            var workout = await _context.Workouts.FindAsync(id);
            if (workout != null)
            {
                _context.Workouts.Remove(workout);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Workout>> GetByUserIdAsync(string userId)
        {
            return await _context.Workouts
                .Include(w => w.WorkoutExercises)
                .ThenInclude(we => we.Exercise)
                .Where(w => w.UserId == userId)
                .ToListAsync();
        }

        public async Task AddExerciseAsync(int workoutId, Exercise exercise)
        {
            var workout = await _context.Workouts
                .Include(w => w.WorkoutExercises)
                .FirstOrDefaultAsync(w => w.Id == workoutId);

            if (workout != null)
            {
                var workoutExercise = new WorkoutExercise
                {
                    Workout = workout, // Fix: Assign the Workout object instead of the workoutId
                    Exercise = exercise
                };

                workout.WorkoutExercises?.Add(workoutExercise);
                await _context.SaveChangesAsync();
            }
        }

        public async Task RemoveExerciseAsync(int workoutId, int exerciseId)
        {
            var workoutExercise = await _context.WorkoutExercises
                .FirstOrDefaultAsync(we => we.Workout!.Id == workoutId && we.Exercise!.ExerciseId == exerciseId);

            if (workoutExercise != null)
            {
                _context.WorkoutExercises.Remove(workoutExercise);
                await _context.SaveChangesAsync();
            }
        }
    }
}