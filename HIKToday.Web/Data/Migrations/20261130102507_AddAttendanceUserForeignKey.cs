using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HIKToday.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAttendanceUserForeignKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "VisitorId",
                table: "Attendances",
                type: "TEXT",
                maxLength: 120,
                nullable: true);

            // Preserve guest cookies and seeded player tags in VisitorId before adding FK on UserId.
            migrationBuilder.Sql(
                """
                UPDATE "Attendances"
                SET "VisitorId" = "UserId",
                    "UserId" = NULL
                WHERE "UserId" IS NOT NULL
                  AND "UserId" NOT IN (SELECT "Id" FROM "AspNetUsers");
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Attendances_UserId",
                table: "Attendances",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Attendances_AspNetUsers_UserId",
                table: "Attendances",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attendances_AspNetUsers_UserId",
                table: "Attendances");

            migrationBuilder.DropIndex(
                name: "IX_Attendances_UserId",
                table: "Attendances");

            migrationBuilder.Sql(
                """
                UPDATE "Attendances"
                SET "UserId" = "VisitorId"
                WHERE "UserId" IS NULL
                  AND "VisitorId" IS NOT NULL;
                """);

            migrationBuilder.DropColumn(
                name: "VisitorId",
                table: "Attendances");
        }
    }
}
