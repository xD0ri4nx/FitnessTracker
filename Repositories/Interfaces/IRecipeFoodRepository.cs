// IRecipeFoodRepository.cs
using FitnessTracker.Models;

namespace FitnessTracker.Repositories
{
    public interface IRecipeFoodRepository
    {
        Task<IEnumerable<RecipeFood>> GetAllAsync();
        Task<RecipeFood> GetByIdsAsync(int foodId, int recipeId);
        Task AddAsync(RecipeFood recipeFood);
        Task UpdateAsync(RecipeFood recipeFood);
        Task DeleteAsync(int foodId, int recipeId);
        Task<IEnumerable<RecipeFood>> GetByRecipeIdAsync(int recipeId);
    }
}

// RecipeFoodRepository.cs