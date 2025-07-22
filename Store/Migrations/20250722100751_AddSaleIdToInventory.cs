using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Store.Migrations
{
    /// <inheritdoc />
    public partial class AddSaleIdToInventory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SaleId",
                table: "Inventories",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Inventories",
                keyColumn: "Id",
                keyValue: 1,
                column: "SaleId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Inventories",
                keyColumn: "Id",
                keyValue: 2,
                column: "SaleId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Inventories",
                keyColumn: "Id",
                keyValue: 3,
                column: "SaleId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Inventories",
                keyColumn: "Id",
                keyValue: 4,
                column: "SaleId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Inventories",
                keyColumn: "Id",
                keyValue: 5,
                column: "SaleId",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_Inventories_SaleId",
                table: "Inventories",
                column: "SaleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Inventories_Sales_SaleId",
                table: "Inventories",
                column: "SaleId",
                principalTable: "Sales",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Inventories_Sales_SaleId",
                table: "Inventories");

            migrationBuilder.DropIndex(
                name: "IX_Inventories_SaleId",
                table: "Inventories");

            migrationBuilder.DropColumn(
                name: "SaleId",
                table: "Inventories");
        }
    }
}
