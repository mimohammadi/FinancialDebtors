using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class lastLevel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LastLevel",
                table: "Debtors",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Warnings_Level",
                table: "Warnings",
                column: "Level",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Warnings_Level",
                table: "Warnings");

            migrationBuilder.DropColumn(
                name: "LastLevel",
                table: "Debtors");
        }
    }
}
