using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using FitnessTracker.Models;

namespace FitnessTracker.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public ApplicationDbContext(DbSet<Exercise> exercises)
        {
            Exercises = exercises;
        }

        public DbSet<WorkoutPlan> WorkoutPlans { get; set; }
        public DbSet<Exercise> Exercises { get; set; }
        public DbSet<WorkoutExercise> WorkoutExercises { get; set; }
        public DbSet<Membership> Memberships { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Workout> Workouts { get; set; }
        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<Food> Foods { get; set; }
        public DbSet<RecipeFood> RecipeFoods { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<UserFoodLog> UserFoodLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Seed default membership
            builder.Entity<Membership>().HasData(
                new Membership
                {
                    MembershipId = 1,
                    Name = "Default",
                    Benefits = "Default membership for new users",
                    Price = 0,
                    Duration = 30,
                    Features = "Basic access",
                    IsActive = true,
                    CreatedAt = new DateTime(2024, 1, 1),
                    ExpiresAt = new DateTime(2024, 1, 31)
                }
            );

            // Decimal precision configurations
            builder.Entity<ApplicationUser>()
                .Property(u => u.Height)
                .HasPrecision(10, 2);

            builder.Entity<ApplicationUser>()
                .Property(u => u.Weight)
                .HasPrecision(10, 2);

            builder.Entity<Food>()
                .Property(f => f.Fats)
                .HasPrecision(10, 2);

            builder.Entity<Food>()
                .Property(f => f.Protein)
                .HasPrecision(10, 2);

            builder.Entity<Food>()
                .Property(f => f.Carbs)
                .HasPrecision(10, 2);

            builder.Entity<Membership>()
                .Property(m => m.Price)
                .HasPrecision(10, 2);

            builder.Entity<Recipe>()
                .Property(r => r.Carbohydrates)
                .HasPrecision(10, 2);

            builder.Entity<Recipe>()
                .Property(r => r.Fats)
                .HasPrecision(10, 2);

            builder.Entity<Recipe>()
                .Property(r => r.Proteins)
                .HasPrecision(10, 2);

            builder.Entity<Workout>()
                .Property(w => w.ExerciseWeight)
                .HasPrecision(10, 2);

            // WorkoutExercise configurations
            builder.Entity<WorkoutExercise>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.HasOne(e => e.Exercise)
                    .WithMany()
                    .HasForeignKey(e => e.ExerciseId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Workout)
                    .WithMany(w => w.WorkoutExercises)
                    .HasForeignKey(e => e.WorkoutId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Location configurations
            builder.Entity<Location>()
                .HasOne(l => l.Membership)
                .WithMany(m => m.Locations)
                .HasForeignKey(l => l.MembershipId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Location>()
                .HasOne(l => l.User)
                .WithMany(u => u.Locations)
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // RecipeFood configurations
            builder.Entity<RecipeFood>()
                .HasOne(rf => rf.Food)
                .WithMany(f => f.RecipeFoods)
                .HasForeignKey(rf => rf.FoodId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<RecipeFood>()
                .HasOne(rf => rf.Recipe)
                .WithMany(r => r.RecipeFoods)
                .HasForeignKey(rf => rf.RecipeId)
                .OnDelete(DeleteBehavior.Cascade);

            // User-Membership relationship
            builder.Entity<ApplicationUser>()
                .HasOne(u => u.Membership)
                .WithMany(m => m.Users)
                .HasForeignKey(u => u.MembershipId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<Food>()
                .HasCheckConstraint("CK_Foods_Calories", "Calories >= 0")
                .HasCheckConstraint("CK_Foods_Protein", "Protein >= 0")
                .HasCheckConstraint("CK_Foods_Carbs", "Carbs >= 0")
                .HasCheckConstraint("CK_Foods_Fats", "Fats >= 0");
        }
    }
}