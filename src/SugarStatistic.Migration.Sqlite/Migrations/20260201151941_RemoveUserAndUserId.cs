using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SugarStatistic.Migration.Sqlite.Migrations
{
    /// <inheritdoc />
    public partial class RemoveUserAndUserId : Microsoft.EntityFrameworkCore.Migrations.Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PressureMeasurement_User_UserId",
                table: "PressureMeasurement");

            migrationBuilder.DropForeignKey(
                name: "FK_SugarMeasurement_User_UserId",
                table: "SugarMeasurement");

            migrationBuilder.DropTable(
                name: "User");

            migrationBuilder.DropIndex(
                name: "IX_SugarMeasurement_UserId",
                table: "SugarMeasurement");

            migrationBuilder.DropIndex(
                name: "IX_PressureMeasurement_UserId",
                table: "PressureMeasurement");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "SugarMeasurement");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "PressureMeasurement");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "SugarMeasurement",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "PressureMeasurement",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Email = table.Column<string>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    LastUpdate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Password = table.Column<string>(type: "TEXT", nullable: true),
                    Salt = table.Column<string>(type: "TEXT", nullable: true),
                    TelegramId = table.Column<long>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SugarMeasurement_UserId",
                table: "SugarMeasurement",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PressureMeasurement_UserId",
                table: "PressureMeasurement",
                column: "UserId");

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
    }
}
