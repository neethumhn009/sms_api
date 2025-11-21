using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SMSystem.Entity.Migrations
{
    /// <inheritdoc />
    public partial class migrations_139 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TimeTables_AcademicYear_AcademicYearId",
                table: "TimeTables");

            migrationBuilder.DropForeignKey(
                name: "FK_TimeTables_Classes_ClassId",
                table: "TimeTables");

            migrationBuilder.DropForeignKey(
                name: "FK_TimeTables_Divisions_DivisionId",
                table: "TimeTables");

            migrationBuilder.DropIndex(
                name: "IX_TimeTables_ClassId",
                table: "TimeTables");

            migrationBuilder.RenameColumn(
                name: "ClassId",
                table: "TimeTables",
                newName: "AcademicStageId");

            migrationBuilder.AddColumn<int>(
                name: "ClassId",
                table: "TimetableSlots",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DivisionId",
                table: "TimetableSlots",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "WeekOfYear",
                table: "TimetableSlots",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "TimeTableType",
                table: "TimeTables",
                type: "int",
                nullable: false,
                defaultValue: 1,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "DivisionId",
                table: "TimeTables",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateTable(
                name: "TimetableMasters",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    DivisionId = table.Column<int>(type: "int", nullable: false),
                    TimetableId = table.Column<int>(type: "int", nullable: false),
                    DayOfWeek = table.Column<int>(type: "int", nullable: false),
                    WeekOfYear = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Period1SubjectId = table.Column<int>(type: "int", nullable: true),
                    Period1TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Period2SubjectId = table.Column<int>(type: "int", nullable: true),
                    Period2TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Period3SubjectId = table.Column<int>(type: "int", nullable: true),
                    Period3TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Period4SubjectId = table.Column<int>(type: "int", nullable: true),
                    Period4TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Period5SubjectId = table.Column<int>(type: "int", nullable: true),
                    Period5TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Period6SubjectId = table.Column<int>(type: "int", nullable: true),
                    Period6TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Period7SubjectId = table.Column<int>(type: "int", nullable: true),
                    Period7TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Period8SubjectId = table.Column<int>(type: "int", nullable: true),
                    Period8TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Period9SubjectId = table.Column<int>(type: "int", nullable: true),
                    Period9TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Period10SubjectId = table.Column<int>(type: "int", nullable: true),
                    Period10TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    TimetableId1 = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TimetableMasters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TimetableMasters_AspNetUsers_Period10TeacherId",
                        column: x => x.Period10TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TimetableMasters_AspNetUsers_Period1TeacherId",
                        column: x => x.Period1TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TimetableMasters_AspNetUsers_Period2TeacherId",
                        column: x => x.Period2TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TimetableMasters_AspNetUsers_Period3TeacherId",
                        column: x => x.Period3TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TimetableMasters_AspNetUsers_Period4TeacherId",
                        column: x => x.Period4TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TimetableMasters_AspNetUsers_Period5TeacherId",
                        column: x => x.Period5TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TimetableMasters_AspNetUsers_Period6TeacherId",
                        column: x => x.Period6TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TimetableMasters_AspNetUsers_Period7TeacherId",
                        column: x => x.Period7TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TimetableMasters_AspNetUsers_Period8TeacherId",
                        column: x => x.Period8TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TimetableMasters_AspNetUsers_Period9TeacherId",
                        column: x => x.Period9TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TimetableMasters_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TimetableMasters_Divisions_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TimetableMasters_Subject_Period10SubjectId",
                        column: x => x.Period10SubjectId,
                        principalTable: "Subject",
                        principalColumn: "SubjectId");
                    table.ForeignKey(
                        name: "FK_TimetableMasters_Subject_Period1SubjectId",
                        column: x => x.Period1SubjectId,
                        principalTable: "Subject",
                        principalColumn: "SubjectId");
                    table.ForeignKey(
                        name: "FK_TimetableMasters_Subject_Period2SubjectId",
                        column: x => x.Period2SubjectId,
                        principalTable: "Subject",
                        principalColumn: "SubjectId");
                    table.ForeignKey(
                        name: "FK_TimetableMasters_Subject_Period3SubjectId",
                        column: x => x.Period3SubjectId,
                        principalTable: "Subject",
                        principalColumn: "SubjectId");
                    table.ForeignKey(
                        name: "FK_TimetableMasters_Subject_Period4SubjectId",
                        column: x => x.Period4SubjectId,
                        principalTable: "Subject",
                        principalColumn: "SubjectId");
                    table.ForeignKey(
                        name: "FK_TimetableMasters_Subject_Period5SubjectId",
                        column: x => x.Period5SubjectId,
                        principalTable: "Subject",
                        principalColumn: "SubjectId");
                    table.ForeignKey(
                        name: "FK_TimetableMasters_Subject_Period6SubjectId",
                        column: x => x.Period6SubjectId,
                        principalTable: "Subject",
                        principalColumn: "SubjectId");
                    table.ForeignKey(
                        name: "FK_TimetableMasters_Subject_Period7SubjectId",
                        column: x => x.Period7SubjectId,
                        principalTable: "Subject",
                        principalColumn: "SubjectId");
                    table.ForeignKey(
                        name: "FK_TimetableMasters_Subject_Period8SubjectId",
                        column: x => x.Period8SubjectId,
                        principalTable: "Subject",
                        principalColumn: "SubjectId");
                    table.ForeignKey(
                        name: "FK_TimetableMasters_Subject_Period9SubjectId",
                        column: x => x.Period9SubjectId,
                        principalTable: "Subject",
                        principalColumn: "SubjectId");
                    table.ForeignKey(
                        name: "FK_TimetableMasters_TimeTables_TimetableId",
                        column: x => x.TimetableId,
                        principalTable: "TimeTables",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TimetableMasters_TimeTables_TimetableId1",
                        column: x => x.TimetableId1,
                        principalTable: "TimeTables",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_TimetableSlots_ClassId",
                table: "TimetableSlots",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_TimetableSlots_DivisionId",
                table: "TimetableSlots",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_TimeTables_AcademicStageId_AcademicYearId",
                table: "TimeTables",
                columns: new[] { "AcademicStageId", "AcademicYearId" });

            migrationBuilder.CreateIndex(
                name: "IX_TimetableMaster_Class_Division_Timetable_Date",
                table: "TimetableMasters",
                columns: new[] { "ClassId", "DivisionId", "TimetableId", "Date" });

            migrationBuilder.CreateIndex(
                name: "IX_TimetableMasters_DivisionId",
                table: "TimetableMasters",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_TimetableMasters_Period10SubjectId",
                table: "TimetableMasters",
                column: "Period10SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_TimetableMasters_Period10TeacherId",
                table: "TimetableMasters",
                column: "Period10TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_TimetableMasters_Period1SubjectId",
                table: "TimetableMasters",
                column: "Period1SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_TimetableMasters_Period1TeacherId",
                table: "TimetableMasters",
                column: "Period1TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_TimetableMasters_Period2SubjectId",
                table: "TimetableMasters",
                column: "Period2SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_TimetableMasters_Period2TeacherId",
                table: "TimetableMasters",
                column: "Period2TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_TimetableMasters_Period3SubjectId",
                table: "TimetableMasters",
                column: "Period3SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_TimetableMasters_Period3TeacherId",
                table: "TimetableMasters",
                column: "Period3TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_TimetableMasters_Period4SubjectId",
                table: "TimetableMasters",
                column: "Period4SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_TimetableMasters_Period4TeacherId",
                table: "TimetableMasters",
                column: "Period4TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_TimetableMasters_Period5SubjectId",
                table: "TimetableMasters",
                column: "Period5SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_TimetableMasters_Period5TeacherId",
                table: "TimetableMasters",
                column: "Period5TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_TimetableMasters_Period6SubjectId",
                table: "TimetableMasters",
                column: "Period6SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_TimetableMasters_Period6TeacherId",
                table: "TimetableMasters",
                column: "Period6TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_TimetableMasters_Period7SubjectId",
                table: "TimetableMasters",
                column: "Period7SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_TimetableMasters_Period7TeacherId",
                table: "TimetableMasters",
                column: "Period7TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_TimetableMasters_Period8SubjectId",
                table: "TimetableMasters",
                column: "Period8SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_TimetableMasters_Period8TeacherId",
                table: "TimetableMasters",
                column: "Period8TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_TimetableMasters_Period9SubjectId",
                table: "TimetableMasters",
                column: "Period9SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_TimetableMasters_Period9TeacherId",
                table: "TimetableMasters",
                column: "Period9TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_TimetableMasters_TimetableId",
                table: "TimetableMasters",
                column: "TimetableId");

            migrationBuilder.CreateIndex(
                name: "IX_TimetableMasters_TimetableId1",
                table: "TimetableMasters",
                column: "TimetableId1");

            migrationBuilder.AddForeignKey(
                name: "FK_TimeTables_AcademicYear_AcademicYearId",
                table: "TimeTables",
                column: "AcademicYearId",
                principalTable: "AcademicYear",
                principalColumn: "AcademicYearId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TimeTables_AcademicsStage_AcademicStageId",
                table: "TimeTables",
                column: "AcademicStageId",
                principalTable: "AcademicsStage",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TimeTables_Divisions_DivisionId",
                table: "TimeTables",
                column: "DivisionId",
                principalTable: "Divisions",
                principalColumn: "DivisionId");

            migrationBuilder.AddForeignKey(
                name: "FK_TimetableSlots_Classes_ClassId",
                table: "TimetableSlots",
                column: "ClassId",
                principalTable: "Classes",
                principalColumn: "ClassId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TimetableSlots_Divisions_DivisionId",
                table: "TimetableSlots",
                column: "DivisionId",
                principalTable: "Divisions",
                principalColumn: "DivisionId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TimeTables_AcademicYear_AcademicYearId",
                table: "TimeTables");

            migrationBuilder.DropForeignKey(
                name: "FK_TimeTables_AcademicsStage_AcademicStageId",
                table: "TimeTables");

            migrationBuilder.DropForeignKey(
                name: "FK_TimeTables_Divisions_DivisionId",
                table: "TimeTables");

            migrationBuilder.DropForeignKey(
                name: "FK_TimetableSlots_Classes_ClassId",
                table: "TimetableSlots");

            migrationBuilder.DropForeignKey(
                name: "FK_TimetableSlots_Divisions_DivisionId",
                table: "TimetableSlots");

            migrationBuilder.DropTable(
                name: "TimetableMasters");

            migrationBuilder.DropIndex(
                name: "IX_TimetableSlots_ClassId",
                table: "TimetableSlots");

            migrationBuilder.DropIndex(
                name: "IX_TimetableSlots_DivisionId",
                table: "TimetableSlots");

            migrationBuilder.DropIndex(
                name: "IX_TimeTables_AcademicStageId_AcademicYearId",
                table: "TimeTables");

            migrationBuilder.DropColumn(
                name: "ClassId",
                table: "TimetableSlots");

            migrationBuilder.DropColumn(
                name: "DivisionId",
                table: "TimetableSlots");

            migrationBuilder.DropColumn(
                name: "WeekOfYear",
                table: "TimetableSlots");

            migrationBuilder.RenameColumn(
                name: "AcademicStageId",
                table: "TimeTables",
                newName: "ClassId");

            migrationBuilder.AlterColumn<int>(
                name: "TimeTableType",
                table: "TimeTables",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 1);

            migrationBuilder.AlterColumn<int>(
                name: "DivisionId",
                table: "TimeTables",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TimeTables_ClassId",
                table: "TimeTables",
                column: "ClassId");

            migrationBuilder.AddForeignKey(
                name: "FK_TimeTables_AcademicYear_AcademicYearId",
                table: "TimeTables",
                column: "AcademicYearId",
                principalTable: "AcademicYear",
                principalColumn: "AcademicYearId");

            migrationBuilder.AddForeignKey(
                name: "FK_TimeTables_Classes_ClassId",
                table: "TimeTables",
                column: "ClassId",
                principalTable: "Classes",
                principalColumn: "ClassId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TimeTables_Divisions_DivisionId",
                table: "TimeTables",
                column: "DivisionId",
                principalTable: "Divisions",
                principalColumn: "DivisionId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
