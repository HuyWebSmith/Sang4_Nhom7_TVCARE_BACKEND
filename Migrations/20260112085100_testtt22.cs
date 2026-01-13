using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TVCARE_BACKEND.Migrations
{
    /// <inheritdoc />
    public partial class testtt22 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Latitude",
                schema: "identity",
                table: "RepairOrders",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Longitude",
                schema: "identity",
                table: "RepairOrders",
                type: "decimal(18,2)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Latitude",
                schema: "identity",
                table: "RepairOrders");

            migrationBuilder.DropColumn(
                name: "Longitude",
                schema: "identity",
                table: "RepairOrders");
        }
    }
}
