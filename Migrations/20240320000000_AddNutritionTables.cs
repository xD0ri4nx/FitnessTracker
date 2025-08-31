using Microsoft.EntityFrameworkCore.Migrations;

namespace FitnessTracker.Migrations
{
    public partial class AddNutritionTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Foods",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Calories = table.Column<double>(type: "float", nullable: false),
                    Protein = table.Column<double>(type: "float", nullable: false),
                    Carbs = table.Column<double>(type: "float", nullable: false),
                    Fats = table.Column<double>(type: "float", nullable: false),
                    ServingSize = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Foods", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserFoodLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FoodId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Quantity = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserFoodLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserFoodLogs_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserFoodLogs_Foods_FoodId",
                        column: x => x.FoodId,
                        principalTable: "Foods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserFoodLogs_FoodId",
                table: "UserFoodLogs",
                column: "FoodId");

            migrationBuilder.CreateIndex(
                name: "IX_UserFoodLogs_UserId",
                table: "UserFoodLogs",
                column: "UserId");

            // Seed initial food data
            migrationBuilder.InsertData(
                table: "Foods",
                columns: new[] { "Name", "Calories", "Protein", "Carbs", "Fats", "ServingSize", "Description" },
                values: new object[,]
                {
                    { "Chicken Breast", 165.0, 31.0, 0.0, 3.6, "100g", "Lean protein source" },
                    { "Brown Rice", 216.0, 4.5, 45.0, 1.8, "1 cup cooked", "Complex carbohydrate" },
                    { "Salmon", 208.0, 22.0, 0.0, 13.0, "100g", "Rich in omega-3 fatty acids" },
                    { "Greek Yogurt", 130.0, 17.0, 9.0, 0.7, "170g", "High protein dairy product" },
                    { "Banana", 105.0, 1.3, 27.0, 0.3, "1 medium", "Quick energy source" },
                    { "Almonds", 164.0, 6.0, 6.0, 14.0, "28g (1 oz)", "Healthy fats and protein" },
                    { "Sweet Potato", 103.0, 2.0, 24.0, 0.2, "1 medium", "Complex carbohydrate with fiber" },
                    { "Eggs", 155.0, 13.0, 1.1, 11.0, "2 large", "Complete protein source" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserFoodLogs");

            migrationBuilder.DropTable(
                name: "Foods");
        }
    }
} 