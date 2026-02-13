using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SugarStatistic.Migration.Migrations
{
    /// <inheritdoc />
    public partial class UpdateContextAndTelemetry : Microsoft.EntityFrameworkCore.Migrations.Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PressureMeasurements_Users_UserId",
                table: "PressureMeasurements");

            migrationBuilder.DropForeignKey(
                name: "FK_SugarMeasurement_Users_UserId",
                table: "SugarMeasurement");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Users",
                table: "Users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PressureMeasurements",
                table: "PressureMeasurements");

            migrationBuilder.RenameTable(
                name: "Users",
                newName: "User");

            migrationBuilder.RenameTable(
                name: "PressureMeasurements",
                newName: "PressureMeasurement");

            migrationBuilder.RenameIndex(
                name: "IX_PressureMeasurements_UserId",
                table: "PressureMeasurement",
                newName: "IX_PressureMeasurement_UserId");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "User",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "PressureMeasurement",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AddPrimaryKey(
                name: "PK_User",
                table: "User",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PressureMeasurement",
                table: "PressureMeasurement",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_User_Email",
                table: "User",
                column: "Email",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_PressureMeasurement_User_UserId",
                table: "PressureMeasurement",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SugarMeasurement_User_UserId",
                table: "SugarMeasurement",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PressureMeasurement_User_UserId",
                table: "PressureMeasurement");

            migrationBuilder.DropForeignKey(
                name: "FK_SugarMeasurement_User_UserId",
                table: "SugarMeasurement");

            migrationBuilder.DropPrimaryKey(
                name: "PK_User",
                table: "User");

            migrationBuilder.DropIndex(
                name: "IX_User_Email",
                table: "User");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PressureMeasurement",
                table: "PressureMeasurement");

            migrationBuilder.RenameTable(
                name: "User",
                newName: "Users");

            migrationBuilder.RenameTable(
                name: "PressureMeasurement",
                newName: "PressureMeasurements");

            migrationBuilder.RenameIndex(
                name: "IX_PressureMeasurement_UserId",
                table: "PressureMeasurements",
                newName: "IX_PressureMeasurements_UserId");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "Users",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: false);

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "PressureMeasurements",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: false);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Users",
                table: "Users",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PressureMeasurements",
                table: "PressureMeasurements",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PressureMeasurements_Users_UserId",
                table: "PressureMeasurements",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SugarMeasurement_Users_UserId",
                table: "SugarMeasurement",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
