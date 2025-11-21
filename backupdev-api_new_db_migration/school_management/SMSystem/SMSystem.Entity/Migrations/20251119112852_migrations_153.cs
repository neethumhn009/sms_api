using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SMSystem.Entity.Migrations
{
    /// <inheritdoc />
    public partial class migrations_153 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GuardianAadhaarNumber",
                table: "Applicants",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GuardianEmailAddress",
                table: "Applicants",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GuardianFirstName",
                table: "Applicants",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GuardianLastName",
                table: "Applicants",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GuardianMobileNumber",
                table: "Applicants",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GuardianOccupation",
                table: "Applicants",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GuardianQualification",
                table: "Applicants",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocalGuardian",
                table: "Applicants",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GuardianAadhaarNumber",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "GuardianEmailAddress",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "GuardianFirstName",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "GuardianLastName",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "GuardianMobileNumber",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "GuardianOccupation",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "GuardianQualification",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "LocalGuardian",
                table: "Applicants");
        }
    }
}
