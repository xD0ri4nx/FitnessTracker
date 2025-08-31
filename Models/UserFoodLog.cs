using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessTracker.Models
{
    public class UserFoodLog
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        [Required]
        public int FoodId { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        public double Quantity { get; set; }

        [ForeignKey("FoodId")]
        public virtual Food Food { get; set; }

        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }
    }
} 