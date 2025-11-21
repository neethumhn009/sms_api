using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SMSystem.Entity.Migrations
{
    /// <inheritdoc />
    public partial class migrations_125 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_StudentTeacherRfidTable_RFID",
                schema: "Transportation",
                table: "StudentTeacherRfidTable",
                column: "RFID",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_StudentTeacherRfidTable_RFID",
                schema: "Transportation",
                table: "StudentTeacherRfidTable");
        }
    }
}
