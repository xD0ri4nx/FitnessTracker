using FitnessTracker.Models;
using FitnessTracker.Repositories;

namespace FitnessTracker.Services
{
    public class RecipeFoodService : IRecipeFoodService
    {
        private readonly IRecipeFoodRepository _recipeFoodRepository;

        public RecipeFoodService(IRecipeFoodRepository recipeFoodRepository)
        {
            _recipeFoodRepository = recipeFoodRepository;
        }

        public async Task<IEnumerable<RecipeFood>> GetAllAsync()
        {
            return await _recipeFoodRepository.GetAllAsync();
        }

        public async Task<RecipeFood> GetByIdsAsync(int foodId, int recipeId)
        {
            return await _recipeFoodRepository.GetByIdsAsync(foodId, recipeId);
        }

        public async Task<IEnumerable<RecipeFood>> GetByRecipeIdAsync(int recipeId)
        {
            return await _recipeFoodRepository.GetByRecipeIdAsync(recipeId);
        }

        public async Task CreateAsync(RecipeFood recipeFood)
        {
            await _recipeFoodRepository.AddAsync(recipeFood);
        }

        public async Task UpdateAsync(RecipeFood recipeFood)
        {
            await _recipeFoodRepository.UpdateAsync(recipeFood);
        }

        public async Task DeleteAsync(int foodId, int recipeId)
        {
            await _recipeFoodRepository.DeleteAsync(foodId, recipeId);
        }
    }
}