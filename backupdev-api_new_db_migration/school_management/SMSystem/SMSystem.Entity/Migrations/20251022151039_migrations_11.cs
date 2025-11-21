using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SMSystem.Entity.Migrations
{
    /// <inheritdoc />
    public partial class migrations_11 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentFeeAssignmentRuleStudent_StudentFeeAssignmentRuleSet_StudentFeeAssignmentRuleId",
                table: "StudentFeeAssignmentRuleStudent");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentFeeAssignmentRuleStudent_Students_StudentId",
                table: "StudentFeeAssignmentRuleStudent");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StudentFeeAssignmentRuleStudent",
                table: "StudentFeeAssignmentRuleStudent");

            migrationBuilder.RenameTable(
                name: "StudentFeeAssignmentRuleStudent",
                newName: "StudentFeeAssignmentRuleStudentSet");

            migrationBuilder.RenameIndex(
                name: "IX_StudentFeeAssignmentRuleStudent_StudentId",
                table: "StudentFeeAssignmentRuleStudentSet",
                newName: "IX_StudentFeeAssignmentRuleStudentSet_StudentId");

            migrationBuilder.RenameIndex(
                name: "IX_StudentFeeAssignmentRuleStudent_StudentFeeAssignmentRuleId",
                table: "StudentFeeAssignmentRuleStudentSet",
                newName: "IX_StudentFeeAssignmentRuleStudentSet_StudentFeeAssignmentRuleId");

            migrationBuilder.AlterColumn<int>(
                name: "GradePoint",
                table: "GradeMark",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StudentFeeAssignmentRuleStudentSet",
                table: "StudentFeeAssignmentRuleStudentSet",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentFeeAssignmentRuleStudentSet_StudentFeeAssignmentRuleSet_StudentFeeAssignmentRuleId",
                table: "StudentFeeAssignmentRuleStudentSet",
                column: "StudentFeeAssignmentRuleId",
                principalTable: "StudentFeeAssignmentRuleSet",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentFeeAssignmentRuleStudentSet_Students_StudentId",
                table: "StudentFeeAssignmentRuleStudentSet",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "StudentId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentFeeAssignmentRuleStudentSet_StudentFeeAssignmentRuleSet_StudentFeeAssignmentRuleId",
                table: "StudentFeeAssignmentRuleStudentSet");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentFeeAssignmentRuleStudentSet_Students_StudentId",
                table: "StudentFeeAssignmentRuleStudentSet");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StudentFeeAssignmentRuleStudentSet",
                table: "StudentFeeAssignmentRuleStudentSet");

            migrationBuilder.RenameTable(
                name: "StudentFeeAssignmentRuleStudentSet",
                newName: "StudentFeeAssignmentRuleStudent");

            migrationBuilder.RenameIndex(
                name: "IX_StudentFeeAssignmentRuleStudentSet_StudentId",
                table: "StudentFeeAssignmentRuleStudent",
                newName: "IX_StudentFeeAssignmentRuleStudent_StudentId");

            migrationBuilder.RenameIndex(
                name: "IX_StudentFeeAssignmentRuleStudentSet_StudentFeeAssignmentRuleId",
                table: "StudentFeeAssignmentRuleStudent",
                newName: "IX_StudentFeeAssignmentRuleStudent_StudentFeeAssignmentRuleId");

            migrationBuilder.AlterColumn<int>(
                name: "GradePoint",
                table: "GradeMark",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_StudentFeeAssignmentRuleStudent",
                table: "StudentFeeAssignmentRuleStudent",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentFeeAssignmentRuleStudent_StudentFeeAssignmentRuleSet_StudentFeeAssignmentRuleId",
                table: "StudentFeeAssignmentRuleStudent",
                column: "StudentFeeAssignmentRuleId",
                principalTable: "StudentFeeAssignmentRuleSet",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentFeeAssignmentRuleStudent_Students_StudentId",
                table: "StudentFeeAssignmentRuleStudent",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "StudentId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
