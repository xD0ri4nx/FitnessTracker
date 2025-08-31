using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace FitnessTracker.Controllers
{
    public class NotificationController : Controller
    {
        private static List<Notification> _notifications = new List<Notification>();

        public IActionResult GetNotifications()
        {
            return Json(_notifications);
        }

        public IActionResult AddNotification(string message)
        {
            var notification = new Notification
            {
                Message = message,
                Timestamp = DateTime.Now
            };
            _notifications.Insert(0, notification);
            return Json(notification);
        }

        public IActionResult ClearNotifications()
        {
            _notifications.Clear();
            return Json(new { success = true });
        }
    }

    public class Notification
    {
        public string Message { get; set; }
        public DateTime Timestamp { get; set; }
    }
} 