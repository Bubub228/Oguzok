using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OguzokShop.Migrations
{
    /// <inheritdoc />
    public partial class AddProductKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProductKey",
                table: "Orders",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProductKey",
                table: "Orders");
        }
    }
}
