using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TripMeUp.Migrations
{
    /// <inheritdoc />
    public partial class AddTripSlug : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Trips",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Trips_Slug",
                table: "Trips",
                column: "Slug",
                unique: true,
                filter: "[Slug] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Trips_Slug",
                table: "Trips");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Trips");
        }
    }
}
