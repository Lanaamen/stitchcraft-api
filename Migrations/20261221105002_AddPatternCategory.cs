using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stitchcraft.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddPatternCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Category",
                table: "Patterns",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "Patterns");
        }
    }
}
