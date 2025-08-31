using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitnessTracker.Migrations
{
    /// <inheritdoc />
    public partial class MG33 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Exercises",
                columns: table => new
                {
                    exercise_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    video = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    equipment = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Exercises", x => x.exercise_ID);
                });

            migrationBuilder.CreateTable(
                name: "Foods",
                columns: table => new
                {
                    food_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    proteins = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    carbohydrates = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    fats = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Foods", x => x.food_ID);
                });

            migrationBuilder.CreateTable(
                name: "Memberships",
                columns: table => new
                {
                    membership_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    benefits = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    membership_name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Memberships", x => x.membership_ID);
                });

            migrationBuilder.CreateTable(
                name: "Recipes",
                columns: table => new
                {
                    recipe_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    recipe_proteins = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    recipe_carbohydrates = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    recipe_fats = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recipes", x => x.recipe_ID);
                });

            migrationBuilder.CreateTable(
                name: "Workouts",
                columns: table => new
                {
                    workout_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    repetitions = table.Column<int>(type: "int", nullable: false),
                    sets = table.Column<int>(type: "int", nullable: false),
                    execice_weight = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Workouts", x => x.workout_ID);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    user_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    membership_ID = table.Column<int>(type: "int", nullable: true),
                    email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    phone_number = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    height = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    weight = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    gender = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.user_ID);
                    table.ForeignKey(
                        name: "FK_Users_Memberships_membership_ID",
                        column: x => x.membership_ID,
                        principalTable: "Memberships",
                        principalColumn: "membership_ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "RecipeFoods",
                columns: table => new
                {
                    food_ID = table.Column<int>(type: "int", nullable: false),
                    recipe_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecipeFoods", x => new { x.food_ID, x.recipe_ID });
                    table.ForeignKey(
                        name: "FK_RecipeFoods_Foods_food_ID",
                        column: x => x.food_ID,
                        principalTable: "Foods",
                        principalColumn: "food_ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RecipeFoods_Recipes_recipe_ID",
                        column: x => x.recipe_ID,
                        principalTable: "Recipes",
                        principalColumn: "recipe_ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WorkoutExercises",
                columns: table => new
                {
                    exercise_ID = table.Column<int>(type: "int", nullable: false),
                    workout_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkoutExercises", x => new { x.exercise_ID, x.workout_ID });
                    table.ForeignKey(
                        name: "FK_WorkoutExercises_Exercises_exercise_ID",
                        column: x => x.exercise_ID,
                        principalTable: "Exercises",
                        principalColumn: "exercise_ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WorkoutExercises_Workouts_workout_ID",
                        column: x => x.workout_ID,
                        principalTable: "Workouts",
                        principalColumn: "workout_ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Locations",
                columns: table => new
                {
                    location_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_ID = table.Column<int>(type: "int", nullable: false),
                    membership_ID = table.Column<int>(type: "int", nullable: false),
                    adress = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Locations", x => x.location_ID);
                    table.ForeignKey(
                        name: "FK_Locations_Memberships_membership_ID",
                        column: x => x.membership_ID,
                        principalTable: "Memberships",
                        principalColumn: "membership_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Locations_Users_user_ID",
                        column: x => x.user_ID,
                        principalTable: "Users",
                        principalColumn: "user_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Tables",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_ID = table.Column<int>(type: "int", nullable: false),
                    workout_ID = table.Column<int>(type: "int", nullable: false),
                    recipe_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tables", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tables_Recipes_recipe_ID",
                        column: x => x.recipe_ID,
                        principalTable: "Recipes",
                        principalColumn: "recipe_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tables_Users_user_ID",
                        column: x => x.user_ID,
                        principalTable: "Users",
                        principalColumn: "user_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tables_Workouts_workout_ID",
                        column: x => x.workout_ID,
                        principalTable: "Workouts",
                        principalColumn: "workout_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserWorkouts",
                columns: table => new
                {
                    Usersuser_ID = table.Column<int>(type: "int", nullable: false),
                    Workoutsworkout_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserWorkouts", x => new { x.Usersuser_ID, x.Workoutsworkout_ID });
                    table.ForeignKey(
                        name: "FK_UserWorkouts_Users_Usersuser_ID",
                        column: x => x.Usersuser_ID,
                        principalTable: "Users",
                        principalColumn: "user_ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserWorkouts_Workouts_Workoutsworkout_ID",
                        column: x => x.Workoutsworkout_ID,
                        principalTable: "Workouts",
                        principalColumn: "workout_ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Locations_membership_ID",
                table: "Locations",
                column: "membership_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Locations_user_ID",
                table: "Locations",
                column: "user_ID");

            migrationBuilder.CreateIndex(
                name: "IX_RecipeFoods_recipe_ID",
                table: "RecipeFoods",
                column: "recipe_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Tables_recipe_ID",
                table: "Tables",
                column: "recipe_ID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tables_user_ID",
                table: "Tables",
                column: "user_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Tables_workout_ID",
                table: "Tables",
                column: "workout_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Users_membership_ID",
                table: "Users",
                column: "membership_ID");

            migrationBuilder.CreateIndex(
                name: "IX_UserWorkouts_Workoutsworkout_ID",
                table: "UserWorkouts",
                column: "Workoutsworkout_ID");

            migrationBuilder.CreateIndex(
                name: "IX_WorkoutExercises_workout_ID",
                table: "WorkoutExercises",
                column: "workout_ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Locations");

            migrationBuilder.DropTable(
                name: "RecipeFoods");

            migrationBuilder.DropTable(
                name: "Tables");

            migrationBuilder.DropTable(
                name: "UserWorkouts");

            migrationBuilder.DropTable(
                name: "WorkoutExercises");

            migrationBuilder.DropTable(
                name: "Foods");

            migrationBuilder.DropTable(
                name: "Recipes");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Exercises");

            migrationBuilder.DropTable(
                name: "Workouts");

            migrationBuilder.DropTable(
                name: "Memberships");
        }
    }
}
