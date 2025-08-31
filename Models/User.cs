/*using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessTracker.Models
{
    public class User
    {
        [Key]
        public int user_ID { get; set; }

        [Required]
        [StringLength(100)]
        public string user_name { get; set; }

        public int? membership_ID { get; set; }

        [EmailAddress]
        public string email { get; set; }

        [Phone]
        public string phone_number { get; set; }

        public decimal? height { get; set; }

        public decimal? weight { get; set; }

        public string gender { get; set; }

        *//*// Navigation properties
        [ForeignKey("membership_ID")]
        public virtual Membership Membership { get; set; }

        public virtual ICollection<Location> Locations { get; set; }
        public virtual ICollection<Workout> Workouts { get; set; }*//*
    }
}*/
/*namespace FitnessTracker.Models
{
    public class User
    {
        public int user_ID { get; set; }
        public string user_name { get; set; }
        public int? membership_ID { get; set; }
        public string email { get; set; }
        public string phone_number { get; set; }
        public decimal? height { get; set; }
        public decimal? weight { get; set; }
        public string gender { get; set; }
        public virtual Membership Membership { get; set; }
        public virtual ICollection<Location> Locations { get; set; }
        public virtual ICollection<Workout> Workouts { get; set; }
    }
}*/
/*using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessTracker.Models
{
    public class User : ApplicationUser
    {
        [Key]
        public int user_ID { get; set; }

        [Required]
        [StringLength(100)]
        public string user_name { get; set; }

        [ForeignKey("Membership")]
        public int? membership_ID { get; set; }

        [Required]
        [EmailAddress]
        public string email { get; set; }

        [Phone]
        public string phone_number { get; set; }

        public decimal? height { get; set; }

        public decimal? weight { get; set; }

        [StringLength(50)]
        public string gender { get; set; }

        public virtual Membership Membership { get; set; }
        public virtual ICollection<Location> Locations { get; set; }
        public virtual ICollection<Workout> Workouts { get; set; }
    }
}*/
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessTracker.Models
{
    public class User : ApplicationUser
    {
        // Remove properties already defined in ApplicationUser or IdentityUser
        // Add only custom properties below

        public decimal? Height { get; set; }
        public decimal? Weight { get; set; }
        [StringLength(50)]
        public string Gender { get; set; }

        public virtual Membership Membership { get; set; }
        public virtual ICollection<Location> Locations { get; set; }
        public virtual ICollection<Workout> Workouts { get; set; }
    }
}
