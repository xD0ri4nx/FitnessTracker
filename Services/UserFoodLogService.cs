using FitnessTracker.Models;
using FitnessTracker.Repositories;
using FitnessTracker.Services.Interfaces;

namespace FitnessTracker.Services
{
    public class UserFoodLogService : IUserFoodLogService
    {
        private readonly UserFoodLogRepository _userFoodLogRepository;

        public UserFoodLogService(UserFoodLogRepository userFoodLogRepository)
        {
            _userFoodLogRepository = userFoodLogRepository;
        }

        public async Task<IEnumerable<UserFoodLog>> GetUserFoodLogsForDateAsync(string userId, DateTime date)
        {
            return await _userFoodLogRepository.GetUserFoodLogsForDateAsync(userId, date);
        }

        public async Task AddFoodLogAsync(UserFoodLog foodLog)
        {
            if (foodLog.Quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");
            await _userFoodLogRepository.AddFoodLogAsync(foodLog);
        }

        public async Task DeleteFoodLogAsync(int id)
        {
            await _userFoodLogRepository.DeleteFoodLogAsync(id);
        }

        public async Task<(double Calories, double Protein, double Carbs, double Fats)> GetDailyTotalsAsync(string userId, DateTime date)
        {
            return await _userFoodLogRepository.GetDailyTotalsAsync(userId, date);
        }
    }
} 