using FitnessTracker.Data;
using FitnessTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Repositories
{
    public class RecipeFoodRepository : IRecipeFoodRepository
    {
        private readonly ApplicationDbContext _context;

        public RecipeFoodRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<RecipeFood>> GetAllAsync()
        {
            return await _context.RecipeFoods
                .Include(rf => rf.Food)
                .Include(rf => rf.Recipe)
                .ToListAsync();
        }

        public async Task<RecipeFood> GetByIdsAsync(int foodId, int recipeId) => await _context.RecipeFoods
                .Include(rf => rf.Food)
                .Include(rf => rf.Recipe)
                .FirstOrDefaultAsync(rf => rf.FoodId == foodId && rf.RecipeId == recipeId);

        public async Task AddAsync(RecipeFood recipeFood)
        {
            await _context.RecipeFoods.AddAsync(recipeFood);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(RecipeFood recipeFood)
        {
            _context.RecipeFoods.Update(recipeFood);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int foodId, int recipeId)
        {
            var recipeFood = await GetByIdsAsync(foodId, recipeId);
            if (recipeFood != null)
            {
                _context.RecipeFoods.Remove(recipeFood);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<RecipeFood>> GetByRecipeIdAsync(int recipeId)
        {
            return await _context.RecipeFoods
                .Where(rf => rf.RecipeId == recipeId) // Fixed property name from 'recipe_ID' to 'RecipeId'
                .Include(rf => rf.Food)
                .ToListAsync();
        }
    }
}