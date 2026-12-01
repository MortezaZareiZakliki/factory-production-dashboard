using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FactoryDashboard.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Workstations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HourlyCapacity = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Workstations", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Workstations",
                columns: new[] { "Id", "Code", "CreatedAt", "HourlyCapacity", "Name", "Status" },
                values: new object[,]
                {
                    { 1, "CUT-01", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 120, "Cutting A", 1 },
                    { 2, "DRL-01", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 80, "Drilling B", 1 },
                    { 3, "WLD-01", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 60, "Welding C", 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Workstations");
        }
    }
}
