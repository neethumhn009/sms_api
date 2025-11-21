using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SMSystem.Entity.Migrations
{
    /// <inheritdoc />
    public partial class migrations_10 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Adminnotifications_AspNetUsers_SenderId",
                table: "Adminnotifications");

            migrationBuilder.DropForeignKey(
                name: "FK_ExpenseSet_ExpenseCategorySet_CategoryId",
                table: "ExpenseSet");

            migrationBuilder.DropForeignKey(
                name: "FK_Studentsibiling_Classes_ClassId",
                table: "Studentsibiling");

            migrationBuilder.DropForeignKey(
                name: "FK_Studentsibiling_Divisions_divisionId",
                table: "Studentsibiling");

            migrationBuilder.DropIndex(
                name: "IX_ExpenseSet_CategoryId",
                table: "ExpenseSet");

            migrationBuilder.DropColumn(
                name: "Amount",
                table: "ExpenseSet");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "ExpenseSet");

            migrationBuilder.DropColumn(
                name: "Tax",
                table: "ExpenseSet");

            migrationBuilder.DropColumn(
                name: "TotalAmount",
                table: "ExpenseSet");

            migrationBuilder.RenameColumn(
                name: "ExpenseType",
                table: "ExpenseSet",
                newName: "EntityType");

            migrationBuilder.RenameColumn(
                name: "Notes",
                table: "ExpenseDetailSet",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "SenderId",
                table: "Adminnotifications",
                newName: "ReceiverId");

            migrationBuilder.RenameIndex(
                name: "IX_Adminnotifications_SenderId",
                table: "Adminnotifications",
                newName: "IX_Adminnotifications_ReceiverId");

            migrationBuilder.AddColumn<int>(
                name: "AcademicYearId",
                table: "TimetableMasterSubjectCombinations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "divisionId",
                table: "Studentsibiling",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "ClassId",
                table: "Studentsibiling",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "TeacherId",
                table: "SpcStudentProgressResultCognitives",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<bool>(
                name: "Adminnotify",
                table: "Notificationcontrols",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "SuperAdminNotify",
                table: "Notificationcontrols",
                type: "bit",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Type",
                schema: "adm",
                table: "Holidays",
                type: "int",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<int>(
                name: "ExpenseCategoryId",
                table: "ExpenseSet",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExpenseName",
                table: "ExpenseSet",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<decimal>(
                name: "TotalAmount",
                table: "ExpenseDetailSet",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "ExpenseDetailSet",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ExpenseType",
                table: "ExpenseDetailSet",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Superadminnotifications",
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
                    table.PrimaryKey("PK_Superadminnotifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Superadminnotifications_AspNetUsers_ReceiverId",
                        column: x => x.ReceiverId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TimetableMasterSubjectCombinations_AcademicYearId",
                table: "TimetableMasterSubjectCombinations",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseSet_ExpenseCategoryId",
                table: "ExpenseSet",
                column: "ExpenseCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseDetailSet_CategoryId",
                table: "ExpenseDetailSet",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Superadminnotifications_ReceiverId",
                table: "Superadminnotifications",
                column: "ReceiverId");

            migrationBuilder.AddForeignKey(
                name: "FK_Adminnotifications_AspNetUsers_ReceiverId",
                table: "Adminnotifications",
                column: "ReceiverId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ExpenseDetailSet_ExpenseCategorySet_CategoryId",
                table: "ExpenseDetailSet",
                column: "CategoryId",
                principalTable: "ExpenseCategorySet",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ExpenseSet_ExpenseCategorySet_ExpenseCategoryId",
                table: "ExpenseSet",
                column: "ExpenseCategoryId",
                principalTable: "ExpenseCategorySet",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Studentsibiling_Classes_ClassId",
                table: "Studentsibiling",
                column: "ClassId",
                principalTable: "Classes",
                principalColumn: "ClassId");

            migrationBuilder.AddForeignKey(
                name: "FK_Studentsibiling_Divisions_divisionId",
                table: "Studentsibiling",
                column: "divisionId",
                principalTable: "Divisions",
                principalColumn: "DivisionId");

            migrationBuilder.AddForeignKey(
                name: "FK_TimetableMasterSubjectCombinations_AcademicYear_AcademicYearId",
                table: "TimetableMasterSubjectCombinations",
                column: "AcademicYearId",
                principalTable: "AcademicYear",
                principalColumn: "AcademicYearId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Adminnotifications_AspNetUsers_ReceiverId",
                table: "Adminnotifications");

            migrationBuilder.DropForeignKey(
                name: "FK_ExpenseDetailSet_ExpenseCategorySet_CategoryId",
                table: "ExpenseDetailSet");

            migrationBuilder.DropForeignKey(
                name: "FK_ExpenseSet_ExpenseCategorySet_ExpenseCategoryId",
                table: "ExpenseSet");

            migrationBuilder.DropForeignKey(
                name: "FK_Studentsibiling_Classes_ClassId",
                table: "Studentsibiling");

            migrationBuilder.DropForeignKey(
                name: "FK_Studentsibiling_Divisions_divisionId",
                table: "Studentsibiling");

            migrationBuilder.DropForeignKey(
                name: "FK_TimetableMasterSubjectCombinations_AcademicYear_AcademicYearId",
                table: "TimetableMasterSubjectCombinations");

            migrationBuilder.DropTable(
                name: "Superadminnotifications");

            migrationBuilder.DropIndex(
                name: "IX_TimetableMasterSubjectCombinations_AcademicYearId",
                table: "TimetableMasterSubjectCombinations");

            migrationBuilder.DropIndex(
                name: "IX_ExpenseSet_ExpenseCategoryId",
                table: "ExpenseSet");

            migrationBuilder.DropIndex(
                name: "IX_ExpenseDetailSet_CategoryId",
                table: "ExpenseDetailSet");

            migrationBuilder.DropColumn(
                name: "AcademicYearId",
                table: "TimetableMasterSubjectCombinations");

            migrationBuilder.DropColumn(
                name: "Adminnotify",
                table: "Notificationcontrols");

            migrationBuilder.DropColumn(
                name: "SuperAdminNotify",
                table: "Notificationcontrols");

            migrationBuilder.DropColumn(
                name: "ExpenseCategoryId",
                table: "ExpenseSet");

            migrationBuilder.DropColumn(
                name: "ExpenseName",
                table: "ExpenseSet");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "ExpenseDetailSet");

            migrationBuilder.DropColumn(
                name: "ExpenseType",
                table: "ExpenseDetailSet");

            migrationBuilder.RenameColumn(
                name: "EntityType",
                table: "ExpenseSet",
                newName: "ExpenseType");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "ExpenseDetailSet",
                newName: "Notes");

            migrationBuilder.RenameColumn(
                name: "ReceiverId",
                table: "Adminnotifications",
                newName: "SenderId");

            migrationBuilder.RenameIndex(
                name: "IX_Adminnotifications_ReceiverId",
                table: "Adminnotifications",
                newName: "IX_Adminnotifications_SenderId");

            migrationBuilder.AlterColumn<int>(
                name: "divisionId",
                table: "Studentsibiling",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ClassId",
                table: "Studentsibiling",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TeacherId",
                table: "SpcStudentProgressResultCognitives",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                schema: "adm",
                table: "Holidays",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<decimal>(
                name: "Amount",
                table: "ExpenseSet",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "ExpenseSet",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "Tax",
                table: "ExpenseSet",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalAmount",
                table: "ExpenseSet",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "TotalAmount",
                table: "ExpenseDetailSet",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseSet_CategoryId",
                table: "ExpenseSet",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Adminnotifications_AspNetUsers_SenderId",
                table: "Adminnotifications",
                column: "SenderId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ExpenseSet_ExpenseCategorySet_CategoryId",
                table: "ExpenseSet",
                column: "CategoryId",
                principalTable: "ExpenseCategorySet",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Studentsibiling_Classes_ClassId",
                table: "Studentsibiling",
                column: "ClassId",
                principalTable: "Classes",
                principalColumn: "ClassId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Studentsibiling_Divisions_divisionId",
                table: "Studentsibiling",
                column: "divisionId",
                principalTable: "Divisions",
                principalColumn: "DivisionId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
