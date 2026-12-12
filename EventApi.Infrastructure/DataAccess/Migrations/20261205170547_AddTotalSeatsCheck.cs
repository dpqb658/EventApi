using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventApi.Infrastructure.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddTotalSeatsCheck : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_events_total_seats_non_negative",
                table: "events",
                sql: "\"total_seats\" >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_events_total_seats_non_negative",
                table: "events");
        }
    }
}
