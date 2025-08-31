using FitnessTracker.Data;
using FitnessTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Repositories
{
    public class RecipeRepository : Repository<Recipe>, IRecipeRepository
    {
        public RecipeRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Recipe>> GetByUserIdAsync(string userId)
        {
            return await _context.Recipes
                .Include(r => r.RecipeFoods)
                .ThenInclude(rf => rf.Food)
                .Where(r => r.UserId == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Recipe>> GetByUserIdAsync(int userId)
        {
            return await _context.Recipes
                .Include(r => r.RecipeFoods)
                .ThenInclude(rf => rf.Food)
                .Where(r => r.UserId == userId.ToString())
                .ToListAsync();
        }
    }
}