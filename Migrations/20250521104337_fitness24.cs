using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitnessTracker.Migrations
{
    /// <inheritdoc />
    public partial class fitness24 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Memberships",
                columns: new[] { "MembershipId", "Benefits", "CreatedAt", "Duration", "ExpiresAt", "Features", "IsActive", "Name", "Price", "Status" },
                values: new object[] { 1, "Default membership for new users", new DateTime(2025, 5, 21, 10, 43, 36, 139, DateTimeKind.Utc).AddTicks(7134), 30, new DateTime(2025, 6, 20, 10, 43, 36, 139, DateTimeKind.Utc).AddTicks(7142), "Basic access", true, "Default", 0m, "" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Memberships",
                keyColumn: "MembershipId",
                keyValue: 1);
        }
    }
}
