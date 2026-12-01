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

            migrationBuilder.CreateTable(
                name: "ProductionLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkstationId = table.Column<int>(type: "int", nullable: false),
                    LogDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Shift = table.Column<int>(type: "int", nullable: false),
                    ProducedUnits = table.Column<int>(type: "int", nullable: false),
                    DefectiveUnits = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductionLogs_Workstations_WorkstationId",
                        column: x => x.WorkstationId,
                        principalTable: "Workstations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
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

            migrationBuilder.InsertData(
                table: "ProductionLogs",
                columns: new[] { "Id", "CreatedAt", "DefectiveUnits", "LogDate", "Notes", "ProducedUnits", "Shift", "WorkstationId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Normal shift", 120, 1, 1 },
                    { 2, new DateTime(2026, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, new DateTime(2026, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Minor issues", 115, 2, 1 },
                    { 3, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 80, 1, 2 },
                    { 4, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Maintenance affected", 55, 3, 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionLogs_WorkstationId",
                table: "ProductionLogs",
                column: "WorkstationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductionLogs");

            migrationBuilder.DropTable(
                name: "Workstations");
        }
    }
}
