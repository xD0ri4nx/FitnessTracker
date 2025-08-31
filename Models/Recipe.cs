using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessTracker.Models
{
    public class Recipe
    {
        [Key]
        public int Id { get; set; } = 0;

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Category { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Difficulty { get; set; } = string.Empty;

        [Required]
        public int PreparationTime { get; set; } = 0;

        [Required]
        public int CookingTime { get; set; } = 0;

        [Required]
        public int Servings { get; set; } = 0;

        [Required]
        [StringLength(1000)]
        public string Instructions { get; set; } = string.Empty;

        [StringLength(200)]
        public string? ImageUrl { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Calories { get; set; } = 0;

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Proteins { get; set; } = 0;

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Carbohydrates { get; set; } = 0;

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Fats { get; set; } = 0;

        public string? UserId { get; set; } = string.Empty;

        [ForeignKey("UserId")]
        public virtual ApplicationUser? User { get; set; }

        public virtual ICollection<RecipeFood> RecipeFoods { get; set; } = new List<RecipeFood>();
    }
}
