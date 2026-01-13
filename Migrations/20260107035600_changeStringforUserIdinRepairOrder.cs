using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TVCARE_BACKEND.Migrations
{
    /// <inheritdoc />
    public partial class changeStringforUserIdinRepairOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RepairOrders_AspNetUsers_UserId1",
                schema: "identity",
                table: "RepairOrders");

            migrationBuilder.DropIndex(
                name: "IX_RepairOrders_UserId1",
                schema: "identity",
                table: "RepairOrders");

            migrationBuilder.DropColumn(
                name: "UserId1",
                schema: "identity",
                table: "RepairOrders");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                schema: "identity",
                table: "RepairOrders",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_RepairOrders_UserId",
                schema: "identity",
                table: "RepairOrders",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_RepairOrders_AspNetUsers_UserId",
                schema: "identity",
                table: "RepairOrders",
                column: "UserId",
                principalSchema: "identity",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RepairOrders_AspNetUsers_UserId",
                schema: "identity",
                table: "RepairOrders");

            migrationBuilder.DropIndex(
                name: "IX_RepairOrders_UserId",
                schema: "identity",
                table: "RepairOrders");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                schema: "identity",
                table: "RepairOrders",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserId1",
                schema: "identity",
                table: "RepairOrders",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RepairOrders_UserId1",
                schema: "identity",
                table: "RepairOrders",
                column: "UserId1");

            migrationBuilder.AddForeignKey(
                name: "FK_RepairOrders_AspNetUsers_UserId1",
                schema: "identity",
                table: "RepairOrders",
                column: "UserId1",
                principalSchema: "identity",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
