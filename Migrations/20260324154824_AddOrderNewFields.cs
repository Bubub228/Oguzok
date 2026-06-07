using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OguzokShop.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderNewFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ProductKey",
                table: "Orders",
                newName: "GeneratedKey");

            migrationBuilder.AddColumn<string>(
                name: "DownloadUrlAtPurchase",
                table: "Orders",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DownloadUrlAtPurchase",
                table: "Orders");

            migrationBuilder.RenameColumn(
                name: "GeneratedKey",
                table: "Orders",
                newName: "ProductKey");
        }
    }
}
