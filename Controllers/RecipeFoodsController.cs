using FitnessTracker.Models;
using FitnessTracker.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessTracker.Controllers
{
    public class RecipeFoodsController : Controller
    {
        private readonly IRecipeFoodService _recipeFoodService;

        public RecipeFoodsController(IRecipeFoodService recipeFoodService)
        {
            _recipeFoodService = recipeFoodService;
        }

        public async Task<IActionResult> Index()
        {
            var recipeFoods = await _recipeFoodService.GetAllAsync();
            return View(recipeFoods);
        }

        public async Task<IActionResult> Details(int foodId, int recipeId)
        {
            var recipeFood = await _recipeFoodService.GetByIdsAsync(foodId, recipeId);
            if (recipeFood == null)
                return NotFound();
            return View(recipeFood);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RecipeFood recipeFood)
        {
            if (ModelState.IsValid)
            {
                await _recipeFoodService.CreateAsync(recipeFood);
                return RedirectToAction(nameof(Index));
            }
            return View(recipeFood);
        }

        public async Task<IActionResult> Edit(int foodId, int recipeId)
        {
            var recipeFood = await _recipeFoodService.GetByIdsAsync(foodId, recipeId);
            if (recipeFood == null)
                return NotFound();
            return View(recipeFood);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int foodId, int recipeId, RecipeFood recipeFood)
        {
            // Fixing the property names to match the correct ones in the RecipeFood class
            if (foodId != recipeFood.FoodId || recipeId != recipeFood.RecipeId)
                return BadRequest();

            if (ModelState.IsValid)
            {
                await _recipeFoodService.UpdateAsync(recipeFood);
                return RedirectToAction(nameof(Index));
            }
            return View(recipeFood);
        }

        public async Task<IActionResult> Delete(int foodId, int recipeId)
        {
            var recipeFood = await _recipeFoodService.GetByIdsAsync(foodId, recipeId);
            if (recipeFood == null)
                return NotFound();
            return View(recipeFood);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int foodId, int recipeId)
        {
            await _recipeFoodService.DeleteAsync(foodId, recipeId);
            return RedirectToAction(nameof(Index));
        }
    }
}