using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SMSystem.Entity.Migrations
{
    /// <inheritdoc />
    public partial class migrations_145 : Migration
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

            migrationBuilder.RenameColumn(
                name: "DisplayMessege",
                table: "StudentFeeAssignmentRuleSet",
                newName: "DisplayMessage");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_StudentHouseAssignments_HouseId",
                table: "StudentHouseAssignments");

            migrationBuilder.DropIndex(
                name: "IX_StudentHouseAssignments_StudentId",
                table: "StudentHouseAssignments");

            migrationBuilder.RenameColumn(
                name: "DisplayMessage",
                table: "StudentFeeAssignmentRuleSet",
                newName: "DisplayMessege");

            migrationBuilder.CreateIndex(
                name: "IX_StudentHouseAssignments_HouseId",
                table: "StudentHouseAssignments",
                column: "HouseId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentHouseAssignments_StudentId",
                table: "StudentHouseAssignments",
                column: "StudentId");
        }
    }
}
