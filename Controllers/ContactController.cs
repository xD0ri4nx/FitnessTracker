using Microsoft.AspNetCore.Mvc;
using FitnessTracker.Models;
using Microsoft.EntityFrameworkCore;
using FitnessTracker.Data;
using System.Diagnostics;

namespace FitnessTracker.Controllers
{
    public class ContactController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ContactController> _logger;

        public ContactController(ApplicationDbContext context, ILogger<ContactController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit([FromForm] ContactMessage contactForm)
        {
            try
            {
                _logger.LogInformation("Contact form submitted. ModelState.IsValid: {IsValid}", ModelState.IsValid);
                _logger.LogInformation("Received message - Name: {Name}, Email: {Email}, Subject: {Subject}, Message: {Message}", 
                    contactForm.Name, contactForm.Email, contactForm.Subject, contactForm.Message);

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid model state in contact form submission");
                    foreach (var modelError in ModelState.Values.SelectMany(v => v.Errors))
                    {
                        _logger.LogWarning("ModelState Error: {ErrorMessage}", modelError.ErrorMessage);
                    }
                    return View("Index", contactForm);
                }

                // Check database connection
                if (!_context.Database.CanConnect())
                {
                    _logger.LogError("Cannot connect to database");
                    ModelState.AddModelError("", "Database connection error. Please try again later.");
                    return View("Index", contactForm);
                }

                try
                {
                    contactForm.CreatedAt = DateTime.Now;
                    _context.ContactMessages.Add(contactForm);
                    var result = await _context.SaveChangesAsync();
                    _logger.LogInformation("SaveChanges result: {Result}", result);

                    if (result > 0)
                    {
                        TempData["SuccessMessage"] = "Thank you for your message. We'll get back to you soon!";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError("", "Failed to save your message. Please try again.");
                        return View("Index", contactForm);
                    }
                }
                catch (DbUpdateException ex)
                {
                    _logger.LogError(ex, "Database error while saving contact message");
                    ModelState.AddModelError("", "Error saving message to database. Please try again.");
                    return View("Index", contactForm);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in contact form submission");
                ModelState.AddModelError("", "An error occurred while sending your message. Please try again.");
                return View("Index", contactForm);
            }
        }
    }
} 