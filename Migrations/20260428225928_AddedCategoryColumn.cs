using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EF_Core_Task.Migrations
{
    /// <inheritdoc />
    public partial class AddedCategoryColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Discount",
                table: "Sliders");

            migrationBuilder.RenameColumn(
                name: "Title",
                table: "Sliders",
                newName: "Text");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Sliders",
                newName: "Position");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Sliders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Name",
                table: "Sliders");

            migrationBuilder.DropColumn(
                name: "Category",
                table: "Products");

            migrationBuilder.RenameColumn(
                name: "Text",
                table: "Sliders",
                newName: "Title");

            migrationBuilder.RenameColumn(
                name: "Position",
                table: "Sliders",
                newName: "Description");

            migrationBuilder.AddColumn<int>(
                name: "Discount",
                table: "Sliders",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
