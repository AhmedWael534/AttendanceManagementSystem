using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AttendanceManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class MultipleBreaksSupport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BreakEndTime",
                table: "AttendanceRecords");

            migrationBuilder.RenameColumn(
                name: "BreakStartTime",
                table: "AttendanceRecords",
                newName: "CurrentBreakStartTime");

            migrationBuilder.AddColumn<double>(
                name: "TotalBreakHours",
                table: "AttendanceRecords",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TotalBreakHours",
                table: "AttendanceRecords");

            migrationBuilder.RenameColumn(
                name: "CurrentBreakStartTime",
                table: "AttendanceRecords",
                newName: "BreakStartTime");

            migrationBuilder.AddColumn<DateTime>(
                name: "BreakEndTime",
                table: "AttendanceRecords",
                type: "datetime2",
                nullable: true);
        }
    }
}
