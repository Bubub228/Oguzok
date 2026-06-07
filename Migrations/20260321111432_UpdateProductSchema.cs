using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OguzokShop.Migrations
{
    /// <inheritdoc />
    public partial class UpdateProductSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "FullDescription",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "Tags",
                table: "Products");

            migrationBuilder.RenameColumn(
                name: "PricePermanent",
                table: "Products",
                newName: "Price90Days");

            migrationBuilder.RenameColumn(
                name: "PriceMonth",
                table: "Products",
                newName: "Price7Days");

            migrationBuilder.RenameColumn(
                name: "PriceDay",
                table: "Products",
                newName: "Price365Days");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "Products",
                newName: "Price30Days");

            migrationBuilder.RenameColumn(
                name: "ImageUrl",
                table: "Products",
                newName: "Tag");

            migrationBuilder.AddColumn<string>(
                name: "ImagePath",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Price1Day",
                table: "Products",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagePath",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "Price1Day",
                table: "Products");

            migrationBuilder.RenameColumn(
                name: "Tag",
                table: "Products",
                newName: "ImageUrl");

            migrationBuilder.RenameColumn(
                name: "Price90Days",
                table: "Products",
                newName: "PricePermanent");

            migrationBuilder.RenameColumn(
                name: "Price7Days",
                table: "Products",
                newName: "PriceMonth");

            migrationBuilder.RenameColumn(
                name: "Price365Days",
                table: "Products",
                newName: "PriceDay");

            migrationBuilder.RenameColumn(
                name: "Price30Days",
                table: "Products",
                newName: "Price");

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Products",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FullDescription",
                table: "Products",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string[]>(
                name: "Tags",
                table: "Products",
                type: "text[]",
                nullable: false,
                defaultValue: new string[0]);
        }
    }
}
