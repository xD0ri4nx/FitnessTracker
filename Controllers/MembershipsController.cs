using FitnessTracker.Models;
using FitnessTracker.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessTracker.Controllers
{
    public class MembershipsController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipsController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        public async Task<IActionResult> Index()
        {
            var memberships = await _membershipService.GetAllAsync();
            return View(memberships);
        }

        public async Task<IActionResult> Details(int id)
        {
            var membership = await _membershipService.GetByIdAsync(id);
            if (membership == null)
                return NotFound();
            return View(membership);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Membership membership)
        {
            if (ModelState.IsValid)
            {
                await _membershipService.CreateAsync(membership);
                return RedirectToAction(nameof(Index));
            }
            return View(membership);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var membership = await _membershipService.GetByIdAsync(id);
            if (membership == null)
                return NotFound();
            return View(membership);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Membership membership)
        {
            if (id != membership.MembershipId) // Fixed property name to match the Membership class
                return BadRequest();

            if (ModelState.IsValid)
            {
                await _membershipService.UpdateAsync(membership);
                return RedirectToAction(nameof(Index));
            }
            return View(membership);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var membership = await _membershipService.GetByIdAsync(id);
            if (membership == null)
                return NotFound();
            return View(membership);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _membershipService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}