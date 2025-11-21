using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SMSystem.Entity.Migrations
{
    /// <inheritdoc />
    public partial class migrations_127 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "libraryadminNotify",
                table: "Notificationcontrols",
                type: "bit",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "libraryadminNotify",
                table: "Notificationcontrols");
        }
    }
}
