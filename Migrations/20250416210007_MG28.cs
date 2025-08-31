using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitnessTracker.Migrations
{
    /// <inheritdoc />
    public partial class MG28 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Memberships_membership_ID1",
                table: "Users");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Workouts_workout_ID",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_membership_ID1",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_workout_ID",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "membership_ID1",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "workout_ID",
                table: "Users");

            migrationBuilder.AlterColumn<string>(
                name: "gender",
                table: "Users",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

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
                name: "IX_Users_membership_ID",
                table: "Users",
                column: "membership_ID");

            migrationBuilder.CreateIndex(
                name: "IX_UserWorkout_Workoutsworkout_ID",
                table: "UserWorkout",
                column: "Workoutsworkout_ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Memberships_membership_ID",
                table: "Users",
                column: "membership_ID",
                principalTable: "Memberships",
                principalColumn: "membership_ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Memberships_membership_ID",
                table: "Users");

            migrationBuilder.DropTable(
                name: "UserWorkout");

            migrationBuilder.DropIndex(
                name: "IX_Users_membership_ID",
                table: "Users");

            migrationBuilder.AlterColumn<string>(
                name: "gender",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<int>(
                name: "membership_ID1",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "workout_ID",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_membership_ID1",
                table: "Users",
                column: "membership_ID1");

            migrationBuilder.CreateIndex(
                name: "IX_Users_workout_ID",
                table: "Users",
                column: "workout_ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Memberships_membership_ID1",
                table: "Users",
                column: "membership_ID1",
                principalTable: "Memberships",
                principalColumn: "membership_ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Workouts_workout_ID",
                table: "Users",
                column: "workout_ID",
                principalTable: "Workouts",
                principalColumn: "workout_ID");
        }
    }
}
