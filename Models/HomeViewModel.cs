using System.Collections.Generic;

namespace FitnessTracker.Models
{
    public class HomeViewModel
    {
        public IEnumerable<WorkoutPlan> WorkoutPlans { get; set; }
    }
} 