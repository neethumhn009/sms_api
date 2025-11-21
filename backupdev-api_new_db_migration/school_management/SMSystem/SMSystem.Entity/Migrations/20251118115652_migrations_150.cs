using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SMSystem.Entity.Migrations
{
    /// <inheritdoc />
    public partial class migrations_150 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_StudentHouseAssignments_HouseId",
                table: "StudentHouseAssignments");

            migrationBuilder.DropIndex(
                name: "IX_StudentHouseAssignments_StudentId",
                table: "StudentHouseAssignments");

            migrationBuilder.AddColumn<bool>(
                name: "IsReverted",
                table: "Applicants",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "PreviousStatusBeforeRejection",
                table: "Applicants",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RevertedDate",
                table: "Applicants",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RevertingReason",
                table: "Applicants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentHouseAssignments_HouseId",
                table: "StudentHouseAssignments",
                column: "HouseId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentHouseAssignments_StudentId_Unique",
                table: "StudentHouseAssignments",
                column: "StudentId",
                unique: true,
                filter: "[IsDeleted] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_StudentHouseAssignments_HouseId",
                table: "StudentHouseAssignments");

            migrationBuilder.DropIndex(
                name: "IX_StudentHouseAssignments_StudentId_Unique",
                table: "StudentHouseAssignments");

            migrationBuilder.DropColumn(
                name: "IsReverted",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "PreviousStatusBeforeRejection",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "RevertedDate",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "RevertingReason",
                table: "Applicants");

            migrationBuilder.CreateIndex(
                name: "IX_StudentHouseAssignments_HouseId",
                table: "StudentHouseAssignments",
                column: "HouseId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentHouseAssignments_StudentId",
                table: "StudentHouseAssignments",
                column: "StudentId",
                unique: true);
        }
    }
}
