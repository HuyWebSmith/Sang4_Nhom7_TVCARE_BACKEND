using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TVCARE_BACKEND.Migrations
{
    /// <inheritdoc />
    public partial class AddCategory1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductImages_Products_ProductId",
                schema: "identity",
                table: "ProductImages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProductImages",
                schema: "identity",
                table: "ProductImages");

            migrationBuilder.RenameTable(
                name: "ProductImages",
                schema: "identity",
                newName: "ProductImage",
                newSchema: "identity");

            migrationBuilder.RenameIndex(
                name: "IX_ProductImages_ProductId",
                schema: "identity",
                table: "ProductImage",
                newName: "IX_ProductImage_ProductId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProductImage",
                schema: "identity",
                table: "ProductImage",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductImage_Products_ProductId",
                schema: "identity",
                table: "ProductImage",
                column: "ProductId",
                principalSchema: "identity",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductImage_Products_ProductId",
                schema: "identity",
                table: "ProductImage");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProductImage",
                schema: "identity",
                table: "ProductImage");

            migrationBuilder.RenameTable(
                name: "ProductImage",
                schema: "identity",
                newName: "ProductImages",
                newSchema: "identity");

            migrationBuilder.RenameIndex(
                name: "IX_ProductImage_ProductId",
                schema: "identity",
                table: "ProductImages",
                newName: "IX_ProductImages_ProductId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProductImages",
                schema: "identity",
                table: "ProductImages",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductImages_Products_ProductId",
                schema: "identity",
                table: "ProductImages",
                column: "ProductId",
                principalSchema: "identity",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
