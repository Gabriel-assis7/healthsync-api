using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HealthSync.Doctors.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAggregateVersion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AggregateVersion",
                table: "patient_read_models",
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
                table: "doctor_availabilities",
                type: "integer",
                nullable: false,
                defaultValue: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AggregateVersion",
                table: "patient_read_models");

            migrationBuilder.DropColumn(
                name: "AggregateVersion",
                table: "doctors");

            migrationBuilder.DropColumn(
                name: "AggregateVersion",
                table: "doctor_availabilities");
        }
    }
}
