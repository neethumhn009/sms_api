using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SMSystem.Entity.Migrations
{
    /// <inheritdoc />
    public partial class migrations_137 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Applicants_Castes_casteId",
                table: "Applicants");

            migrationBuilder.DropForeignKey(
                name: "FK_Applicants_MotherTongues_mothertongueId",
                table: "Applicants");

            migrationBuilder.DropForeignKey(
                name: "FK_Applicants_Nationalities_nationalityId",
                table: "Applicants");

            migrationBuilder.RenameColumn(
                name: "transfercertificateDate",
                table: "Applicants",
                newName: "TransferCertificateDate");

            migrationBuilder.RenameColumn(
                name: "reasonforleaving",
                table: "Applicants",
                newName: "ReasonForLeaving");

            migrationBuilder.RenameColumn(
                name: "nationalityId",
                table: "Applicants",
                newName: "NationalityId");

            migrationBuilder.RenameColumn(
                name: "mothertongueId",
                table: "Applicants",
                newName: "MotherTongueId");

            migrationBuilder.RenameColumn(
                name: "memberId",
                table: "Applicants",
                newName: "MemberId");

            migrationBuilder.RenameColumn(
                name: "lastclassattended",
                table: "Applicants",
                newName: "LastClassAttended");

            migrationBuilder.RenameColumn(
                name: "ismember",
                table: "Applicants",
                newName: "IsMember");

            migrationBuilder.RenameColumn(
                name: "isSpeciallyAbled",
                table: "Applicants",
                newName: "IsSpeciallyAbled");

            migrationBuilder.RenameColumn(
                name: "isSingleGirl",
                table: "Applicants",
                newName: "IsSingleGirl");

            migrationBuilder.RenameColumn(
                name: "isEWS",
                table: "Applicants",
                newName: "IsEWS");

            migrationBuilder.RenameColumn(
                name: "dob",
                table: "Applicants",
                newName: "DOB");

            migrationBuilder.RenameColumn(
                name: "category",
                table: "Applicants",
                newName: "Category");

            migrationBuilder.RenameColumn(
                name: "casteId",
                table: "Applicants",
                newName: "CasteId");

            migrationBuilder.RenameColumn(
                name: "transfercertificateno",
                table: "Applicants",
                newName: "TransferCertificateNumber");

            migrationBuilder.RenameIndex(
                name: "IX_Applicants_nationalityId",
                table: "Applicants",
                newName: "IX_Applicants_NationalityId");

            migrationBuilder.RenameIndex(
                name: "IX_Applicants_mothertongueId",
                table: "Applicants",
                newName: "IX_Applicants_MotherTongueId");

            migrationBuilder.RenameIndex(
                name: "IX_Applicants_casteId",
                table: "Applicants",
                newName: "IX_Applicants_CasteId");

            migrationBuilder.AddColumn<int>(
                name: "ApplicationStatus",
                table: "Applicants",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Interviews",
                columns: table => new
                {
                    InterviewId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApplicantId = table.Column<int>(type: "int", nullable: false),
                    InterviewDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Panel = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Score = table.Column<int>(type: "int", nullable: true),
                    InterviewStatus = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Interviews", x => x.InterviewId);
                    table.ForeignKey(
                        name: "FK_Interviews_Applicants_ApplicantId",
                        column: x => x.ApplicantId,
                        principalTable: "Applicants",
                        principalColumn: "ApplicantId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Interviews_ApplicantId",
                table: "Interviews",
                column: "ApplicantId");

            migrationBuilder.AddForeignKey(
                name: "FK_Applicants_Castes_CasteId",
                table: "Applicants",
                column: "CasteId",
                principalTable: "Castes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Applicants_MotherTongues_MotherTongueId",
                table: "Applicants",
                column: "MotherTongueId",
                principalTable: "MotherTongues",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Applicants_Nationalities_NationalityId",
                table: "Applicants",
                column: "NationalityId",
                principalTable: "Nationalities",
                principalColumn: "NationalityId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Applicants_Castes_CasteId",
                table: "Applicants");

            migrationBuilder.DropForeignKey(
                name: "FK_Applicants_MotherTongues_MotherTongueId",
                table: "Applicants");

            migrationBuilder.DropForeignKey(
                name: "FK_Applicants_Nationalities_NationalityId",
                table: "Applicants");

            migrationBuilder.DropTable(
                name: "Interviews");

            migrationBuilder.DropColumn(
                name: "ApplicationStatus",
                table: "Applicants");

            migrationBuilder.RenameColumn(
                name: "TransferCertificateDate",
                table: "Applicants",
                newName: "transfercertificateDate");

            migrationBuilder.RenameColumn(
                name: "ReasonForLeaving",
                table: "Applicants",
                newName: "reasonforleaving");

            migrationBuilder.RenameColumn(
                name: "NationalityId",
                table: "Applicants",
                newName: "nationalityId");

            migrationBuilder.RenameColumn(
                name: "MotherTongueId",
                table: "Applicants",
                newName: "mothertongueId");

            migrationBuilder.RenameColumn(
                name: "MemberId",
                table: "Applicants",
                newName: "memberId");

            migrationBuilder.RenameColumn(
                name: "LastClassAttended",
                table: "Applicants",
                newName: "lastclassattended");

            migrationBuilder.RenameColumn(
                name: "IsSpeciallyAbled",
                table: "Applicants",
                newName: "isSpeciallyAbled");

            migrationBuilder.RenameColumn(
                name: "IsSingleGirl",
                table: "Applicants",
                newName: "isSingleGirl");

            migrationBuilder.RenameColumn(
                name: "IsMember",
                table: "Applicants",
                newName: "ismember");

            migrationBuilder.RenameColumn(
                name: "IsEWS",
                table: "Applicants",
                newName: "isEWS");

            migrationBuilder.RenameColumn(
                name: "DOB",
                table: "Applicants",
                newName: "dob");

            migrationBuilder.RenameColumn(
                name: "Category",
                table: "Applicants",
                newName: "category");

            migrationBuilder.RenameColumn(
                name: "CasteId",
                table: "Applicants",
                newName: "casteId");

            migrationBuilder.RenameColumn(
                name: "TransferCertificateNumber",
                table: "Applicants",
                newName: "transfercertificateno");

            migrationBuilder.RenameIndex(
                name: "IX_Applicants_NationalityId",
                table: "Applicants",
                newName: "IX_Applicants_nationalityId");

            migrationBuilder.RenameIndex(
                name: "IX_Applicants_MotherTongueId",
                table: "Applicants",
                newName: "IX_Applicants_mothertongueId");

            migrationBuilder.RenameIndex(
                name: "IX_Applicants_CasteId",
                table: "Applicants",
                newName: "IX_Applicants_casteId");

            migrationBuilder.AddForeignKey(
                name: "FK_Applicants_Castes_casteId",
                table: "Applicants",
                column: "casteId",
                principalTable: "Castes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Applicants_MotherTongues_mothertongueId",
                table: "Applicants",
                column: "mothertongueId",
                principalTable: "MotherTongues",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Applicants_Nationalities_nationalityId",
                table: "Applicants",
                column: "nationalityId",
                principalTable: "Nationalities",
                principalColumn: "NationalityId");
        }
    }
}
