using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FitnessTracker.Models;
using FitnessTracker.Services.Interfaces;
using System.Security.Claims;

namespace FitnessTracker.Controllers
{
    public class NutritionController : Controller
    {
        private readonly IFoodService _foodService;
        private readonly IUserFoodLogService _userFoodLogService;

        public NutritionController(IFoodService foodService, IUserFoodLogService userFoodLogService)
        {
            _foodService = foodService;
            _userFoodLogService = userFoodLogService;
        }

        [Authorize]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdmin = User.IsInRole("Admin");

            if (isAdmin)
            {
                var foods = await _foodService.GetAllFoodsAsync();
                return View("AdminIndex", foods);
            }
            else
            {
                var today = DateTime.Today;
                var userFoodLogs = await _userFoodLogService.GetUserFoodLogsForDateAsync(userId, today);
                var dailyTotals = await _userFoodLogService.GetDailyTotalsAsync(userId, today);

                ViewBag.DailyTotals = dailyTotals;
                ViewBag.Foods = await _foodService.GetAllFoodsAsync();
                return View("UserIndex", userFoodLogs);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddFood(Food food)
        {
            if (ModelState.IsValid)
            {
                await _foodService.AddFoodAsync(food);
                return RedirectToAction(nameof(Index));
            }
            return View("AdminIndex", await _foodService.GetAllFoodsAsync());
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddFoodLog(int foodId, double quantity)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var foodLog = new UserFoodLog
            {
                UserId = userId,
                FoodId = foodId,
                Quantity = quantity,
                Date = DateTime.Now
            };

            await _userFoodLogService.AddFoodLogAsync(foodLog);
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> DeleteFoodLog(int id)
        {
            await _userFoodLogService.DeleteFoodLogAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
} 