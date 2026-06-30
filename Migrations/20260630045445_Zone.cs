using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TechAir_Backend_API.Migrations
{
    /// <inheritdoc />
    public partial class Zone : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "Technicians");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "Technicians");

            migrationBuilder.DropColumn(
                name: "Experience",
                table: "Technicians");
            migrationBuilder.AddColumn<int>(
                name: "ZoneId",
                table: "Technicians",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.RenameColumn(
                name: "ServiceAddress",
                table: "Clients",
                newName: "BillingAddress");

            migrationBuilder.RenameColumn(
                name: "PhysicalLocation",
                table: "Assets",
                newName: "ReferencePoint");

            migrationBuilder.AddColumn<bool>(
                name: "IsLeadTechnician",
                table: "WorkOrderTechnicians",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ComplexityLevel",
                table: "WorkOrders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Level",
                table: "Technicians",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ComplexityLevel",
                table: "MaintenancePlans",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ExactAddress",
                table: "Assets",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ZoneId",
                table: "Assets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Countries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Countries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "States",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_States", x => x.Id);
                    table.ForeignKey(
                        name: "FK_States_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Cities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StateId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cities_States_StateId",
                        column: x => x.StateId,
                        principalTable: "States",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Zones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CityId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Zones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Zones_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Technicians_ZoneId",
                table: "Technicians",
                column: "ZoneId");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_ZoneId",
                table: "Assets",
                column: "ZoneId");

            migrationBuilder.CreateIndex(
                name: "IX_Cities_StateId",
                table: "Cities",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_States_CountryId",
                table: "States",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Zones_CityId",
                table: "Zones",
                column: "CityId");

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_Zones_ZoneId",
                table: "Assets",
                column: "ZoneId",
                principalTable: "Zones",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Technicians_Zones_ZoneId",
                table: "Technicians",
                column: "ZoneId",
                principalTable: "Zones",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assets_Zones_ZoneId",
                table: "Assets");

            migrationBuilder.DropForeignKey(
                name: "FK_Technicians_Zones_ZoneId",
                table: "Technicians");

            migrationBuilder.DropTable(
                name: "Zones");

            migrationBuilder.DropTable(
                name: "Cities");

            migrationBuilder.DropTable(
                name: "States");

            migrationBuilder.DropTable(
                name: "Countries");

            migrationBuilder.DropIndex(
                name: "IX_Technicians_ZoneId",
                table: "Technicians");

            migrationBuilder.DropIndex(
                name: "IX_Assets_ZoneId",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "IsLeadTechnician",
                table: "WorkOrderTechnicians");

            migrationBuilder.DropColumn(
                name: "ComplexityLevel",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "Level",
                table: "Technicians");

            migrationBuilder.DropColumn(
                name: "ComplexityLevel",
                table: "MaintenancePlans");

            migrationBuilder.DropColumn(
                name: "ExactAddress",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "ZoneId",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "ZoneId",
                table: "Technicians");
            migrationBuilder.AddColumn<int>(
                name: "Experience",
                table: "Technicians",
                type: "int",
                nullable: false,
                defaultValue: 0);    

            migrationBuilder.RenameColumn(
                name: "BillingAddress",
                table: "Clients",
                newName: "ServiceAddress");

            migrationBuilder.RenameColumn(
                name: "ReferencePoint",
                table: "Assets",
                newName: "PhysicalLocation");

            migrationBuilder.AddColumn<double>(
                name: "Latitude",
                table: "Technicians",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Longitude",
                table: "Technicians",
                type: "float",
                nullable: true);
        }
    }
}
