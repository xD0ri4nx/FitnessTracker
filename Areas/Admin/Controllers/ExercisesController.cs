using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using FitnessTracker.Models;
using FitnessTracker.Services.Interfaces;
using FitnessTracker.Models.ViewModels;
using System.ComponentModel.DataAnnotations;

namespace FitnessTracker.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    [Area("Admin")]
    public class ExercisesController : Controller
    {
        private readonly IExerciseService _exerciseService;
        private readonly ILogger<ExercisesController> _logger;

        public ExercisesController(IExerciseService exerciseService, ILogger<ExercisesController> logger)
        {
            _exerciseService = exerciseService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var exercises = await _exerciseService.GetAllExercisesAsync();
            return View(exercises);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Exercise exercise)
        {
            if (string.IsNullOrWhiteSpace(exercise.ExerciseName))
            {
                ModelState.AddModelError("ExerciseName", "Exercise name is required.");
            }
            else if (exercise.ExerciseName.Length > 100)
            {
                ModelState.AddModelError("ExerciseName", "Exercise name cannot exceed 100 characters.");
            }

            if (!string.IsNullOrEmpty(exercise.Video) && !Uri.TryCreate(exercise.Video, UriKind.Absolute, out _))
            {
                ModelState.AddModelError("Video", "Please enter a valid URL.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _exerciseService.CreateExerciseAsync(exercise);
                    _logger.LogInformation("Exercise created: {ExerciseName}", exercise.ExerciseName);
                    TempData["SuccessMessage"] = "Exercise created successfully.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error creating exercise");
                    ModelState.AddModelError("", "An error occurred while creating the exercise.");
                }
            }
            return View(exercise);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var exercise = await _exerciseService.GetExerciseByIdAsync(id);
            if (exercise == null)
            {
                return NotFound();
            }
            return View(exercise);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Exercise exercise)
        {
            if (id != exercise.ExerciseId)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(exercise.ExerciseName))
            {
                ModelState.AddModelError("ExerciseName", "Exercise name is required.");
            }
            else if (exercise.ExerciseName.Length > 100)
            {
                ModelState.AddModelError("ExerciseName", "Exercise name cannot exceed 100 characters.");
            }

            if (!string.IsNullOrEmpty(exercise.Video) && !Uri.TryCreate(exercise.Video, UriKind.Absolute, out _))
            {
                ModelState.AddModelError("Video", "Please enter a valid URL.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _exerciseService.UpdateExerciseAsync(exercise);
                    _logger.LogInformation("Exercise updated: {ExerciseName}", exercise.ExerciseName);
                    TempData["SuccessMessage"] = "Exercise updated successfully.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating exercise");
                    ModelState.AddModelError("", "An error occurred while updating the exercise.");
                }
            }
            return View(exercise);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var exercise = await _exerciseService.GetExerciseByIdAsync(id);
            if (exercise == null)
            {
                return NotFound();
            }
            return View(exercise);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _exerciseService.DeleteExerciseAsync(id);
                _logger.LogInformation("Exercise deleted: {ExerciseId}", id);
                TempData["SuccessMessage"] = "Exercise deleted successfully.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting exercise");
                TempData["ErrorMessage"] = "An error occurred while deleting the exercise.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
} 