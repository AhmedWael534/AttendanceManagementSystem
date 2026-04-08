using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AttendanceManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class Phase2_Updates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AttendanceRecords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CheckInTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CheckOutTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BreakStartTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BreakEndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TotalWorkingHours = table.Column<double>(type: "float", nullable: true),
                    WorkMode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Comments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Latitude = table.Column<double>(type: "float", nullable: false),
                    Longitude = table.Column<double>(type: "float", nullable: false),
                    DistanceToOffice = table.Column<double>(type: "float", nullable: false),
                    IsSuccessful = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttendanceRecords", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TodoTasks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TaskDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TodoTasks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SpecificPermissions = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WorkLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    EndTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkLogs", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "FullName", "PasswordHash", "Role", "SpecificPermissions", "Username" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), "Ahmed Amin", "hashed_123456", "Admin", null, "ahmed.amin@ictmisr.com" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "Tarek Metwally", "hashed_123456", "Manager", null, "Tarek.Abdelfattah@ictmisr.com" },
                    { new Guid("33333333-3333-3333-3333-333333333333"), "Khaled Hamada", "hashed_123456", "Manager", null, "khaled.hamada@ictmisr.com" },
                    { new Guid("44444444-4444-4444-4444-444444444444"), "Ahmed Wael", "hashed_123456", "Employee", null, "ahmed.wael@ictmisr.com" },
                    { new Guid("55555555-5555-5555-5555-555555555555"), "Mohamed Ali", "hashed_123456", "Employee", null, "mohamed.ali@ictmisr.com" },
                    { new Guid("66666666-6666-6666-6666-666666666666"), "Ahmed Fawzy", "hashed_123456", "Employee", null, "ahmed.fawzy@ictmisr.com" },
                    { new Guid("77777777-7777-7777-7777-777777777777"), "Youssef Lashin", "hashed_123456", "Employee", null, "youssef.lashin@ictmisr.com" },
                    { new Guid("88888888-8888-8888-8888-888888888888"), "Ahmed Elhennawy", "hashed_123456", "Employee", null, "ahmed.elhennawy@ictmisr.com" },
                    { new Guid("99999999-9999-9999-9999-999999999999"), "Farah Ashraf", "hashed_123456", "Employee", null, "farah.ashraf@ictmisr.com" },
                    { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Shimaa Mohamed", "hashed_123456", "Employee", null, "shimaa.mohamed@ictmisr.com" },
                    { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Nour Safan", "hashed_123456", "Employee", null, "nour.safan@ictmisr.com" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AttendanceRecords");

            migrationBuilder.DropTable(
                name: "TodoTasks");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "WorkLogs");
        }
    }
}
