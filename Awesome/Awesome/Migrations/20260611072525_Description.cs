using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Awesome.Migrations
{
    /// <inheritdoc />
    public partial class Description : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "position",
                table: "Employers",
                newName: "Position");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Employers",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "image",
                table: "Employers",
                newName: "Image");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Employers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "Employers");

            migrationBuilder.RenameColumn(
                name: "Position",
                table: "Employers",
                newName: "position");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Employers",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Image",
                table: "Employers",
                newName: "image");
        }
    }
}
