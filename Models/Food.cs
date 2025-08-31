//food model
using System.ComponentModel.DataAnnotations;

namespace FitnessTracker.Models
{
    public class Food
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        public double Calories { get; set; }

        [Required]
        public double Protein { get; set; }

        [Required]
        public double Carbs { get; set; }

        [Required]
        public double Fats { get; set; }

        [Required]
        public string ServingSize { get; set; }

        public string? Description { get; set; }

        public virtual ICollection<RecipeFood> RecipeFoods { get; set; } = new List<RecipeFood>();
    }
}
