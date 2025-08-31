using FitnessTracker.Data;
using FitnessTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Repositories
{
    public class ExerciseRepository : Repository<Exercise, int>
    {
        public ExerciseRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override async Task<Exercise?> GetByIdAsync(int id)
        {
            return await _context.Exercises
                .FirstOrDefaultAsync(e => e.ExerciseId == id);
        }

        public async Task<IEnumerable<Exercise>> GetAllExercisesAsync()
        {
            return await _context.Exercises
                .OrderBy(e => e.ExerciseName)
                .ToListAsync();
        }

        public async Task<bool> ExerciseExistsAsync(int id)
        {
            return await _context.Exercises.AnyAsync(e => e.ExerciseId == id);
        }

        public async Task<IEnumerable<Exercise>> GetByEquipmentAsync(string equipment)
        {
            if (string.IsNullOrEmpty(equipment))
                throw new ArgumentException("Equipment cannot be null or empty.", nameof(equipment));

            try
            {
                return await _context.Exercises
                    .Where(e => e.Equipment == equipment)
                    .Include(e => e.WorkoutExercises)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                // Consider logging the exception
                throw new InvalidOperationException($"Failed to retrieve exercises for equipment: {equipment}", ex);
            }
        }

        public async Task<Exercise> AddAsync(Exercise exercise)
        {
            _context.Exercises.Add(exercise);
            await _context.SaveChangesAsync();
            return exercise;
        }

        public async Task<Exercise> UpdateAsync(Exercise exercise)
        {
            _context.Entry(exercise).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return exercise;
        }

        public async Task DeleteAsync(int id)
        {
            var exercise = await _context.Exercises.FindAsync(id);
            if (exercise != null)
            {
                _context.Exercises.Remove(exercise);
                await _context.SaveChangesAsync();
            }
        }
    }
}