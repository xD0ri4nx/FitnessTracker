using FitnessTracker.Data;
using FitnessTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Repositories
{
    public class UserFoodLogRepository
    {
        private readonly ApplicationDbContext _context;

        public UserFoodLogRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<UserFoodLog>> GetUserFoodLogsForDateAsync(string userId, DateTime date)
        {
            return await _context.UserFoodLogs
                .Include(uf => uf.Food)
                .Where(uf => uf.UserId == userId && uf.Date.Date == date.Date)
                .ToListAsync();
        }

        public async Task AddFoodLogAsync(UserFoodLog foodLog)
        {
            await _context.UserFoodLogs.AddAsync(foodLog);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteFoodLogAsync(int id)
        {
            var foodLog = await _context.UserFoodLogs.FindAsync(id);
            if (foodLog != null)
            {
                _context.UserFoodLogs.Remove(foodLog);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<(double Calories, double Protein, double Carbs, double Fats)> GetDailyTotalsAsync(string userId, DateTime date)
        {
            var logs = await _context.UserFoodLogs
                .Include(uf => uf.Food)
                .Where(uf => uf.UserId == userId && uf.Date.Date == date.Date)
                .ToListAsync();

            return (
                Calories: logs.Sum(uf => uf.Food.Calories * uf.Quantity),
                Protein: logs.Sum(uf => uf.Food.Protein * uf.Quantity),
                Carbs: logs.Sum(uf => uf.Food.Carbs * uf.Quantity),
                Fats: logs.Sum(uf => uf.Food.Fats * uf.Quantity)
            );
        }
    }
} 