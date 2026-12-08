using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HealthSync.Appointments.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAggregateVersion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AggregateVersion",
                table: "patients",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "AggregateVersion",
                table: "doctors",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "AggregateVersion",
                table: "appointments",
                type: "integer",
                nullable: false,
                defaultValue: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AggregateVersion",
                table: "patients");

            migrationBuilder.DropColumn(
                name: "AggregateVersion",
                table: "doctors");

            migrationBuilder.DropColumn(
                name: "AggregateVersion",
                table: "appointments");
        }
    }
}
