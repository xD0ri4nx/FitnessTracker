using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessTracker.Models
{
    public class ApplicationUser : IdentityUser
    {
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [StringLength(200)]
        public string ProfilePicture { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; } = DateTime.Now;

        [StringLength(10)]
        public string Gender { get; set; } = string.Empty;

        public decimal Height { get; set; } = 0;

        public decimal Weight { get; set; } = 0;

        [StringLength(100)]
        public string FitnessGoal { get; set; } = string.Empty;

        [StringLength(200)]
        public string ProfilePictureUrl { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime LastLogin { get; set; } = DateTime.Now;

        public int? MembershipId { get; set; }

        [ForeignKey("MembershipId")]
        public virtual Membership? Membership { get; set; }

        public virtual ICollection<Location> Locations { get; set; } = new List<Location>();

        public virtual ICollection<Workout> Workouts { get; set; } = new List<Workout>();

        public virtual ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();

        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";
    }
} 