// IFoodRepository.cs
using FitnessTracker.Models;

namespace FitnessTracker.Repositories
{
    public interface IFoodRepository : IRepository<Food>
    {
        new Task UpdateAsync(Food food);
        Task<IEnumerable<Food>> GetByRecipeIdAsync(int recipeId);
    }
}

// FoodRepository.cs