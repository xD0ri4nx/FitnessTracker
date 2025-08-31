using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using FitnessTracker.Models;
using FitnessTracker.Data;
using System.Threading.Tasks;
using System.Security.Claims;
using System.Linq;
using System.Collections.Generic;

namespace FitnessTracker.Controllers
{
    public class WorkoutPlansController : Controller
    {
        private readonly ApplicationDbContext _context;

        public WorkoutPlansController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: WorkoutPlans
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var plans = await _context.WorkoutPlans
                .Where(wp => wp.UserId == null || wp.UserId == userId) // Show public plans and user's private plans
                .Include(wp => wp.WorkoutExercises!)
                .ThenInclude(we => we.Exercise)
                .ToListAsync();
            return View(plans);
        }

        // GET: WorkoutPlans/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var workoutPlan = await _context.WorkoutPlans
                .Include(wp => wp.WorkoutExercises!)
                .ThenInclude(we => we.Exercise)
                .FirstOrDefaultAsync(wp => wp.Id == id && (wp.UserId == null || wp.UserId == userId));

            if (workoutPlan == null)
            {
                return NotFound();
            }

            return View(workoutPlan);
        }

        // GET: WorkoutPlans/Create
        [Authorize]
        public IActionResult Create()
        {
            return View();
        }

        // POST: WorkoutPlans/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Create(WorkoutPlan workoutPlan, List<Exercise> Exercises)
        {
            if (ModelState.IsValid)
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                workoutPlan.UserId = User.IsInRole("Admin") ? null : userId; // Public if admin, private if regular user
                workoutPlan.Progress = 0;

                // Add exercises to the workout plan
                if (Exercises != null && Exercises.Any())
                {
                    workoutPlan.WorkoutExercises = Exercises.Select(e => new WorkoutExercise
                    {
                        Exercise = new Exercise
                        {
                            ExerciseName = e.ExerciseName,
                            Video = e.Video,
                            ExerciseDescription = e.ExerciseDescription,
                            Equipment = e.Equipment
                        }
                    }).ToList();
                }

                _context.Add(workoutPlan);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(workoutPlan);
        }

        // POST: WorkoutPlans/Select/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Select(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized();
            }

            var plan = await _context.WorkoutPlans
                .Include(wp => wp.WorkoutExercises!)
                .ThenInclude(we => we.Exercise)
                .FirstOrDefaultAsync(wp => wp.Id == id && wp.UserId == null); // Only select from public plans

            if (plan == null)
            {
                return NotFound();
            }

            // Create a copy of the plan for the user
            var userPlan = new WorkoutPlan
            {
                Name = plan.Name,
                Category = plan.Category,
                Duration = plan.Duration,
                Difficulty = plan.Difficulty,
                ImageUrl = plan.ImageUrl,
                Description = plan.Description,
                Progress = 0,
                UserId = userId,
                WorkoutExercises = plan.WorkoutExercises?.Select(we => new WorkoutExercise
                {
                    Exercise = new Exercise
                    {
                        ExerciseName = we.Exercise.ExerciseName,
                        Video = we.Exercise.Video,
                        ExerciseDescription = we.Exercise.ExerciseDescription,
                        Equipment = we.Exercise.Equipment
                    }
                }).ToList()
            };

            _context.WorkoutPlans.Add(userPlan);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = userPlan.Id });
        }
    }
} 