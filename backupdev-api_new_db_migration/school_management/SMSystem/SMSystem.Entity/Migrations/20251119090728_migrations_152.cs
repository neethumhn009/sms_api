using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SMSystem.Entity.Migrations
{
    /// <inheritdoc />
    public partial class migrations_152 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TimetableMasters_TimeTables_TimetableId1",
                table: "TimetableMasters");

            migrationBuilder.DropIndex(
                name: "IX_TimetableMasters_TimetableId1",
                table: "TimetableMasters");

            migrationBuilder.DropColumn(
                name: "TimetableId1",
                table: "TimetableMasters");

            migrationBuilder.AlterColumn<int>(
                name: "AcademicYearId",
                table: "TimeTables",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Configuration",
                table: "TimeTables",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "SchoolId",
                table: "TimeTables",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "TimeTables",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "AcademicYear",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "SMSPaymentLog",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentCaptureId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: true),
                    AcademicyearId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SMSPaymentLog", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SMSPaymentLog_AcademicYear_AcademicyearId",
                        column: x => x.AcademicyearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId");
                    table.ForeignKey(
                        name: "FK_SMSPaymentLog_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_TimeTables_SchoolId",
                table: "TimeTables",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_SMSPaymentLog_AcademicyearId",
                table: "SMSPaymentLog",
                column: "AcademicyearId");

            migrationBuilder.CreateIndex(
                name: "IX_SMSPaymentLog_SchoolId",
                table: "SMSPaymentLog",
                column: "SchoolId");

            migrationBuilder.AddForeignKey(
                name: "FK_TimeTables_Schools_SchoolId",
                table: "TimeTables",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TimeTables_Schools_SchoolId",
                table: "TimeTables");

            migrationBuilder.DropTable(
                name: "SMSPaymentLog");

            migrationBuilder.DropIndex(
                name: "IX_TimeTables_SchoolId",
                table: "TimeTables");

            migrationBuilder.DropColumn(
                name: "Configuration",
                table: "TimeTables");

            migrationBuilder.DropColumn(
                name: "SchoolId",
                table: "TimeTables");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "TimeTables");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "AcademicYear");

            migrationBuilder.AlterColumn<int>(
                name: "AcademicYearId",
                table: "TimeTables",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "TimetableId1",
                table: "TimetableMasters",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TimetableMasters_TimetableId1",
                table: "TimetableMasters",
                column: "TimetableId1");

            migrationBuilder.AddForeignKey(
                name: "FK_TimetableMasters_TimeTables_TimetableId1",
                table: "TimetableMasters",
                column: "TimetableId1",
                principalTable: "TimeTables",
                principalColumn: "Id");
        }
    }
}
