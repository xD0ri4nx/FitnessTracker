// IRecipeRepository.cs
using FitnessTracker.Models;

namespace FitnessTracker.Repositories
{
    public interface IRecipeRepository : IRepository<Recipe>
    {
        Task<IEnumerable<Recipe>> GetByUserIdAsync(string userId);
        Task<IEnumerable<Recipe>> GetByUserIdAsync(int userId);
    }
}

// RecipeRepository.cs