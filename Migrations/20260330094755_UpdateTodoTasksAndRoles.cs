using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AttendanceManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTodoTasksAndRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsCompleted",
                table: "TodoTasks");

            migrationBuilder.AddColumn<TimeSpan>(
                name: "EndTime",
                table: "TodoTasks",
                type: "time",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RelatedWorkLogId",
                table: "TodoTasks",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<TimeSpan>(
                name: "StartTime",
                table: "TodoTasks",
                type: "time",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "TodoTasks",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndTime",
                table: "TodoTasks");

            migrationBuilder.DropColumn(
                name: "RelatedWorkLogId",
                table: "TodoTasks");

            migrationBuilder.DropColumn(
                name: "StartTime",
                table: "TodoTasks");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "TodoTasks");

            migrationBuilder.AddColumn<bool>(
                name: "IsCompleted",
                table: "TodoTasks",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
