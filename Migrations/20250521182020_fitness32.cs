using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitnessTracker.Migrations
{
    /// <inheritdoc />
    public partial class fitness32 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_WorkoutExercises",
                table: "WorkoutExercises");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Workouts",
                newName: "WorkoutName");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Workouts",
                newName: "WorkoutDescription");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Exercises",
                newName: "ExerciseName");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Exercises",
                newName: "ExerciseDescription");

            migrationBuilder.AlterColumn<int>(
                name: "WorkoutPlanId",
                table: "WorkoutExercises",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "ExerciseId1",
                table: "WorkoutExercises",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Reps",
                table: "WorkoutExercises",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Sets",
                table: "WorkoutExercises",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_WorkoutExercises",
                table: "WorkoutExercises",
                columns: new[] { "ExerciseId", "WorkoutId" });

            migrationBuilder.CreateIndex(
                name: "IX_WorkoutExercises_ExerciseId1",
                table: "WorkoutExercises",
                column: "ExerciseId1");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkoutExercises_Exercises_ExerciseId1",
                table: "WorkoutExercises",
                column: "ExerciseId1",
                principalTable: "Exercises",
                principalColumn: "ExerciseId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkoutExercises_Exercises_ExerciseId1",
                table: "WorkoutExercises");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WorkoutExercises",
                table: "WorkoutExercises");

            migrationBuilder.DropIndex(
                name: "IX_WorkoutExercises_ExerciseId1",
                table: "WorkoutExercises");

            migrationBuilder.DropColumn(
                name: "ExerciseId1",
                table: "WorkoutExercises");

            migrationBuilder.DropColumn(
                name: "Reps",
                table: "WorkoutExercises");

            migrationBuilder.DropColumn(
                name: "Sets",
                table: "WorkoutExercises");

            migrationBuilder.RenameColumn(
                name: "WorkoutName",
                table: "Workouts",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "WorkoutDescription",
                table: "Workouts",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "ExerciseName",
                table: "Exercises",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "ExerciseDescription",
                table: "Exercises",
                newName: "Description");

            migrationBuilder.AlterColumn<int>(
                name: "WorkoutPlanId",
                table: "WorkoutExercises",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_WorkoutExercises",
                table: "WorkoutExercises",
                columns: new[] { "ExerciseId", "WorkoutPlanId", "WorkoutId" });
        }
    }
}
