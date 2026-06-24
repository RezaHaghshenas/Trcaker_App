using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GPS.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddLocationPointSatellites : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Satellites",
                table: "location_points",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Satellites",
                table: "location_points");
        }
    }
}
