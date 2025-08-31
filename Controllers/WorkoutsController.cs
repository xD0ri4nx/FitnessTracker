using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using FitnessTracker.Models;
using FitnessTracker.Services.Interfaces;
using System.Security.Claims;
using FitnessTracker.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace FitnessTracker.Controllers
{
    [Authorize]
    public class WorkoutsController : Controller
    {
        private readonly IWorkoutService _workoutService;

        public WorkoutsController(IWorkoutService workoutService)
        {
            _workoutService = workoutService;
        }

        public async Task<IActionResult> Index()
        {
            var workouts = await _workoutService.GetAllWorkoutsAsync();
            var viewModels = workouts.Select(w => new WorkoutViewModel
            {
                Id = w.Id,
                WorkoutName = w.WorkoutName,
                WorkoutDescription = w.WorkoutDescription,
                Date = w.Date,
                Duration = w.Duration,
                CaloriesBurned = w.CaloriesBurned,
                ExerciseWeight = w.ExerciseWeight,
                UserId = w.UserId,
                ExerciseId = w.WorkoutExercises.FirstOrDefault()?.Exercise?.ExerciseId ?? 0,
                ExerciseName = w.WorkoutExercises.FirstOrDefault()?.Exercise?.ExerciseName ?? string.Empty,
                ExerciseDescription = w.WorkoutExercises.FirstOrDefault()?.Exercise?.ExerciseDescription,
                Equipment = w.WorkoutExercises.FirstOrDefault()?.Exercise?.Equipment,
                Video = w.WorkoutExercises.FirstOrDefault()?.Exercise?.Video,
                Sets = w.WorkoutExercises.FirstOrDefault()?.Sets ?? 0,
                Reps = w.WorkoutExercises.FirstOrDefault()?.Reps ?? 0
            }).ToList();

            return View(viewModels);
        }

        public async Task<IActionResult> Details(int id)
        {
            var workout = await _workoutService.GetWorkoutByIdAsync(id);
            if (workout == null)
            {
                return NotFound();
            }

            var viewModel = new WorkoutViewModel
            {
                Id = workout.Id,
                WorkoutName = workout.WorkoutName,
                WorkoutDescription = workout.WorkoutDescription,
                Date = workout.Date,
                Duration = workout.Duration,
                CaloriesBurned = workout.CaloriesBurned,
                ExerciseWeight = workout.ExerciseWeight,
                UserId = workout.UserId,
                ExerciseId = workout.WorkoutExercises.FirstOrDefault()?.Exercise?.ExerciseId ?? 0,
                ExerciseName = workout.WorkoutExercises.FirstOrDefault()?.Exercise?.ExerciseName ?? string.Empty,
                ExerciseDescription = workout.WorkoutExercises.FirstOrDefault()?.Exercise?.ExerciseDescription,
                Equipment = workout.WorkoutExercises.FirstOrDefault()?.Exercise?.Equipment,
                Video = workout.WorkoutExercises.FirstOrDefault()?.Exercise?.Video,
                Sets = workout.WorkoutExercises.FirstOrDefault()?.Sets ?? 0,
                Reps = workout.WorkoutExercises.FirstOrDefault()?.Reps ?? 0
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Create()
        {
            var exercises = await _workoutService.GetAllExercisesAsync();
            Console.WriteLine($"Loaded {exercises.Count()} exercises");
            foreach (var exercise in exercises)
            {
                Console.WriteLine($"Exercise: {exercise.ExerciseName} (ID: {exercise.ExerciseId})");
            }
            
            var viewModel = new WorkoutCreateViewModel
            {
                Workout = new WorkoutViewModel(),
                Exercises = exercises.Select(e => new ExerciseSelectViewModel
                {
                    ExerciseId = e.ExerciseId,
                    Name = e.ExerciseName
                }).ToList()
            };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WorkoutCreateViewModel viewModel)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage);
                    
                    foreach (var error in errors)
                    {
                        ModelState.AddModelError("", error);
                    }

                    var exercises = await _workoutService.GetAllExercisesAsync();
                    viewModel.Exercises = exercises.Select(e => new ExerciseSelectViewModel
                    {
                        ExerciseId = e.ExerciseId,
                        Name = e.ExerciseName
                    }).ToList();
                    return View(viewModel);
                }

                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                {
                    ModelState.AddModelError("", "Please log in to create a workout.");
                    return View(viewModel);
                }

                var workout = new Workout
                {
                    WorkoutName = viewModel.Workout.WorkoutName,
                    WorkoutDescription = viewModel.Workout.WorkoutDescription,
                    Date = DateTime.Now,
                    Duration = viewModel.Workout.Duration,
                    CaloriesBurned = viewModel.Workout.CaloriesBurned,
                    ExerciseWeight = viewModel.Workout.ExerciseWeight,
                    UserId = userId
                };

                await _workoutService.CreateWorkoutAsync(workout);
                await _workoutService.AddExerciseAsync(workout.Id, viewModel.Workout.ExerciseId, viewModel.Sets, viewModel.Reps);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"An error occurred while creating the workout: {ex.Message}");
                var exercises = await _workoutService.GetAllExercisesAsync();
                viewModel.Exercises = exercises.Select(e => new ExerciseSelectViewModel
                {
                    ExerciseId = e.ExerciseId,
                    Name = e.ExerciseName
                }).ToList();
                return View(viewModel);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            var workout = await _workoutService.GetWorkoutByIdAsync(id);
            if (workout == null)
            {
                return NotFound();
            }

            var exercises = await _workoutService.GetAllExercisesAsync();
            var viewModel = new WorkoutCreateViewModel
            {
                Workout = new WorkoutViewModel
                {
                    Id = workout.Id,
                    WorkoutName = workout.WorkoutName,
                    WorkoutDescription = workout.WorkoutDescription,
                    Date = workout.Date,
                    Duration = workout.Duration,
                    CaloriesBurned = workout.CaloriesBurned,
                    ExerciseWeight = workout.ExerciseWeight,
                    UserId = workout.UserId,
                    ExerciseId = workout.WorkoutExercises.FirstOrDefault()?.Exercise?.ExerciseId ?? 0,
                    ExerciseName = workout.WorkoutExercises.FirstOrDefault()?.Exercise?.ExerciseName ?? string.Empty,
                    ExerciseDescription = workout.WorkoutExercises.FirstOrDefault()?.Exercise?.ExerciseDescription,
                    Equipment = workout.WorkoutExercises.FirstOrDefault()?.Exercise?.Equipment,
                    Video = workout.WorkoutExercises.FirstOrDefault()?.Exercise?.Video,
                    Sets = workout.WorkoutExercises.FirstOrDefault()?.Sets ?? 0,
                    Reps = workout.WorkoutExercises.FirstOrDefault()?.Reps ?? 0
                },
                Exercises = exercises.Select(e => new ExerciseSelectViewModel
                {
                    ExerciseId = e.ExerciseId,
                    Name = e.ExerciseName
                }).ToList()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, WorkoutCreateViewModel viewModel)
        {
            if (id != viewModel.Workout.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var workout = new Workout
                    {
                        Id = viewModel.Workout.Id,
                        WorkoutName = viewModel.Workout.WorkoutName,
                        WorkoutDescription = viewModel.Workout.WorkoutDescription,
                        Date = DateTime.Now,
                        Duration = viewModel.Workout.Duration,
                        CaloriesBurned = viewModel.Workout.CaloriesBurned,
                        ExerciseWeight = viewModel.Workout.ExerciseWeight,
                        UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                    };

                    await _workoutService.UpdateWorkoutAsync(workout);
                    await _workoutService.AddExerciseAsync(workout.Id, viewModel.Workout.ExerciseId, viewModel.Sets, viewModel.Reps);
                    return RedirectToAction(nameof(Index));
                }
                catch (KeyNotFoundException)
                {
                    return NotFound();
                }
            }

            var exercises = await _workoutService.GetAllExercisesAsync();
            viewModel.Exercises = exercises.Select(e => new ExerciseSelectViewModel
            {
                ExerciseId = e.ExerciseId,
                Name = e.ExerciseName
            }).ToList();
            return View(viewModel);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var workout = await _workoutService.GetWorkoutByIdAsync(id);
            if (workout == null)
            {
                return NotFound();
            }

            var viewModel = new WorkoutViewModel
            {
                Id = workout.Id,
                WorkoutName = workout.WorkoutName,
                WorkoutDescription = workout.WorkoutDescription,
                Date = workout.Date,
                Duration = workout.Duration,
                CaloriesBurned = workout.CaloriesBurned,
                ExerciseWeight = workout.ExerciseWeight,
                UserId = workout.UserId,
                ExerciseId = workout.WorkoutExercises.FirstOrDefault()?.Exercise?.ExerciseId ?? 0,
                ExerciseName = workout.WorkoutExercises.FirstOrDefault()?.Exercise?.ExerciseName ?? string.Empty,
                ExerciseDescription = workout.WorkoutExercises.FirstOrDefault()?.Exercise?.ExerciseDescription,
                Equipment = workout.WorkoutExercises.FirstOrDefault()?.Exercise?.Equipment,
                Video = workout.WorkoutExercises.FirstOrDefault()?.Exercise?.Video,
                Sets = workout.WorkoutExercises.FirstOrDefault()?.Sets ?? 0,
                Reps = workout.WorkoutExercises.FirstOrDefault()?.Reps ?? 0
            };

            return View(viewModel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _workoutService.DeleteWorkoutAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}