using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TechAir_Backend_API.Migrations
{
    /// <inheritdoc />
    public partial class Crud : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSparePartActive",
                table: "SpareParts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Checklists",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsAssetActive",
                table: "Assets",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsSparePartActive",
                table: "SpareParts");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Checklists");

            migrationBuilder.DropColumn(
                name: "IsAssetActive",
                table: "Assets");
        }
    }
}
