using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SugarStatistic.Migration.Sqlite.Migrations
{
    /// <inheritdoc />
    public partial class AddUserEmail : Microsoft.EntityFrameworkCore.Migrations.Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserEmail",
                table: "SugarMeasurement",
                type: "TEXT",
                maxLength: 256,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UserEmail",
                table: "PressureMeasurement",
                type: "TEXT",
                maxLength: 256,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserEmail",
                table: "SugarMeasurement");

            migrationBuilder.DropColumn(
                name: "UserEmail",
                table: "PressureMeasurement");
        }
    }
}
