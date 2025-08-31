using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FitnessTracker.Models;
using FitnessTracker.Data;
using FitnessTracker.Services.Interfaces;
using System.Threading.Tasks;
using System.Security.Claims;

namespace FitnessTracker.Controllers
{
    public class HomeController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IExerciseService _exerciseService;

        public HomeController(
            UserManager<ApplicationUser> userManager, 
            ApplicationDbContext context,
            IExerciseService exerciseService)
        {
            _userManager = userManager;
            _context = context;
            _exerciseService = exerciseService;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new HomeViewModel();
            ViewBag.IsAdmin = false; // Initialize to false by default
            
            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                viewModel.WorkoutPlans = await _context.WorkoutPlans
                    .Where(wp => wp.UserId == userId) // Show only user's plans
                    .Include(wp => wp.WorkoutExercises!)
                    .ThenInclude(we => we.Exercise)
                    .ToListAsync();

                var user = await _userManager.GetUserAsync(User);
                ViewBag.UserName = user?.UserName;
                
                // Check if user is admin
                ViewBag.IsAdmin = await _userManager.IsInRoleAsync(user, "Admin");
                
                // TODO: Add actual data from repositories
                ViewBag.CaloriesBurned = 756;
                ViewBag.WorkoutsThisWeek = 4;
                ViewBag.GoalProgress = 85;
            }
            
            return View(viewModel);
        }

        [Authorize]
        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        public async Task<IActionResult> DebugUsers()
        {
            var users = await _userManager.Users.ToListAsync();
            return Json(users.Select(u => new { 
                Id = u.Id, 
                UserName = u.UserName, 
                Email = u.Email,
                FirstName = u.FirstName,
                LastName = u.LastName
            }));
        }
    }
}
