using FitnessTracker.Models;
using FitnessTracker.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessTracker.Controllers
{
    public class WorkoutExercisesController : Controller
    {
        private readonly IWorkoutExerciseService _workoutExerciseService;

        public WorkoutExercisesController(IWorkoutExerciseService workoutExerciseService)
        {
            _workoutExerciseService = workoutExerciseService;
        }

        public async Task<IActionResult> Index()
        {
            var workoutExercises = await _workoutExerciseService.GetAllAsync();
            return View(workoutExercises);
        }

        public async Task<IActionResult> Details(int exerciseId, int workoutId)
        {
            var workoutExercise = await _workoutExerciseService.GetByIdsAsync(exerciseId, workoutId);
            if (workoutExercise == null)
                return NotFound();
            return View(workoutExercise);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WorkoutExercise workoutExercise)
        {
            if (ModelState.IsValid)
            {
                await _workoutExerciseService.CreateAsync(workoutExercise);
                return RedirectToAction(nameof(Index));
            }
            return View(workoutExercise);
        }

        public async Task<IActionResult> Edit(int exerciseId, int workoutId)
        {
            var workoutExercise = await _workoutExerciseService.GetByIdsAsync(exerciseId, workoutId);
            if (workoutExercise == null)
                return NotFound();
            return View(workoutExercise);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int exerciseId, int workoutId, WorkoutExercise workoutExercise)
        {
            if (workoutExercise.Exercise == null || workoutExercise.Workout == null)
                return BadRequest();

            if (exerciseId != workoutExercise.Exercise.ExerciseId || workoutId != workoutExercise.Workout.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                await _workoutExerciseService.UpdateAsync(workoutExercise);
                return RedirectToAction(nameof(Index));
            }
            return View(workoutExercise);
        }

        public async Task<IActionResult> Delete(int exerciseId, int workoutId)
        {
            var workoutExercise = await _workoutExerciseService.GetByIdsAsync(exerciseId, workoutId);
            if (workoutExercise == null)
                return NotFound();
            return View(workoutExercise);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int exerciseId, int workoutId)
        {
            await _workoutExerciseService.DeleteAsync(exerciseId, workoutId);
            return RedirectToAction(nameof(Index));
        }
    }
}