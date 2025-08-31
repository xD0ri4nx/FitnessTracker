// IRecipeFoodService.cs
using FitnessTracker.Models;

namespace FitnessTracker.Services
{
    public interface IRecipeFoodService
    {
        Task<IEnumerable<RecipeFood>> GetAllAsync();
        Task<RecipeFood> GetByIdsAsync(int foodId, int recipeId);
        Task<IEnumerable<RecipeFood>> GetByRecipeIdAsync(int recipeId);
        Task CreateAsync(RecipeFood recipeFood);
        Task UpdateAsync(RecipeFood recipeFood);
        Task DeleteAsync(int foodId, int recipeId);
    }
}

// RecipeFoodService.cs