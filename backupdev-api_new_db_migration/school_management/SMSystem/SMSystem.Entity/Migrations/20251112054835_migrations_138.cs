using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SMSystem.Entity.Migrations
{
    /// <inheritdoc />
    public partial class migrations_138 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentFeeAssignmentRulePeriodSet_FeeAdjustmentRuleSet_AdjustId",
                table: "StudentFeeAssignmentRulePeriodSet");

            migrationBuilder.DropForeignKey(
                name: "FK_TimetableConfigs_Schools_SchoolId",
                table: "TimetableConfigs");

            migrationBuilder.DropColumn(
                name: "Parameter",
                table: "TimetableConfigs");

            migrationBuilder.RenameColumn(
                name: "AdjustId",
                table: "StudentFeeAssignmentRulePeriodSet",
                newName: "AdjustTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_StudentFeeAssignmentRulePeriodSet_AdjustId",
                table: "StudentFeeAssignmentRulePeriodSet",
                newName: "IX_StudentFeeAssignmentRulePeriodSet_AdjustTypeId");

            migrationBuilder.AddColumn<int>(
                name: "TimeTableType",
                table: "TimeTables",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Version",
                table: "TimeTables",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "AcademicStageId",
                table: "TimetableConfigs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AcademicYearId",
                table: "TimetableConfigs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "createdby",
                table: "Notice",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PreferredSubjects",
                table: "Applicants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RejectionReason",
                table: "Applicants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StreamId",
                table: "Applicants",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TenthBoardName",
                table: "Applicants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TenthMarksheetPath",
                table: "Applicants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TenthPercentage",
                table: "Applicants",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TeacherRequirements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    AcademicYearId = table.Column<int>(type: "int", nullable: false),
                    AcademicStageId = table.Column<int>(type: "int", nullable: false),
                    SubjectId = table.Column<int>(type: "int", nullable: false),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    DivisionId = table.Column<int>(type: "int", nullable: false),
                    RequiredPeriodsPerWeek = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherRequirements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeacherRequirements_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeacherRequirements_AcademicsStage_AcademicStageId",
                        column: x => x.AcademicStageId,
                        principalTable: "AcademicsStage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeacherRequirements_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeacherRequirements_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeacherRequirements_Divisions_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeacherRequirements_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeacherRequirements_Subject_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subject",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TimetableSlots",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DayOfWeek = table.Column<int>(type: "int", nullable: false),
                    StartTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    EndTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    SubjectId = table.Column<int>(type: "int", nullable: true),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    TimetableId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TimetableSlots", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TimetableSlots_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TimetableSlots_Subject_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subject",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TimetableSlots_TimeTables_TimetableId",
                        column: x => x.TimetableId,
                        principalTable: "TimeTables",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TimetableConfigs_AcademicStageId",
                table: "TimetableConfigs",
                column: "AcademicStageId");

            migrationBuilder.CreateIndex(
                name: "IX_TimetableConfigs_AcademicYearId",
                table: "TimetableConfigs",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_Applicants_StreamId",
                table: "Applicants",
                column: "StreamId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherRequirements_AcademicStageId",
                table: "TeacherRequirements",
                column: "AcademicStageId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherRequirements_AcademicYearId_AcademicStageId_SubjectId_ClassId_DivisionId",
                table: "TeacherRequirements",
                columns: new[] { "AcademicYearId", "AcademicStageId", "SubjectId", "ClassId", "DivisionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TeacherRequirements_ClassId",
                table: "TeacherRequirements",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherRequirements_DivisionId",
                table: "TeacherRequirements",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherRequirements_SchoolId",
                table: "TeacherRequirements",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherRequirements_SubjectId",
                table: "TeacherRequirements",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherRequirements_TeacherId",
                table: "TeacherRequirements",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_TimetableSlot_TimetableId_Date_StartTime",
                table: "TimetableSlots",
                columns: new[] { "TimetableId", "Date", "StartTime" });

            migrationBuilder.CreateIndex(
                name: "IX_TimetableSlots_SubjectId",
                table: "TimetableSlots",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_TimetableSlots_TeacherId",
                table: "TimetableSlots",
                column: "TeacherId");

            migrationBuilder.AddForeignKey(
                name: "FK_Applicants_streamschool_StreamId",
                table: "Applicants",
                column: "StreamId",
                principalTable: "streamschool",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentFeeAssignmentRulePeriodSet_FeeAdjustmentTypeSet_AdjustTypeId",
                table: "StudentFeeAssignmentRulePeriodSet",
                column: "AdjustTypeId",
                principalTable: "FeeAdjustmentTypeSet",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TimetableConfigs_AcademicYear_AcademicYearId",
                table: "TimetableConfigs",
                column: "AcademicYearId",
                principalTable: "AcademicYear",
                principalColumn: "AcademicYearId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TimetableConfigs_AcademicsStage_AcademicStageId",
                table: "TimetableConfigs",
                column: "AcademicStageId",
                principalTable: "AcademicsStage",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TimetableConfigs_Schools_SchoolId",
                table: "TimetableConfigs",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Applicants_streamschool_StreamId",
                table: "Applicants");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentFeeAssignmentRulePeriodSet_FeeAdjustmentTypeSet_AdjustTypeId",
                table: "StudentFeeAssignmentRulePeriodSet");

            migrationBuilder.DropForeignKey(
                name: "FK_TimetableConfigs_AcademicYear_AcademicYearId",
                table: "TimetableConfigs");

            migrationBuilder.DropForeignKey(
                name: "FK_TimetableConfigs_AcademicsStage_AcademicStageId",
                table: "TimetableConfigs");

            migrationBuilder.DropForeignKey(
                name: "FK_TimetableConfigs_Schools_SchoolId",
                table: "TimetableConfigs");

            migrationBuilder.DropTable(
                name: "TeacherRequirements");

            migrationBuilder.DropTable(
                name: "TimetableSlots");

            migrationBuilder.DropIndex(
                name: "IX_TimetableConfigs_AcademicStageId",
                table: "TimetableConfigs");

            migrationBuilder.DropIndex(
                name: "IX_TimetableConfigs_AcademicYearId",
                table: "TimetableConfigs");

            migrationBuilder.DropIndex(
                name: "IX_Applicants_StreamId",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "TimeTableType",
                table: "TimeTables");

            migrationBuilder.DropColumn(
                name: "Version",
                table: "TimeTables");

            migrationBuilder.DropColumn(
                name: "AcademicStageId",
                table: "TimetableConfigs");

            migrationBuilder.DropColumn(
                name: "AcademicYearId",
                table: "TimetableConfigs");

            migrationBuilder.DropColumn(
                name: "createdby",
                table: "Notice");

            migrationBuilder.DropColumn(
                name: "PreferredSubjects",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "RejectionReason",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "StreamId",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "TenthBoardName",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "TenthMarksheetPath",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "TenthPercentage",
                table: "Applicants");

            migrationBuilder.RenameColumn(
                name: "AdjustTypeId",
                table: "StudentFeeAssignmentRulePeriodSet",
                newName: "AdjustId");

            migrationBuilder.RenameIndex(
                name: "IX_StudentFeeAssignmentRulePeriodSet_AdjustTypeId",
                table: "StudentFeeAssignmentRulePeriodSet",
                newName: "IX_StudentFeeAssignmentRulePeriodSet_AdjustId");

            migrationBuilder.AddColumn<string>(
                name: "Parameter",
                table: "TimetableConfigs",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentFeeAssignmentRulePeriodSet_FeeAdjustmentRuleSet_AdjustId",
                table: "StudentFeeAssignmentRulePeriodSet",
                column: "AdjustId",
                principalTable: "FeeAdjustmentRuleSet",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TimetableConfigs_Schools_SchoolId",
                table: "TimetableConfigs",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id");
        }
    }
}
