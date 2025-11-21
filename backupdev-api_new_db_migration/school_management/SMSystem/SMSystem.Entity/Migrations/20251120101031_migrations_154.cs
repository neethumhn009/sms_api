using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SMSystem.Entity.Migrations
{
    /// <inheritdoc />
    public partial class migrations_154 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StudentFeeAssignmentRuleStream",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentFeeAssignmentRuleId = table.Column<int>(type: "int", nullable: false),
                    StreamId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentFeeAssignmentRuleStream", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentFeeAssignmentRuleStream_StudentFeeAssignmentRuleSet_StudentFeeAssignmentRuleId",
                        column: x => x.StudentFeeAssignmentRuleId,
                        principalTable: "StudentFeeAssignmentRuleSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentFeeAssignmentRuleStream_streamschool_StreamId",
                        column: x => x.StreamId,
                        principalTable: "streamschool",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeAssignmentRuleStream_StreamId",
                table: "StudentFeeAssignmentRuleStream",
                column: "StreamId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeAssignmentRuleStream_StudentFeeAssignmentRuleId",
                table: "StudentFeeAssignmentRuleStream",
                column: "StudentFeeAssignmentRuleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StudentFeeAssignmentRuleStream");
        }
    }
}
