using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Models
{
    [PrimaryKey(nameof(RecipeId), nameof(FoodId))]
    public class RecipeFood
    {
        public int FoodId { get; set; }

        public int RecipeId { get; set; }

        // Navigation properties
        [ForeignKey("FoodId")]
        public virtual Food? Food { get; set; }

        [ForeignKey("RecipeId")]
        public virtual Recipe? Recipe { get; set; }
    }
}