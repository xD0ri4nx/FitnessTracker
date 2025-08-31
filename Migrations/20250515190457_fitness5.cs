using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitnessTracker.Migrations
{
    /// <inheritdoc />
    public partial class fitness5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Locations_Memberships_membership_ID",
                table: "Locations");

            migrationBuilder.DropForeignKey(
                name: "FK_Locations_Users_user_ID",
                table: "Locations");

            migrationBuilder.DropForeignKey(
                name: "FK_RecipeFoods_Foods_food_ID",
                table: "RecipeFoods");

            migrationBuilder.DropForeignKey(
                name: "FK_RecipeFoods_Recipes_recipe_ID",
                table: "RecipeFoods");

            migrationBuilder.DropForeignKey(
                name: "FK_Tables_Recipes_recipe_ID",
                table: "Tables");

            migrationBuilder.DropForeignKey(
                name: "FK_Tables_Users_user_ID",
                table: "Tables");

            migrationBuilder.DropForeignKey(
                name: "FK_Tables_Workouts_workout_ID",
                table: "Tables");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkoutExercises_Exercises_exercise_ID",
                table: "WorkoutExercises");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkoutExercises_Workouts_workout_ID",
                table: "WorkoutExercises");

            migrationBuilder.DropTable(
                name: "UserWorkout");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Tables_recipe_ID",
                table: "Tables");

            migrationBuilder.DropIndex(
                name: "IX_Tables_user_ID",
                table: "Tables");

            migrationBuilder.DropIndex(
                name: "IX_Tables_workout_ID",
                table: "Tables");

            migrationBuilder.DropIndex(
                name: "IX_Locations_membership_ID",
                table: "Locations");

            migrationBuilder.DropIndex(
                name: "IX_Locations_user_ID",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "recipe_ID",
                table: "Tables");

            migrationBuilder.DropColumn(
                name: "user_ID",
                table: "Tables");

            migrationBuilder.DropColumn(
                name: "workout_ID",
                table: "Tables");

            migrationBuilder.DropColumn(
                name: "membership_name",
                table: "Memberships");

            migrationBuilder.DropColumn(
                name: "adress",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "membership_ID",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "user_ID",
                table: "Locations");

            migrationBuilder.RenameColumn(
                name: "sets",
                table: "Workouts",
                newName: "Sets");

            migrationBuilder.RenameColumn(
                name: "repetitions",
                table: "Workouts",
                newName: "Repetitions");

            migrationBuilder.RenameColumn(
                name: "execice_weight",
                table: "Workouts",
                newName: "ExerciseWeight");

            migrationBuilder.RenameColumn(
                name: "workout_ID",
                table: "Workouts",
                newName: "WorkoutId");

            migrationBuilder.RenameColumn(
                name: "workout_ID",
                table: "WorkoutExercises",
                newName: "ExerciseId");

            migrationBuilder.RenameColumn(
                name: "exercise_ID",
                table: "WorkoutExercises",
                newName: "WorkoutId");

            migrationBuilder.RenameIndex(
                name: "IX_WorkoutExercises_workout_ID",
                table: "WorkoutExercises",
                newName: "IX_WorkoutExercises_ExerciseId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Tables",
                newName: "TableId");

            migrationBuilder.RenameColumn(
                name: "recipe_proteins",
                table: "Recipes",
                newName: "Proteins");

            migrationBuilder.RenameColumn(
                name: "recipe_fats",
                table: "Recipes",
                newName: "Fats");

            migrationBuilder.RenameColumn(
                name: "recipe_carbohydrates",
                table: "Recipes",
                newName: "Carbohydrates");

            migrationBuilder.RenameColumn(
                name: "recipe_ID",
                table: "Recipes",
                newName: "RecipeId");

            migrationBuilder.RenameColumn(
                name: "recipe_ID",
                table: "RecipeFoods",
                newName: "FoodId");

            migrationBuilder.RenameColumn(
                name: "food_ID",
                table: "RecipeFoods",
                newName: "RecipeId");

            migrationBuilder.RenameIndex(
                name: "IX_RecipeFoods_recipe_ID",
                table: "RecipeFoods",
                newName: "IX_RecipeFoods_FoodId");

            migrationBuilder.RenameColumn(
                name: "status",
                table: "Memberships",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "price",
                table: "Memberships",
                newName: "Price");

            migrationBuilder.RenameColumn(
                name: "benefits",
                table: "Memberships",
                newName: "Benefits");

            migrationBuilder.RenameColumn(
                name: "membership_ID",
                table: "Memberships",
                newName: "MembershipId");

            migrationBuilder.RenameColumn(
                name: "location_ID",
                table: "Locations",
                newName: "LocationId");

            migrationBuilder.RenameColumn(
                name: "proteins",
                table: "Foods",
                newName: "Proteins");

            migrationBuilder.RenameColumn(
                name: "fats",
                table: "Foods",
                newName: "Fats");

            migrationBuilder.RenameColumn(
                name: "carbohydrates",
                table: "Foods",
                newName: "Carbohydrates");

            migrationBuilder.RenameColumn(
                name: "food_ID",
                table: "Foods",
                newName: "FoodId");

            migrationBuilder.RenameColumn(
                name: "video",
                table: "Exercises",
                newName: "Video");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Exercises",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "equipment",
                table: "Exercises",
                newName: "Equipment");

            migrationBuilder.RenameColumn(
                name: "description",
                table: "Exercises",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "exercise_ID",
                table: "Exercises",
                newName: "ExerciseId");

            migrationBuilder.AlterColumn<int>(
                name: "ExerciseId",
                table: "WorkoutExercises",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("Relational:ColumnOrder", 1);

            migrationBuilder.AlterColumn<int>(
                name: "WorkoutId",
                table: "WorkoutExercises",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("Relational:ColumnOrder", 0);

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "Tables",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Tables",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "RecipeId",
                table: "Tables",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TableName",
                table: "Tables",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Tables",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WorkoutId",
                table: "Tables",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Recipes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<int>(
                name: "FoodId",
                table: "RecipeFoods",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("Relational:ColumnOrder", 1);

            migrationBuilder.AlterColumn<int>(
                name: "RecipeId",
                table: "RecipeFoods",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("Relational:ColumnOrder", 0);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Memberships",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Benefits",
                table: "Memberships",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Memberships",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "Locations",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Locations",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MembershipId",
                table: "Locations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MembershipId1",
                table: "Locations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Locations",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Foods",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "Video",
                table: "Exercises",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Exercises",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Equipment",
                table: "Exercises",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Exercises",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProfilePicture = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastLogin = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MembershipId = table.Column<int>(type: "int", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_Memberships_MembershipId",
                        column: x => x.MembershipId,
                        principalTable: "Memberships",
                        principalColumn: "MembershipId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ApplicationUserWorkout",
                columns: table => new
                {
                    UsersId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    WorkoutsWorkoutId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationUserWorkout", x => new { x.UsersId, x.WorkoutsWorkoutId });
                    table.ForeignKey(
                        name: "FK_ApplicationUserWorkout_AspNetUsers_UsersId",
                        column: x => x.UsersId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ApplicationUserWorkout_Workouts_WorkoutsWorkoutId",
                        column: x => x.WorkoutsWorkoutId,
                        principalTable: "Workouts",
                        principalColumn: "WorkoutId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Tables_ApplicationUserId",
                table: "Tables",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Tables_RecipeId",
                table: "Tables",
                column: "RecipeId",
                unique: true,
                filter: "[RecipeId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Tables_UserId",
                table: "Tables",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Tables_WorkoutId",
                table: "Tables",
                column: "WorkoutId");

            migrationBuilder.CreateIndex(
                name: "IX_Locations_MembershipId",
                table: "Locations",
                column: "MembershipId");

            migrationBuilder.CreateIndex(
                name: "IX_Locations_MembershipId1",
                table: "Locations",
                column: "MembershipId1");

            migrationBuilder.CreateIndex(
                name: "IX_Locations_UserId",
                table: "Locations",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationUserWorkout_WorkoutsWorkoutId",
                table: "ApplicationUserWorkout",
                column: "WorkoutsWorkoutId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_MembershipId",
                table: "AspNetUsers",
                column: "MembershipId");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_AspNetUsers_UserId",
                table: "Locations",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_Memberships_MembershipId",
                table: "Locations",
                column: "MembershipId",
                principalTable: "Memberships",
                principalColumn: "MembershipId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_Memberships_MembershipId1",
                table: "Locations",
                column: "MembershipId1",
                principalTable: "Memberships",
                principalColumn: "MembershipId");

            migrationBuilder.AddForeignKey(
                name: "FK_RecipeFoods_Foods_FoodId",
                table: "RecipeFoods",
                column: "FoodId",
                principalTable: "Foods",
                principalColumn: "FoodId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RecipeFoods_Recipes_RecipeId",
                table: "RecipeFoods",
                column: "RecipeId",
                principalTable: "Recipes",
                principalColumn: "RecipeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Tables_AspNetUsers_ApplicationUserId",
                table: "Tables",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Tables_AspNetUsers_UserId",
                table: "Tables",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Tables_Recipes_RecipeId",
                table: "Tables",
                column: "RecipeId",
                principalTable: "Recipes",
                principalColumn: "RecipeId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Tables_Workouts_WorkoutId",
                table: "Tables",
                column: "WorkoutId",
                principalTable: "Workouts",
                principalColumn: "WorkoutId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkoutExercises_Exercises_ExerciseId",
                table: "WorkoutExercises",
                column: "ExerciseId",
                principalTable: "Exercises",
                principalColumn: "ExerciseId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkoutExercises_Workouts_WorkoutId",
                table: "WorkoutExercises",
                column: "WorkoutId",
                principalTable: "Workouts",
                principalColumn: "WorkoutId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Locations_AspNetUsers_UserId",
                table: "Locations");

            migrationBuilder.DropForeignKey(
                name: "FK_Locations_Memberships_MembershipId",
                table: "Locations");

            migrationBuilder.DropForeignKey(
                name: "FK_Locations_Memberships_MembershipId1",
                table: "Locations");

            migrationBuilder.DropForeignKey(
                name: "FK_RecipeFoods_Foods_FoodId",
                table: "RecipeFoods");

            migrationBuilder.DropForeignKey(
                name: "FK_RecipeFoods_Recipes_RecipeId",
                table: "RecipeFoods");

            migrationBuilder.DropForeignKey(
                name: "FK_Tables_AspNetUsers_ApplicationUserId",
                table: "Tables");

            migrationBuilder.DropForeignKey(
                name: "FK_Tables_AspNetUsers_UserId",
                table: "Tables");

            migrationBuilder.DropForeignKey(
                name: "FK_Tables_Recipes_RecipeId",
                table: "Tables");

            migrationBuilder.DropForeignKey(
                name: "FK_Tables_Workouts_WorkoutId",
                table: "Tables");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkoutExercises_Exercises_ExerciseId",
                table: "WorkoutExercises");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkoutExercises_Workouts_WorkoutId",
                table: "WorkoutExercises");

            migrationBuilder.DropTable(
                name: "ApplicationUserWorkout");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "IX_Tables_ApplicationUserId",
                table: "Tables");

            migrationBuilder.DropIndex(
                name: "IX_Tables_RecipeId",
                table: "Tables");

            migrationBuilder.DropIndex(
                name: "IX_Tables_UserId",
                table: "Tables");

            migrationBuilder.DropIndex(
                name: "IX_Tables_WorkoutId",
                table: "Tables");

            migrationBuilder.DropIndex(
                name: "IX_Locations_MembershipId",
                table: "Locations");

            migrationBuilder.DropIndex(
                name: "IX_Locations_MembershipId1",
                table: "Locations");

            migrationBuilder.DropIndex(
                name: "IX_Locations_UserId",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "Tables");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Tables");

            migrationBuilder.DropColumn(
                name: "RecipeId",
                table: "Tables");

            migrationBuilder.DropColumn(
                name: "TableName",
                table: "Tables");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Tables");

            migrationBuilder.DropColumn(
                name: "WorkoutId",
                table: "Tables");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "Recipes");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "Memberships");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "MembershipId",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "MembershipId1",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "Foods");

            migrationBuilder.RenameColumn(
                name: "Sets",
                table: "Workouts",
                newName: "sets");

            migrationBuilder.RenameColumn(
                name: "Repetitions",
                table: "Workouts",
                newName: "repetitions");

            migrationBuilder.RenameColumn(
                name: "ExerciseWeight",
                table: "Workouts",
                newName: "execice_weight");

            migrationBuilder.RenameColumn(
                name: "WorkoutId",
                table: "Workouts",
                newName: "workout_ID");

            migrationBuilder.RenameColumn(
                name: "ExerciseId",
                table: "WorkoutExercises",
                newName: "workout_ID");

            migrationBuilder.RenameColumn(
                name: "WorkoutId",
                table: "WorkoutExercises",
                newName: "exercise_ID");

            migrationBuilder.RenameIndex(
                name: "IX_WorkoutExercises_ExerciseId",
                table: "WorkoutExercises",
                newName: "IX_WorkoutExercises_workout_ID");

            migrationBuilder.RenameColumn(
                name: "TableId",
                table: "Tables",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "Proteins",
                table: "Recipes",
                newName: "recipe_proteins");

            migrationBuilder.RenameColumn(
                name: "Fats",
                table: "Recipes",
                newName: "recipe_fats");

            migrationBuilder.RenameColumn(
                name: "Carbohydrates",
                table: "Recipes",
                newName: "recipe_carbohydrates");

            migrationBuilder.RenameColumn(
                name: "RecipeId",
                table: "Recipes",
                newName: "recipe_ID");

            migrationBuilder.RenameColumn(
                name: "FoodId",
                table: "RecipeFoods",
                newName: "recipe_ID");

            migrationBuilder.RenameColumn(
                name: "RecipeId",
                table: "RecipeFoods",
                newName: "food_ID");

            migrationBuilder.RenameIndex(
                name: "IX_RecipeFoods_FoodId",
                table: "RecipeFoods",
                newName: "IX_RecipeFoods_recipe_ID");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "Memberships",
                newName: "status");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "Memberships",
                newName: "price");

            migrationBuilder.RenameColumn(
                name: "Benefits",
                table: "Memberships",
                newName: "benefits");

            migrationBuilder.RenameColumn(
                name: "MembershipId",
                table: "Memberships",
                newName: "membership_ID");

            migrationBuilder.RenameColumn(
                name: "LocationId",
                table: "Locations",
                newName: "location_ID");

            migrationBuilder.RenameColumn(
                name: "Proteins",
                table: "Foods",
                newName: "proteins");

            migrationBuilder.RenameColumn(
                name: "Fats",
                table: "Foods",
                newName: "fats");

            migrationBuilder.RenameColumn(
                name: "Carbohydrates",
                table: "Foods",
                newName: "carbohydrates");

            migrationBuilder.RenameColumn(
                name: "FoodId",
                table: "Foods",
                newName: "food_ID");

            migrationBuilder.RenameColumn(
                name: "Video",
                table: "Exercises",
                newName: "video");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Exercises",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Equipment",
                table: "Exercises",
                newName: "equipment");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Exercises",
                newName: "description");

            migrationBuilder.RenameColumn(
                name: "ExerciseId",
                table: "Exercises",
                newName: "exercise_ID");

            migrationBuilder.AlterColumn<int>(
                name: "workout_ID",
                table: "WorkoutExercises",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("Relational:ColumnOrder", 1);

            migrationBuilder.AlterColumn<int>(
                name: "exercise_ID",
                table: "WorkoutExercises",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("Relational:ColumnOrder", 0);

            migrationBuilder.AddColumn<int>(
                name: "recipe_ID",
                table: "Tables",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "user_ID",
                table: "Tables",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "workout_ID",
                table: "Tables",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "recipe_ID",
                table: "RecipeFoods",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("Relational:ColumnOrder", 1);

            migrationBuilder.AlterColumn<int>(
                name: "food_ID",
                table: "RecipeFoods",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("Relational:ColumnOrder", 0);

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "Memberships",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "benefits",
                table: "Memberships",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000);

            migrationBuilder.AddColumn<string>(
                name: "membership_name",
                table: "Memberships",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "adress",
                table: "Locations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "membership_ID",
                table: "Locations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "user_ID",
                table: "Locations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "video",
                table: "Exercises",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "Exercises",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "equipment",
                table: "Exercises",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "Exercises",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000);

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    user_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    membership_ID = table.Column<int>(type: "int", nullable: true),
                    email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    gender = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    height = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    phone_number = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    user_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    weight = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.user_ID);
                    table.ForeignKey(
                        name: "FK_Users_Memberships_membership_ID",
                        column: x => x.membership_ID,
                        principalTable: "Memberships",
                        principalColumn: "membership_ID");
                });

            migrationBuilder.CreateTable(
                name: "UserWorkout",
                columns: table => new
                {
                    Usersuser_ID = table.Column<int>(type: "int", nullable: false),
                    Workoutsworkout_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserWorkout", x => new { x.Usersuser_ID, x.Workoutsworkout_ID });
                    table.ForeignKey(
                        name: "FK_UserWorkout_Users_Usersuser_ID",
                        column: x => x.Usersuser_ID,
                        principalTable: "Users",
                        principalColumn: "user_ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserWorkout_Workouts_Workoutsworkout_ID",
                        column: x => x.Workoutsworkout_ID,
                        principalTable: "Workouts",
                        principalColumn: "workout_ID",
                        onDelete: ReferentialAction.Cascade);
                });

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
                name: "IX_Locations_membership_ID",
                table: "Locations",
                column: "membership_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Locations_user_ID",
                table: "Locations",
                column: "user_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Users_membership_ID",
                table: "Users",
                column: "membership_ID");

            migrationBuilder.CreateIndex(
                name: "IX_UserWorkout_Workoutsworkout_ID",
                table: "UserWorkout",
                column: "Workoutsworkout_ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_Memberships_membership_ID",
                table: "Locations",
                column: "membership_ID",
                principalTable: "Memberships",
                principalColumn: "membership_ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_Users_user_ID",
                table: "Locations",
                column: "user_ID",
                principalTable: "Users",
                principalColumn: "user_ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RecipeFoods_Foods_food_ID",
                table: "RecipeFoods",
                column: "food_ID",
                principalTable: "Foods",
                principalColumn: "food_ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RecipeFoods_Recipes_recipe_ID",
                table: "RecipeFoods",
                column: "recipe_ID",
                principalTable: "Recipes",
                principalColumn: "recipe_ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Tables_Recipes_recipe_ID",
                table: "Tables",
                column: "recipe_ID",
                principalTable: "Recipes",
                principalColumn: "recipe_ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Tables_Users_user_ID",
                table: "Tables",
                column: "user_ID",
                principalTable: "Users",
                principalColumn: "user_ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Tables_Workouts_workout_ID",
                table: "Tables",
                column: "workout_ID",
                principalTable: "Workouts",
                principalColumn: "workout_ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkoutExercises_Exercises_exercise_ID",
                table: "WorkoutExercises",
                column: "exercise_ID",
                principalTable: "Exercises",
                principalColumn: "exercise_ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkoutExercises_Workouts_workout_ID",
                table: "WorkoutExercises",
                column: "workout_ID",
                principalTable: "Workouts",
                principalColumn: "workout_ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
