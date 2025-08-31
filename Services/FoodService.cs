using FitnessTracker.Models;
using FitnessTracker.Repositories;
using FitnessTracker.Services.Interfaces;

namespace FitnessTracker.Services
{
    public class FoodService : IFoodService
    {
        private readonly FoodRepository _foodRepository;

        public FoodService(FoodRepository foodRepository)
        {
            _foodRepository = foodRepository;
        }

        public async Task<IEnumerable<Food>> GetAllFoodsAsync()
        {
            return await _foodRepository.GetAllFoodsAsync();
        }

        public async Task<Food> GetFoodByIdAsync(int id)
        {
            return await _foodRepository.GetFoodByIdAsync(id);
        }

        public async Task AddFoodAsync(Food food)
        {
            if (food.Protein < 0 || food.Carbs < 0 || food.Fats < 0)
                throw new ArgumentException("Nutritional values cannot be negative.");
            await _foodRepository.AddFoodAsync(food);
        }

        public async Task UpdateFoodAsync(Food food)
        {
            if (food.Protein < 0 || food.Carbs < 0 || food.Fats < 0)
                throw new ArgumentException("Nutritional values cannot be negative.");
            await _foodRepository.UpdateFoodAsync(food);
        }

        public async Task DeleteFoodAsync(int id)
        {
            await _foodRepository.DeleteFoodAsync(id);
        }
    }
}