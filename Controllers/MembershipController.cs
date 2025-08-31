using Microsoft.AspNetCore.Mvc;

namespace FitnessTracker.Controllers
{
    public class MembershipController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
} 