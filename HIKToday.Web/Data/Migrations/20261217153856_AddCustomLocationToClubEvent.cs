using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HIKToday.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomLocationToClubEvent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CustomLocation",
                table: "Events",
                type: "TEXT",
                maxLength: 160,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CustomLocation",
                table: "Events");
        }
    }
}
