using FitnessTracker.Models;
using FitnessTracker.Repositories;

namespace FitnessTracker.Services
{
    public class RecipeService : IRecipeService
    {
        private readonly IRecipeRepository _recipeRepository;

        public RecipeService(IRecipeRepository recipeRepository)
        {
            _recipeRepository = recipeRepository;
        }

        public async Task<IEnumerable<Recipe>> GetAllAsync()
        {
            return await _recipeRepository.GetAllAsync();
        }

        public async Task<Recipe> GetByIdAsync(int id)
        {
            return await _recipeRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Recipe>> GetByUserIdAsync(int userId)
        {
            return await _recipeRepository.GetByUserIdAsync(userId);
        }

        public async Task CreateAsync(Recipe recipe)
        {
            if (recipe.Proteins < 0 || recipe.Carbohydrates < 0 || recipe.Fats < 0)
                throw new ArgumentException("Nutritional values cannot be negative.");
            await _recipeRepository.AddAsync(recipe);
        }

        public async Task UpdateAsync(Recipe recipe)
        {
            await _recipeRepository.UpdateAsync(recipe);
        }

        public async Task DeleteAsync(int id)
        {
            await _recipeRepository.DeleteAsync(id);
        }
    }
}