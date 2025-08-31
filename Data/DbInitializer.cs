using Microsoft.AspNetCore.Identity;
using FitnessTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(ApplicationDbContext context, IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // Create roles if they don't exist
            string[] roleNames = { "Admin", "User" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Create admin user if it doesn't exist
            var adminEmail = "admin@fitnesstracker.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FirstName = "Admin",
                    LastName = "User",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(admin, "Admin123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
            }

            // Seed exercises if not already present
            if (!context.Exercises.Any())
            {
                var exercises = new List<Exercise>
                {
                    new Exercise
                    {
                        ExerciseName = "Barbell Squats",
                        Video = "https://www.youtube.com/embed/ultWZbUMPL8",
                        ExerciseDescription = "Compound exercise targeting legs and core",
                        Equipment = "Barbell, Squat Rack"
                    },
                    new Exercise
                    {
                        ExerciseName = "Bench Press",
                        Video = "https://www.youtube.com/embed/rT7DgCr-3pg",
                        ExerciseDescription = "Upper body compound movement",
                        Equipment = "Bench, Barbell"
                    },
                    new Exercise
                    {
                        ExerciseName = "Burpees",
                        Video = "https://www.youtube.com/embed/TU8QYVW0gDU",
                        ExerciseDescription = "Full body exercise combining squat, push-up, and jump",
                        Equipment = "None"
                    },
                    new Exercise
                    {
                        ExerciseName = "Mountain Climbers",
                        Video = "https://www.youtube.com/embed/nmwgirgXLYM",
                        ExerciseDescription = "Dynamic core and cardio exercise",
                        Equipment = "None"
                    },
                    new Exercise
                    {
                        ExerciseName = "Downward Dog",
                        Video = "https://www.youtube.com/embed/0iJUc1GXgXk",
                        ExerciseDescription = "Foundational yoga pose for stretching and strength",
                        Equipment = "Yoga Mat"
                    },
                    new Exercise
                    {
                        ExerciseName = "Warrior Pose",
                        Video = "https://www.youtube.com/embed/0iJUc1GXgXk",
                        ExerciseDescription = "Standing pose for balance and strength",
                        Equipment = "Yoga Mat"
                    }
                };

                context.Exercises.AddRange(exercises);
                await context.SaveChangesAsync();
            }

            // Clear existing workout plans
            context.WorkoutPlans.RemoveRange(context.WorkoutPlans);
            await context.SaveChangesAsync();

            // Get seeded exercises from DB
            var allExercises = context.Exercises.ToList();

            // Helper to get exercise by name
            Exercise GetExercise(string name) => allExercises.First(e => e.ExerciseName == name);

            // Seed workout plans using existing exercises
            var workoutPlans = new List<WorkoutPlan>
            {
                new WorkoutPlan
                {
                    Name = "Full Body Strength",
                    Category = "Strength",
                    Duration = 45,
                    Difficulty = "Intermediate",
                    ImageUrl = "/poze_nebune/full_body.jpg",
                    Progress = 0,
                    Description = "A comprehensive full-body workout targeting all major muscle groups",
                    WorkoutExercises = new List<WorkoutExercise>
                    {
                        new WorkoutExercise
                        {
                            Exercise = GetExercise("Barbell Squats"),
                            Sets = 3,
                            Reps = 10
                        },
                        new WorkoutExercise
                        {
                            Exercise = GetExercise("Bench Press"),
                            Sets = 3,
                            Reps = 10
                        }
                    }
                },
                new WorkoutPlan
                {
                    Name = "HIIT Cardio Blast",
                    Category = "Cardio",
                    Duration = 30,
                    Difficulty = "Advanced",
                    ImageUrl = "/poze_nebune/hiit cardio.jpg",
                    Progress = 0,
                    Description = "High-intensity interval training for maximum calorie burn",
                    WorkoutExercises = new List<WorkoutExercise>
                    {
                        new WorkoutExercise
                        {
                            Exercise = GetExercise("Burpees"),
                            Sets = 3,
                            Reps = 15
                        },
                        new WorkoutExercise
                        {
                            Exercise = GetExercise("Mountain Climbers"),
                            Sets = 3,
                            Reps = 20
                        }
                    }
                },
                new WorkoutPlan
                {
                    Name = "Yoga for Athletes",
                    Category = "Flexibility",
                    Duration = 35,
                    Difficulty = "Beginner",
                    ImageUrl = "/poze_nebune/yoga.jfif",
                    Progress = 0,
                    Description = "Yoga sequences designed to improve flexibility and recovery",
                    WorkoutExercises = new List<WorkoutExercise>
                    {
                        new WorkoutExercise
                        {
                            Exercise = GetExercise("Downward Dog"),
                            Sets = 1,
                            Reps = 1
                        },
                        new WorkoutExercise
                        {
                            Exercise = GetExercise("Warrior Pose"),
                            Sets = 1,
                            Reps = 1
                        }
                    }
                }
            };

            context.WorkoutPlans.AddRange(workoutPlans);
            await context.SaveChangesAsync();
        }
    }
}
