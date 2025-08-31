using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessTracker.Models
{
    public class Membership
    {
        [Key]
        public int MembershipId { get; set; } = 0;

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string Benefits { get; set; } = string.Empty;

        [Required]
        public decimal Price { get; set; } = 0;

        public int Duration { get; set; } = 0; // in days

        public string? Features { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = new DateTime(2024, 1, 1);

        public DateTime? ExpiresAt { get; set; } = new DateTime(2024, 1, 31);

        // Navigation properties
        public virtual ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
        public virtual ICollection<Location> Locations { get; set; } = new List<Location>();
    }
}
