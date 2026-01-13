using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TVCARE_BACKEND.Migrations
{
    /// <inheritdoc />
    public partial class AddCategory2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductImage_Products_ProductId",
                schema: "identity",
                table: "ProductImage");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Category_CategoryId",
                schema: "identity",
                table: "Products");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProductImage",
                schema: "identity",
                table: "ProductImage");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Category",
                schema: "identity",
                table: "Category");

            migrationBuilder.RenameTable(
                name: "ProductImage",
                schema: "identity",
                newName: "ProductImages",
                newSchema: "identity");

            migrationBuilder.RenameTable(
                name: "Category",
                schema: "identity",
                newName: "Categories",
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

            migrationBuilder.AddPrimaryKey(
                name: "PK_Categories",
                schema: "identity",
                table: "Categories",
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

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Categories_CategoryId",
                schema: "identity",
                table: "Products",
                column: "CategoryId",
                principalSchema: "identity",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductImages_Products_ProductId",
                schema: "identity",
                table: "ProductImages");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Categories_CategoryId",
                schema: "identity",
                table: "Products");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProductImages",
                schema: "identity",
                table: "ProductImages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Categories",
                schema: "identity",
                table: "Categories");

            migrationBuilder.RenameTable(
                name: "ProductImages",
                schema: "identity",
                newName: "ProductImage",
                newSchema: "identity");

            migrationBuilder.RenameTable(
                name: "Categories",
                schema: "identity",
                newName: "Category",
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

            migrationBuilder.AddPrimaryKey(
                name: "PK_Category",
                schema: "identity",
                table: "Category",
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

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Category_CategoryId",
                schema: "identity",
                table: "Products",
                column: "CategoryId",
                principalSchema: "identity",
                principalTable: "Category",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
