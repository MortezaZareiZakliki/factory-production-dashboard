using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FactoryDashboard.Migrations
{
    /// <inheritdoc />
    public partial class AddProcessParametersToProductionLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "BatchSize",
                table: "ProductionLogs",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "MixingTime",
                table: "ProductionLogs",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Pressure",
                table: "ProductionLogs",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "RawMaterialQualityIndex",
                table: "ProductionLogs",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Temperature",
                table: "ProductionLogs",
                type: "float",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "ProductionLogs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BatchSize", "MixingTime", "Pressure", "RawMaterialQualityIndex", "Temperature" },
                values: new object[] { null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "ProductionLogs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BatchSize", "MixingTime", "Pressure", "RawMaterialQualityIndex", "Temperature" },
                values: new object[] { null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "ProductionLogs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BatchSize", "MixingTime", "Pressure", "RawMaterialQualityIndex", "Temperature" },
                values: new object[] { null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "ProductionLogs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BatchSize", "MixingTime", "Pressure", "RawMaterialQualityIndex", "Temperature" },
                values: new object[] { null, null, null, null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BatchSize",
                table: "ProductionLogs");

            migrationBuilder.DropColumn(
                name: "MixingTime",
                table: "ProductionLogs");

            migrationBuilder.DropColumn(
                name: "Pressure",
                table: "ProductionLogs");

            migrationBuilder.DropColumn(
                name: "RawMaterialQualityIndex",
                table: "ProductionLogs");

            migrationBuilder.DropColumn(
                name: "Temperature",
                table: "ProductionLogs");
        }
    }
}
