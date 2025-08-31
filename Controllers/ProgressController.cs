using Microsoft.AspNetCore.Mvc;

namespace FitnessTracker.Controllers
{
    public class ProgressController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
} 