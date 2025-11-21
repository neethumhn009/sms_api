using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SMSystem.Entity.Migrations
{
    /// <inheritdoc />
    public partial class migrations_122 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AcademicYearId",
                table: "TimeTableMasterSubjectSplits",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "TeacherAllocations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsUnpaid",
                table: "TeacherAllocations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "RequiredPeriodsPerWeek",
                table: "TeacherAllocations",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Hrmsadminnotification",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReceiverId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hrmsadminnotification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Hrmsadminnotification_AspNetUsers_ReceiverId",
                        column: x => x.ReceiverId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TimeTableMasterSubjectSplits_AcademicYearId",
                table: "TimeTableMasterSubjectSplits",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_Hrmsadminnotification_ReceiverId",
                table: "Hrmsadminnotification",
                column: "ReceiverId");

            migrationBuilder.AddForeignKey(
                name: "FK_TimeTableMasterSubjectSplits_AcademicYear_AcademicYearId",
                table: "TimeTableMasterSubjectSplits",
                column: "AcademicYearId",
                principalTable: "AcademicYear",
                principalColumn: "AcademicYearId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TimeTableMasterSubjectSplits_AcademicYear_AcademicYearId",
                table: "TimeTableMasterSubjectSplits");

            migrationBuilder.DropTable(
                name: "Hrmsadminnotification");

            migrationBuilder.DropIndex(
                name: "IX_TimeTableMasterSubjectSplits_AcademicYearId",
                table: "TimeTableMasterSubjectSplits");

            migrationBuilder.DropColumn(
                name: "AcademicYearId",
                table: "TimeTableMasterSubjectSplits");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "TeacherAllocations");

            migrationBuilder.DropColumn(
                name: "IsUnpaid",
                table: "TeacherAllocations");

            migrationBuilder.DropColumn(
                name: "RequiredPeriodsPerWeek",
                table: "TeacherAllocations");
        }
    }
}
