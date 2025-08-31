using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitnessTracker.Migrations
{
    /// <inheritdoc />
    public partial class fitness25 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Memberships",
                keyColumn: "MembershipId",
                keyValue: 1,
                columns: new[] { "CreatedAt", "ExpiresAt" },
                values: new object[] { new DateTime(2025, 5, 21, 10, 44, 28, 257, DateTimeKind.Utc).AddTicks(331), new DateTime(2025, 6, 20, 10, 44, 28, 257, DateTimeKind.Utc).AddTicks(334) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Memberships",
                keyColumn: "MembershipId",
                keyValue: 1,
                columns: new[] { "CreatedAt", "ExpiresAt" },
                values: new object[] { new DateTime(2025, 5, 21, 10, 43, 36, 139, DateTimeKind.Utc).AddTicks(7134), new DateTime(2025, 6, 20, 10, 43, 36, 139, DateTimeKind.Utc).AddTicks(7142) });
        }
    }
}
