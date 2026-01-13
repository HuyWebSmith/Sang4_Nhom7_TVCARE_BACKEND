using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TVCARE_BACKEND.Migrations
{
    /// <inheritdoc />
    public partial class changStringStaffId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RepairOrders_AspNetUsers_StaffId1",
                schema: "identity",
                table: "RepairOrders");

            migrationBuilder.DropIndex(
                name: "IX_RepairOrders_StaffId1",
                schema: "identity",
                table: "RepairOrders");

            migrationBuilder.DropColumn(
                name: "StaffId1",
                schema: "identity",
                table: "RepairOrders");

            migrationBuilder.AlterColumn<string>(
                name: "StaffId",
                schema: "identity",
                table: "RepairOrders",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RepairOrders_StaffId",
                schema: "identity",
                table: "RepairOrders",
                column: "StaffId");

            migrationBuilder.AddForeignKey(
                name: "FK_RepairOrders_AspNetUsers_StaffId",
                schema: "identity",
                table: "RepairOrders",
                column: "StaffId",
                principalSchema: "identity",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RepairOrders_AspNetUsers_StaffId",
                schema: "identity",
                table: "RepairOrders");

            migrationBuilder.DropIndex(
                name: "IX_RepairOrders_StaffId",
                schema: "identity",
                table: "RepairOrders");

            migrationBuilder.AlterColumn<int>(
                name: "StaffId",
                schema: "identity",
                table: "RepairOrders",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StaffId1",
                schema: "identity",
                table: "RepairOrders",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RepairOrders_StaffId1",
                schema: "identity",
                table: "RepairOrders",
                column: "StaffId1");

            migrationBuilder.AddForeignKey(
                name: "FK_RepairOrders_AspNetUsers_StaffId1",
                schema: "identity",
                table: "RepairOrders",
                column: "StaffId1",
                principalSchema: "identity",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
