using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stitchcraft.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddRowProgressRepeat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RowProgress_ProjectId_PatternRowId",
                table: "RowProgress");

            migrationBuilder.AddColumn<int>(
                name: "Repeat",
                table: "RowProgress",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateIndex(
                name: "IX_RowProgress_ProjectId_PatternRowId_Repeat",
                table: "RowProgress",
                columns: new[] { "ProjectId", "PatternRowId", "Repeat" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RowProgress_ProjectId_PatternRowId_Repeat",
                table: "RowProgress");

            migrationBuilder.DropColumn(
                name: "Repeat",
                table: "RowProgress");

            migrationBuilder.CreateIndex(
                name: "IX_RowProgress_ProjectId_PatternRowId",
                table: "RowProgress",
                columns: new[] { "ProjectId", "PatternRowId" },
                unique: true);
        }
    }
}
