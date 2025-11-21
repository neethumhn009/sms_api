using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SMSystem.Entity.Migrations
{
    /// <inheritdoc />
    public partial class migrations_156 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentFeeAssignmentRuleStream_StudentFeeAssignmentRuleSet_StudentFeeAssignmentRuleId",
                table: "StudentFeeAssignmentRuleStream");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentFeeAssignmentRuleStream_streamschool_StreamId",
                table: "StudentFeeAssignmentRuleStream");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StudentFeeAssignmentRuleStream",
                table: "StudentFeeAssignmentRuleStream");

            migrationBuilder.RenameTable(
                name: "StudentFeeAssignmentRuleStream",
                newName: "StudentFeeAssignmentRuleStreamSet");

            migrationBuilder.RenameIndex(
                name: "IX_StudentFeeAssignmentRuleStream_StudentFeeAssignmentRuleId",
                table: "StudentFeeAssignmentRuleStreamSet",
                newName: "IX_StudentFeeAssignmentRuleStreamSet_StudentFeeAssignmentRuleId");

            migrationBuilder.RenameIndex(
                name: "IX_StudentFeeAssignmentRuleStream_StreamId",
                table: "StudentFeeAssignmentRuleStreamSet",
                newName: "IX_StudentFeeAssignmentRuleStreamSet_StreamId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StudentFeeAssignmentRuleStreamSet",
                table: "StudentFeeAssignmentRuleStreamSet",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentFeeAssignmentRuleStreamSet_StudentFeeAssignmentRuleSet_StudentFeeAssignmentRuleId",
                table: "StudentFeeAssignmentRuleStreamSet",
                column: "StudentFeeAssignmentRuleId",
                principalTable: "StudentFeeAssignmentRuleSet",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentFeeAssignmentRuleStreamSet_streamschool_StreamId",
                table: "StudentFeeAssignmentRuleStreamSet",
                column: "StreamId",
                principalTable: "streamschool",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentFeeAssignmentRuleStreamSet_StudentFeeAssignmentRuleSet_StudentFeeAssignmentRuleId",
                table: "StudentFeeAssignmentRuleStreamSet");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentFeeAssignmentRuleStreamSet_streamschool_StreamId",
                table: "StudentFeeAssignmentRuleStreamSet");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StudentFeeAssignmentRuleStreamSet",
                table: "StudentFeeAssignmentRuleStreamSet");

            migrationBuilder.RenameTable(
                name: "StudentFeeAssignmentRuleStreamSet",
                newName: "StudentFeeAssignmentRuleStream");

            migrationBuilder.RenameIndex(
                name: "IX_StudentFeeAssignmentRuleStreamSet_StudentFeeAssignmentRuleId",
                table: "StudentFeeAssignmentRuleStream",
                newName: "IX_StudentFeeAssignmentRuleStream_StudentFeeAssignmentRuleId");

            migrationBuilder.RenameIndex(
                name: "IX_StudentFeeAssignmentRuleStreamSet_StreamId",
                table: "StudentFeeAssignmentRuleStream",
                newName: "IX_StudentFeeAssignmentRuleStream_StreamId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StudentFeeAssignmentRuleStream",
                table: "StudentFeeAssignmentRuleStream",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentFeeAssignmentRuleStream_StudentFeeAssignmentRuleSet_StudentFeeAssignmentRuleId",
                table: "StudentFeeAssignmentRuleStream",
                column: "StudentFeeAssignmentRuleId",
                principalTable: "StudentFeeAssignmentRuleSet",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentFeeAssignmentRuleStream_streamschool_StreamId",
                table: "StudentFeeAssignmentRuleStream",
                column: "StreamId",
                principalTable: "streamschool",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
