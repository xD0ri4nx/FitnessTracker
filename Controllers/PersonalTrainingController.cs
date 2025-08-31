using Microsoft.AspNetCore.Mvc;

namespace FitnessTracker.Controllers
{
    public class PersonalTrainingController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
} 