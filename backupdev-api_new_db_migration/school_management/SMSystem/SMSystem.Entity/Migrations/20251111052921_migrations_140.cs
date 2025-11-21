using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SMSystem.Entity.Migrations
{
    /// <inheritdoc />
    public partial class migrations_140 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RollNo",
                table: "Applicants");

            migrationBuilder.AlterColumn<string>(
                name: "ParentId",
                table: "LeaveRequests",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "CategoryLeave",
                table: "LeaveRequests",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "SlNo",
                table: "DeviceManagement",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "DeviceId",
                table: "DeviceManagement",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<decimal>(
                name: "AdmissionFeeAmount",
                table: "Applicants",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AdmissionFeeOrderId",
                table: "Applicants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AdmissionFeePaymentDate",
                table: "Applicants",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AdmissionFeePaymentId",
                table: "Applicants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AdmissionFeePaymentMethod",
                table: "Applicants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AdmissionFeePaymentStatus",
                table: "Applicants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ApplicationFeeAmount",
                table: "Applicants",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApplicationFeeOrderId",
                table: "Applicants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApplicationFeePaymentDate",
                table: "Applicants",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApplicationFeePaymentId",
                table: "Applicants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApplicationFeePaymentMethod",
                table: "Applicants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApplicationFeePaymentStatus",
                table: "Applicants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequests_ParentId",
                table: "LeaveRequests",
                column: "ParentId");

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveRequests_AspNetUsers_ParentId",
                table: "LeaveRequests",
                column: "ParentId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LeaveRequests_AspNetUsers_ParentId",
                table: "LeaveRequests");

            migrationBuilder.DropIndex(
                name: "IX_LeaveRequests_ParentId",
                table: "LeaveRequests");

            migrationBuilder.DropColumn(
                name: "AdmissionFeeAmount",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "AdmissionFeeOrderId",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "AdmissionFeePaymentDate",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "AdmissionFeePaymentId",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "AdmissionFeePaymentMethod",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "AdmissionFeePaymentStatus",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "ApplicationFeeAmount",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "ApplicationFeeOrderId",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "ApplicationFeePaymentDate",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "ApplicationFeePaymentId",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "ApplicationFeePaymentMethod",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "ApplicationFeePaymentStatus",
                table: "Applicants");

            migrationBuilder.AlterColumn<string>(
                name: "ParentId",
                table: "LeaveRequests",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<int>(
                name: "CategoryLeave",
                table: "LeaveRequests",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "SlNo",
                table: "DeviceManagement",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "DeviceId",
                table: "DeviceManagement",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "RollNo",
                table: "Applicants",
                type: "int",
                nullable: true);
        }
    }
}
