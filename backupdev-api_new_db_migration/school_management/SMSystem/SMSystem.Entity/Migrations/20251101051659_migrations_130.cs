using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SMSystem.Entity.Migrations
{
    /// <inheritdoc />
    public partial class migrations_130 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SchoolStreamId",
                table: "Students",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Students_SchoolStreamId",
                table: "Students",
                column: "SchoolStreamId");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_streamschool_SchoolStreamId",
                table: "Students",
                column: "SchoolStreamId",
                principalTable: "streamschool",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_streamschool_SchoolStreamId",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Students_SchoolStreamId",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "SchoolStreamId",
                table: "Students");
        }
    }
}
