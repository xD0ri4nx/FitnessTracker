using FitnessTracker.Models;

namespace FitnessTracker.Services.Interfaces
{
    public interface IUserFoodLogService
    {
        Task<IEnumerable<UserFoodLog>> GetUserFoodLogsForDateAsync(string userId, DateTime date);
        Task AddFoodLogAsync(UserFoodLog foodLog);
        Task DeleteFoodLogAsync(int id);
        Task<(double Calories, double Protein, double Carbs, double Fats)> GetDailyTotalsAsync(string userId, DateTime date);
    }
} 