using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OguzokShop.Migrations
{
    /// <inheritdoc />
    public partial class AddKeyToProduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProductKey",
                table: "Products",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProductKey",
                table: "Products");
        }
    }
}
