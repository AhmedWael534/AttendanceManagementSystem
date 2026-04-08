using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AttendanceManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddHistoricalSeedDataToApril6 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AttendanceRecords",
                columns: new[] { "Id", "CheckInTime", "CheckOutTime", "Comments", "CurrentBreakStartTime", "DistanceToOffice", "EmployeeName", "IsSuccessful", "Latitude", "Longitude", "Timestamp", "TotalBreakHours", "TotalWorkingHours", "UserId", "WorkMode" },
                values: new object[,]
                {
                    { new Guid("a0000000-0000-0000-0000-000100000000"), new DateTime(2026, 4, 6, 8, 51, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 6, 17, 47, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 4, 6, 8, 51, 0, 0, DateTimeKind.Utc), 0.66000000000000003, 8.2699999999999996, new Guid("44444444-4444-4444-4444-444444444444"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000100000004"), new DateTime(2026, 4, 2, 10, 54, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 2, 18, 11, 0, 0, DateTimeKind.Utc), null, null, 748.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 4, 2, 10, 54, 0, 0, DateTimeKind.Utc), 0.40000000000000002, 6.8799999999999999, new Guid("44444444-4444-4444-4444-444444444444"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000100000005"), new DateTime(2026, 4, 1, 8, 33, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 1, 17, 32, 0, 0, DateTimeKind.Utc), null, null, 2040.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 4, 1, 8, 33, 0, 0, DateTimeKind.Utc), 0.64000000000000001, 8.3399999999999999, new Guid("44444444-4444-4444-4444-444444444444"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000100000006"), new DateTime(2026, 3, 31, 9, 9, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 31, 17, 8, 0, 0, DateTimeKind.Utc), null, null, 2233.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 3, 31, 9, 9, 0, 0, DateTimeKind.Utc), 0.0, 7.9800000000000004, new Guid("44444444-4444-4444-4444-444444444444"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000100000007"), new DateTime(2026, 3, 30, 8, 48, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 30, 17, 39, 0, 0, DateTimeKind.Utc), null, null, 1139.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 3, 30, 8, 48, 0, 0, DateTimeKind.Utc), 1.1499999999999999, 7.7000000000000002, new Guid("44444444-4444-4444-4444-444444444444"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000100000008"), new DateTime(2026, 3, 29, 9, 38, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 29, 17, 48, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 3, 29, 9, 38, 0, 0, DateTimeKind.Utc), 1.3300000000000001, 6.8399999999999999, new Guid("44444444-4444-4444-4444-444444444444"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000100000011"), new DateTime(2026, 3, 26, 10, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 26, 18, 19, 0, 0, DateTimeKind.Utc), null, null, 402.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 3, 26, 10, 30, 0, 0, DateTimeKind.Utc), 0.88, 6.9400000000000004, new Guid("44444444-4444-4444-4444-444444444444"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000100000012"), new DateTime(2026, 3, 25, 10, 11, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 25, 17, 41, 0, 0, DateTimeKind.Utc), null, null, 898.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 3, 25, 10, 11, 0, 0, DateTimeKind.Utc), 0.40999999999999998, 7.0899999999999999, new Guid("44444444-4444-4444-4444-444444444444"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000100000013"), new DateTime(2026, 3, 24, 8, 34, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 24, 16, 49, 0, 0, DateTimeKind.Utc), null, null, 1868.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 3, 24, 8, 34, 0, 0, DateTimeKind.Utc), 0.98999999999999999, 7.2599999999999998, new Guid("44444444-4444-4444-4444-444444444444"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000100000014"), new DateTime(2026, 3, 23, 10, 3, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 23, 17, 21, 0, 0, DateTimeKind.Utc), null, null, 1421.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 3, 23, 10, 3, 0, 0, DateTimeKind.Utc), 0.54000000000000004, 6.7599999999999998, new Guid("44444444-4444-4444-4444-444444444444"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000100000015"), new DateTime(2026, 3, 22, 9, 18, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 22, 18, 24, 0, 0, DateTimeKind.Utc), null, null, 2109.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 3, 22, 9, 18, 0, 0, DateTimeKind.Utc), 0.66000000000000003, 8.4399999999999995, new Guid("44444444-4444-4444-4444-444444444444"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000100000018"), new DateTime(2026, 3, 19, 10, 22, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 19, 18, 45, 0, 0, DateTimeKind.Utc), null, null, 656.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 3, 19, 10, 22, 0, 0, DateTimeKind.Utc), 0.52000000000000002, 7.8600000000000003, new Guid("44444444-4444-4444-4444-444444444444"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000100000019"), new DateTime(2026, 3, 18, 9, 6, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 18, 16, 51, 0, 0, DateTimeKind.Utc), null, null, 1561.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 3, 18, 9, 6, 0, 0, DateTimeKind.Utc), 0.51000000000000001, 7.2400000000000002, new Guid("44444444-4444-4444-4444-444444444444"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000100000020"), new DateTime(2026, 3, 17, 8, 2, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 17, 16, 45, 0, 0, DateTimeKind.Utc), null, null, 141.0, "Ahmed Wael", false, 0.0, 0.0, new DateTime(2026, 3, 17, 8, 2, 0, 0, DateTimeKind.Utc), 1.01, 7.71, new Guid("44444444-4444-4444-4444-444444444444"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000100000021"), new DateTime(2026, 3, 16, 10, 56, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 16, 18, 19, 0, 0, DateTimeKind.Utc), null, null, 2106.0, "Ahmed Wael", false, 0.0, 0.0, new DateTime(2026, 3, 16, 10, 56, 0, 0, DateTimeKind.Utc), 1.23, 6.1500000000000004, new Guid("44444444-4444-4444-4444-444444444444"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000100000022"), new DateTime(2026, 3, 15, 10, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 15, 17, 48, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 3, 15, 10, 35, 0, 0, DateTimeKind.Utc), 0.42999999999999999, 6.79, new Guid("44444444-4444-4444-4444-444444444444"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000100000025"), new DateTime(2026, 3, 12, 8, 59, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 12, 16, 26, 0, 0, DateTimeKind.Utc), null, null, 1264.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 3, 12, 8, 59, 0, 0, DateTimeKind.Utc), 1.3200000000000001, 6.1299999999999999, new Guid("44444444-4444-4444-4444-444444444444"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000100000026"), new DateTime(2026, 3, 11, 8, 48, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 11, 17, 38, 0, 0, DateTimeKind.Utc), null, null, 691.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 3, 11, 8, 48, 0, 0, DateTimeKind.Utc), 1.05, 7.7800000000000002, new Guid("44444444-4444-4444-4444-444444444444"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000100000027"), new DateTime(2026, 3, 10, 8, 27, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 10, 17, 4, 0, 0, DateTimeKind.Utc), null, null, 1311.0, "Ahmed Wael", false, 0.0, 0.0, new DateTime(2026, 3, 10, 8, 27, 0, 0, DateTimeKind.Utc), 0.19, 8.4299999999999997, new Guid("44444444-4444-4444-4444-444444444444"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000100000028"), new DateTime(2026, 3, 9, 8, 5, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 9, 15, 58, 0, 0, DateTimeKind.Utc), null, null, 2121.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 3, 9, 8, 5, 0, 0, DateTimeKind.Utc), 0.92000000000000004, 6.96, new Guid("44444444-4444-4444-4444-444444444444"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000100000029"), new DateTime(2026, 3, 8, 10, 46, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 8, 18, 4, 0, 0, DateTimeKind.Utc), null, null, 20.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 3, 8, 10, 46, 0, 0, DateTimeKind.Utc), 1.3799999999999999, 5.9199999999999999, new Guid("44444444-4444-4444-4444-444444444444"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000100000032"), new DateTime(2026, 3, 5, 9, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 5, 16, 44, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 3, 5, 9, 23, 0, 0, DateTimeKind.Utc), 1.1799999999999999, 6.1699999999999999, new Guid("44444444-4444-4444-4444-444444444444"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000100000033"), new DateTime(2026, 3, 4, 10, 33, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 4, 19, 8, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 3, 4, 10, 33, 0, 0, DateTimeKind.Utc), 0.25, 8.3300000000000001, new Guid("44444444-4444-4444-4444-444444444444"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000100000034"), new DateTime(2026, 3, 3, 10, 15, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 3, 18, 59, 0, 0, DateTimeKind.Utc), null, null, 1426.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 3, 3, 10, 15, 0, 0, DateTimeKind.Utc), 0.98999999999999999, 7.7400000000000002, new Guid("44444444-4444-4444-4444-444444444444"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000100000035"), new DateTime(2026, 3, 2, 10, 21, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 18, 8, 0, 0, DateTimeKind.Utc), null, null, 2319.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 3, 2, 10, 21, 0, 0, DateTimeKind.Utc), 0.84999999999999998, 6.9299999999999997, new Guid("44444444-4444-4444-4444-444444444444"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000100000039"), new DateTime(2026, 2, 26, 10, 31, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 26, 18, 48, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 2, 26, 10, 31, 0, 0, DateTimeKind.Utc), 0.20999999999999999, 8.0700000000000003, new Guid("44444444-4444-4444-4444-444444444444"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000100000040"), new DateTime(2026, 2, 25, 8, 5, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 25, 15, 22, 0, 0, DateTimeKind.Utc), null, null, 667.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 2, 25, 8, 5, 0, 0, DateTimeKind.Utc), 1.5, 5.7800000000000002, new Guid("44444444-4444-4444-4444-444444444444"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000100000041"), new DateTime(2026, 2, 24, 9, 3, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 24, 16, 49, 0, 0, DateTimeKind.Utc), null, null, 1047.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 2, 24, 9, 3, 0, 0, DateTimeKind.Utc), 0.47999999999999998, 7.29, new Guid("44444444-4444-4444-4444-444444444444"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000100000042"), new DateTime(2026, 2, 23, 10, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 23, 18, 57, 0, 0, DateTimeKind.Utc), null, null, 2054.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 2, 23, 10, 35, 0, 0, DateTimeKind.Utc), 0.28999999999999998, 8.0800000000000001, new Guid("44444444-4444-4444-4444-444444444444"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000100000043"), new DateTime(2026, 2, 22, 9, 47, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 22, 18, 27, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 2, 22, 9, 47, 0, 0, DateTimeKind.Utc), 0.23000000000000001, 8.4399999999999995, new Guid("44444444-4444-4444-4444-444444444444"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000100000046"), new DateTime(2026, 2, 19, 9, 38, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 19, 17, 57, 0, 0, DateTimeKind.Utc), null, null, 1637.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 2, 19, 9, 38, 0, 0, DateTimeKind.Utc), 0.34999999999999998, 7.9699999999999998, new Guid("44444444-4444-4444-4444-444444444444"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000100000047"), new DateTime(2026, 2, 18, 8, 2, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 18, 17, 0, 0, 0, DateTimeKind.Utc), null, null, 2219.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 2, 18, 8, 2, 0, 0, DateTimeKind.Utc), 1.3200000000000001, 7.6500000000000004, new Guid("44444444-4444-4444-4444-444444444444"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000100000048"), new DateTime(2026, 2, 17, 9, 8, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 17, 17, 42, 0, 0, DateTimeKind.Utc), null, null, 715.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 2, 17, 9, 8, 0, 0, DateTimeKind.Utc), 0.20999999999999999, 8.3599999999999994, new Guid("44444444-4444-4444-4444-444444444444"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000100000049"), new DateTime(2026, 2, 16, 9, 36, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 16, 17, 44, 0, 0, DateTimeKind.Utc), null, null, 2373.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 2, 16, 9, 36, 0, 0, DateTimeKind.Utc), 0.25, 7.8799999999999999, new Guid("44444444-4444-4444-4444-444444444444"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000100000050"), new DateTime(2026, 2, 15, 9, 8, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 15, 17, 50, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 2, 15, 9, 8, 0, 0, DateTimeKind.Utc), 1.0700000000000001, 7.6299999999999999, new Guid("44444444-4444-4444-4444-444444444444"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000100000053"), new DateTime(2026, 2, 12, 9, 20, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 12, 17, 16, 0, 0, DateTimeKind.Utc), null, null, 2269.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 2, 12, 9, 20, 0, 0, DateTimeKind.Utc), 0.01, 7.9199999999999999, new Guid("44444444-4444-4444-4444-444444444444"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000100000054"), new DateTime(2026, 2, 11, 9, 44, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 11, 19, 5, 0, 0, DateTimeKind.Utc), null, null, 1531.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 2, 11, 9, 44, 0, 0, DateTimeKind.Utc), 0.089999999999999997, 9.2599999999999998, new Guid("44444444-4444-4444-4444-444444444444"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000100000055"), new DateTime(2026, 2, 10, 8, 9, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 10, 17, 35, 0, 0, DateTimeKind.Utc), null, null, 1925.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 2, 10, 8, 9, 0, 0, DateTimeKind.Utc), 0.71999999999999997, 8.7100000000000009, new Guid("44444444-4444-4444-4444-444444444444"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000100000056"), new DateTime(2026, 2, 9, 10, 53, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 9, 19, 44, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 2, 9, 10, 53, 0, 0, DateTimeKind.Utc), 0.97999999999999998, 7.8700000000000001, new Guid("44444444-4444-4444-4444-444444444444"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000100000057"), new DateTime(2026, 2, 8, 9, 38, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 8, 18, 50, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 2, 8, 9, 38, 0, 0, DateTimeKind.Utc), 0.51000000000000001, 8.6899999999999995, new Guid("44444444-4444-4444-4444-444444444444"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000100000060"), new DateTime(2026, 2, 5, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 5, 19, 15, 0, 0, DateTimeKind.Utc), null, null, 1710.0, "Ahmed Wael", true, 0.0, 0.0, new DateTime(2026, 2, 5, 10, 0, 0, 0, DateTimeKind.Utc), 0.53000000000000003, 8.7200000000000006, new Guid("44444444-4444-4444-4444-444444444444"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000200000000"), new DateTime(2026, 4, 6, 10, 25, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 6, 19, 25, 0, 0, DateTimeKind.Utc), null, null, 2299.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 4, 6, 10, 25, 0, 0, DateTimeKind.Utc), 0.01, 8.9900000000000002, new Guid("55555555-5555-5555-5555-555555555555"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000200000001"), new DateTime(2026, 4, 5, 8, 28, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 5, 16, 55, 0, 0, DateTimeKind.Utc), null, null, 134.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 4, 5, 8, 28, 0, 0, DateTimeKind.Utc), 0.23999999999999999, 8.2100000000000009, new Guid("55555555-5555-5555-5555-555555555555"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000200000004"), new DateTime(2026, 4, 2, 8, 43, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 2, 15, 48, 0, 0, DateTimeKind.Utc), null, null, 2339.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 4, 2, 8, 43, 0, 0, DateTimeKind.Utc), 0.40000000000000002, 6.6799999999999997, new Guid("55555555-5555-5555-5555-555555555555"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000200000005"), new DateTime(2026, 4, 1, 10, 47, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 1, 19, 58, 0, 0, DateTimeKind.Utc), null, null, 766.0, "Mohamed Ali", false, 0.0, 0.0, new DateTime(2026, 4, 1, 10, 47, 0, 0, DateTimeKind.Utc), 1.24, 7.9400000000000004, new Guid("55555555-5555-5555-5555-555555555555"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000200000006"), new DateTime(2026, 3, 31, 8, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 31, 17, 5, 0, 0, DateTimeKind.Utc), null, null, 2374.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 3, 31, 8, 35, 0, 0, DateTimeKind.Utc), 1.1299999999999999, 7.3700000000000001, new Guid("55555555-5555-5555-5555-555555555555"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000200000007"), new DateTime(2026, 3, 30, 9, 6, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 30, 17, 9, 0, 0, DateTimeKind.Utc), null, null, 2192.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 3, 30, 9, 6, 0, 0, DateTimeKind.Utc), 0.34000000000000002, 7.71, new Guid("55555555-5555-5555-5555-555555555555"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000200000008"), new DateTime(2026, 3, 29, 10, 37, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 29, 19, 18, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 3, 29, 10, 37, 0, 0, DateTimeKind.Utc), 0.14999999999999999, 8.5299999999999994, new Guid("55555555-5555-5555-5555-555555555555"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000200000011"), new DateTime(2026, 3, 26, 8, 2, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 26, 16, 26, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 3, 26, 8, 2, 0, 0, DateTimeKind.Utc), 1.1799999999999999, 7.2199999999999998, new Guid("55555555-5555-5555-5555-555555555555"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000200000012"), new DateTime(2026, 3, 25, 9, 17, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 25, 16, 28, 0, 0, DateTimeKind.Utc), null, null, 1504.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 3, 25, 9, 17, 0, 0, DateTimeKind.Utc), 0.56000000000000005, 6.6200000000000001, new Guid("55555555-5555-5555-5555-555555555555"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000200000013"), new DateTime(2026, 3, 24, 8, 29, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 24, 15, 32, 0, 0, DateTimeKind.Utc), null, null, 2355.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 3, 24, 8, 29, 0, 0, DateTimeKind.Utc), 0.62, 6.4299999999999997, new Guid("55555555-5555-5555-5555-555555555555"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000200000014"), new DateTime(2026, 3, 23, 9, 7, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 23, 17, 28, 0, 0, DateTimeKind.Utc), null, null, 936.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 3, 23, 9, 7, 0, 0, DateTimeKind.Utc), 0.80000000000000004, 7.5499999999999998, new Guid("55555555-5555-5555-5555-555555555555"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000200000015"), new DateTime(2026, 3, 22, 9, 21, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 22, 18, 39, 0, 0, DateTimeKind.Utc), null, null, 2194.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 3, 22, 9, 21, 0, 0, DateTimeKind.Utc), 0.64000000000000001, 8.6600000000000001, new Guid("55555555-5555-5555-5555-555555555555"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000200000018"), new DateTime(2026, 3, 19, 10, 6, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 19, 17, 8, 0, 0, DateTimeKind.Utc), null, null, 1812.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 3, 19, 10, 6, 0, 0, DateTimeKind.Utc), 1.29, 5.7400000000000002, new Guid("55555555-5555-5555-5555-555555555555"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000200000019"), new DateTime(2026, 3, 18, 9, 8, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 18, 17, 10, 0, 0, DateTimeKind.Utc), null, null, 1688.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 3, 18, 9, 8, 0, 0, DateTimeKind.Utc), 1.3799999999999999, 6.6500000000000004, new Guid("55555555-5555-5555-5555-555555555555"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000200000021"), new DateTime(2026, 3, 16, 10, 27, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 16, 19, 16, 0, 0, DateTimeKind.Utc), null, null, 121.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 3, 16, 10, 27, 0, 0, DateTimeKind.Utc), 0.32000000000000001, 8.5, new Guid("55555555-5555-5555-5555-555555555555"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000200000022"), new DateTime(2026, 3, 15, 9, 20, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 15, 18, 13, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 3, 15, 9, 20, 0, 0, DateTimeKind.Utc), 0.95999999999999996, 7.9199999999999999, new Guid("55555555-5555-5555-5555-555555555555"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000200000025"), new DateTime(2026, 3, 12, 9, 34, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 12, 18, 41, 0, 0, DateTimeKind.Utc), null, null, 402.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 3, 12, 9, 34, 0, 0, DateTimeKind.Utc), 0.75, 8.3699999999999992, new Guid("55555555-5555-5555-5555-555555555555"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000200000027"), new DateTime(2026, 3, 10, 10, 13, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 10, 19, 34, 0, 0, DateTimeKind.Utc), null, null, 2115.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 3, 10, 10, 13, 0, 0, DateTimeKind.Utc), 0.17999999999999999, 9.1699999999999999, new Guid("55555555-5555-5555-5555-555555555555"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000200000028"), new DateTime(2026, 3, 9, 9, 11, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 9, 18, 3, 0, 0, DateTimeKind.Utc), null, null, 98.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 3, 9, 9, 11, 0, 0, DateTimeKind.Utc), 1.24, 7.6299999999999999, new Guid("55555555-5555-5555-5555-555555555555"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000200000032"), new DateTime(2026, 3, 5, 10, 32, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 5, 17, 46, 0, 0, DateTimeKind.Utc), null, null, 1012.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 3, 5, 10, 32, 0, 0, DateTimeKind.Utc), 0.0, 7.2300000000000004, new Guid("55555555-5555-5555-5555-555555555555"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000200000033"), new DateTime(2026, 3, 4, 10, 8, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 4, 19, 2, 0, 0, DateTimeKind.Utc), null, null, 2399.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 3, 4, 10, 8, 0, 0, DateTimeKind.Utc), 0.89000000000000001, 8.0099999999999998, new Guid("55555555-5555-5555-5555-555555555555"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000200000034"), new DateTime(2026, 3, 3, 10, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 3, 19, 4, 0, 0, DateTimeKind.Utc), null, null, 1157.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 3, 3, 10, 30, 0, 0, DateTimeKind.Utc), 0.93999999999999995, 7.6299999999999999, new Guid("55555555-5555-5555-5555-555555555555"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000200000035"), new DateTime(2026, 3, 2, 9, 1, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 18, 30, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 3, 2, 9, 1, 0, 0, DateTimeKind.Utc), 0.78000000000000003, 8.6999999999999993, new Guid("55555555-5555-5555-5555-555555555555"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000200000036"), new DateTime(2026, 3, 1, 9, 32, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 1, 17, 12, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 3, 1, 9, 32, 0, 0, DateTimeKind.Utc), 0.14999999999999999, 7.5199999999999996, new Guid("55555555-5555-5555-5555-555555555555"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000200000039"), new DateTime(2026, 2, 26, 9, 50, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 26, 17, 57, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 2, 26, 9, 50, 0, 0, DateTimeKind.Utc), 0.59999999999999998, 7.5199999999999996, new Guid("55555555-5555-5555-5555-555555555555"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000200000040"), new DateTime(2026, 2, 25, 8, 6, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 25, 15, 15, 0, 0, DateTimeKind.Utc), null, null, 1767.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 2, 25, 8, 6, 0, 0, DateTimeKind.Utc), 0.88, 6.2699999999999996, new Guid("55555555-5555-5555-5555-555555555555"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000200000041"), new DateTime(2026, 2, 24, 9, 20, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 24, 17, 15, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 2, 24, 9, 20, 0, 0, DateTimeKind.Utc), 0.34999999999999998, 7.5700000000000003, new Guid("55555555-5555-5555-5555-555555555555"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000200000042"), new DateTime(2026, 2, 23, 10, 59, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 23, 20, 20, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 2, 23, 10, 59, 0, 0, DateTimeKind.Utc), 0.10000000000000001, 9.25, new Guid("55555555-5555-5555-5555-555555555555"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000200000043"), new DateTime(2026, 2, 22, 9, 41, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 22, 18, 48, 0, 0, DateTimeKind.Utc), null, null, 1111.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 2, 22, 9, 41, 0, 0, DateTimeKind.Utc), 0.31, 8.8100000000000005, new Guid("55555555-5555-5555-5555-555555555555"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000200000046"), new DateTime(2026, 2, 19, 9, 18, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 19, 18, 12, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 2, 19, 9, 18, 0, 0, DateTimeKind.Utc), 1.45, 7.4500000000000002, new Guid("55555555-5555-5555-5555-555555555555"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000200000047"), new DateTime(2026, 2, 18, 8, 7, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 18, 15, 50, 0, 0, DateTimeKind.Utc), null, null, 469.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 2, 18, 8, 7, 0, 0, DateTimeKind.Utc), 1.4399999999999999, 6.2800000000000002, new Guid("55555555-5555-5555-5555-555555555555"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000200000048"), new DateTime(2026, 2, 17, 8, 45, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 17, 17, 52, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 2, 17, 8, 45, 0, 0, DateTimeKind.Utc), 0.23000000000000001, 8.8900000000000006, new Guid("55555555-5555-5555-5555-555555555555"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000200000049"), new DateTime(2026, 2, 16, 9, 2, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 16, 17, 58, 0, 0, DateTimeKind.Utc), null, null, 1497.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 2, 16, 9, 2, 0, 0, DateTimeKind.Utc), 0.95999999999999996, 7.9699999999999998, new Guid("55555555-5555-5555-5555-555555555555"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000200000050"), new DateTime(2026, 2, 15, 8, 9, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 15, 17, 16, 0, 0, DateTimeKind.Utc), null, null, 2183.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 2, 15, 8, 9, 0, 0, DateTimeKind.Utc), 1.3600000000000001, 7.7599999999999998, new Guid("55555555-5555-5555-5555-555555555555"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000200000053"), new DateTime(2026, 2, 12, 8, 22, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 12, 16, 32, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 2, 12, 8, 22, 0, 0, DateTimeKind.Utc), 0.81000000000000005, 7.3600000000000003, new Guid("55555555-5555-5555-5555-555555555555"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000200000054"), new DateTime(2026, 2, 11, 10, 2, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 11, 17, 45, 0, 0, DateTimeKind.Utc), null, null, 56.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 2, 11, 10, 2, 0, 0, DateTimeKind.Utc), 0.34999999999999998, 7.3700000000000001, new Guid("55555555-5555-5555-5555-555555555555"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000200000055"), new DateTime(2026, 2, 10, 8, 2, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 10, 17, 17, 0, 0, DateTimeKind.Utc), null, null, 1521.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 2, 10, 8, 2, 0, 0, DateTimeKind.Utc), 0.93000000000000005, 8.3200000000000003, new Guid("55555555-5555-5555-5555-555555555555"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000200000056"), new DateTime(2026, 2, 9, 10, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 9, 17, 45, 0, 0, DateTimeKind.Utc), null, null, 2107.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 2, 9, 10, 23, 0, 0, DateTimeKind.Utc), 0.77000000000000002, 6.5999999999999996, new Guid("55555555-5555-5555-5555-555555555555"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000200000057"), new DateTime(2026, 2, 8, 8, 38, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 8, 17, 19, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 2, 8, 8, 38, 0, 0, DateTimeKind.Utc), 1.23, 7.4500000000000002, new Guid("55555555-5555-5555-5555-555555555555"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000200000060"), new DateTime(2026, 2, 5, 9, 56, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 5, 17, 21, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Mohamed Ali", true, 0.0, 0.0, new DateTime(2026, 2, 5, 9, 56, 0, 0, DateTimeKind.Utc), 0.93000000000000005, 6.4900000000000002, new Guid("55555555-5555-5555-5555-555555555555"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000300000000"), new DateTime(2026, 4, 6, 8, 19, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 6, 17, 47, 0, 0, DateTimeKind.Utc), null, null, 1626.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 4, 6, 8, 19, 0, 0, DateTimeKind.Utc), 0.48999999999999999, 8.9800000000000004, new Guid("66666666-6666-6666-6666-666666666666"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000300000001"), new DateTime(2026, 4, 5, 9, 4, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 5, 16, 46, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 4, 5, 9, 4, 0, 0, DateTimeKind.Utc), 0.40000000000000002, 7.2999999999999998, new Guid("66666666-6666-6666-6666-666666666666"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000300000004"), new DateTime(2026, 4, 2, 10, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 2, 17, 46, 0, 0, DateTimeKind.Utc), null, null, 1775.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 4, 2, 10, 35, 0, 0, DateTimeKind.Utc), 1.1699999999999999, 6.0099999999999998, new Guid("66666666-6666-6666-6666-666666666666"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000300000005"), new DateTime(2026, 4, 1, 9, 21, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 1, 16, 40, 0, 0, DateTimeKind.Utc), null, null, 409.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 4, 1, 9, 21, 0, 0, DateTimeKind.Utc), 0.40000000000000002, 6.9199999999999999, new Guid("66666666-6666-6666-6666-666666666666"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000300000006"), new DateTime(2026, 3, 31, 10, 40, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 31, 18, 33, 0, 0, DateTimeKind.Utc), null, null, 700.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 3, 31, 10, 40, 0, 0, DateTimeKind.Utc), 0.68000000000000005, 7.2000000000000002, new Guid("66666666-6666-6666-6666-666666666666"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000300000007"), new DateTime(2026, 3, 30, 8, 59, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 30, 17, 48, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 3, 30, 8, 59, 0, 0, DateTimeKind.Utc), 0.40000000000000002, 8.4199999999999999, new Guid("66666666-6666-6666-6666-666666666666"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000300000008"), new DateTime(2026, 3, 29, 10, 36, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 29, 17, 54, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 3, 29, 10, 36, 0, 0, DateTimeKind.Utc), 1.0800000000000001, 6.2199999999999998, new Guid("66666666-6666-6666-6666-666666666666"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000300000011"), new DateTime(2026, 3, 26, 9, 6, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 26, 17, 36, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 3, 26, 9, 6, 0, 0, DateTimeKind.Utc), 1.1100000000000001, 7.3899999999999997, new Guid("66666666-6666-6666-6666-666666666666"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000300000012"), new DateTime(2026, 3, 25, 10, 11, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 25, 18, 7, 0, 0, DateTimeKind.Utc), null, null, 1047.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 3, 25, 10, 11, 0, 0, DateTimeKind.Utc), 0.059999999999999998, 7.8700000000000001, new Guid("66666666-6666-6666-6666-666666666666"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000300000013"), new DateTime(2026, 3, 24, 10, 28, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 24, 17, 46, 0, 0, DateTimeKind.Utc), null, null, 2069.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 3, 24, 10, 28, 0, 0, DateTimeKind.Utc), 1.3700000000000001, 5.9299999999999997, new Guid("66666666-6666-6666-6666-666666666666"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000300000014"), new DateTime(2026, 3, 23, 8, 33, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 23, 16, 3, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 3, 23, 8, 33, 0, 0, DateTimeKind.Utc), 0.52000000000000002, 6.9800000000000004, new Guid("66666666-6666-6666-6666-666666666666"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000300000015"), new DateTime(2026, 3, 22, 10, 16, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 22, 17, 20, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 3, 22, 10, 16, 0, 0, DateTimeKind.Utc), 0.94999999999999996, 6.1200000000000001, new Guid("66666666-6666-6666-6666-666666666666"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000300000018"), new DateTime(2026, 3, 19, 9, 50, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 19, 17, 47, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 3, 19, 9, 50, 0, 0, DateTimeKind.Utc), 0.98999999999999999, 6.96, new Guid("66666666-6666-6666-6666-666666666666"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000300000019"), new DateTime(2026, 3, 18, 10, 55, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 18, 20, 12, 0, 0, DateTimeKind.Utc), null, null, 996.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 3, 18, 10, 55, 0, 0, DateTimeKind.Utc), 1.1200000000000001, 8.1600000000000001, new Guid("66666666-6666-6666-6666-666666666666"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000300000021"), new DateTime(2026, 3, 16, 9, 3, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 16, 17, 45, 0, 0, DateTimeKind.Utc), null, null, 2025.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 3, 16, 9, 3, 0, 0, DateTimeKind.Utc), 0.87, 7.8300000000000001, new Guid("66666666-6666-6666-6666-666666666666"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000300000022"), new DateTime(2026, 3, 15, 10, 43, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 15, 17, 57, 0, 0, DateTimeKind.Utc), null, null, 2359.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 3, 15, 10, 43, 0, 0, DateTimeKind.Utc), 0.44, 6.79, new Guid("66666666-6666-6666-6666-666666666666"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000300000025"), new DateTime(2026, 3, 12, 10, 41, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 12, 17, 44, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 3, 12, 10, 41, 0, 0, DateTimeKind.Utc), 0.12, 6.9299999999999997, new Guid("66666666-6666-6666-6666-666666666666"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000300000026"), new DateTime(2026, 3, 11, 8, 54, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 11, 17, 21, 0, 0, DateTimeKind.Utc), null, null, 724.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 3, 11, 8, 54, 0, 0, DateTimeKind.Utc), 0.22, 8.2300000000000004, new Guid("66666666-6666-6666-6666-666666666666"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000300000027"), new DateTime(2026, 3, 10, 8, 57, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 10, 18, 24, 0, 0, DateTimeKind.Utc), null, null, 170.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 3, 10, 8, 57, 0, 0, DateTimeKind.Utc), 0.37, 9.0800000000000001, new Guid("66666666-6666-6666-6666-666666666666"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000300000028"), new DateTime(2026, 3, 9, 10, 1, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 9, 18, 32, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 3, 9, 10, 1, 0, 0, DateTimeKind.Utc), 1.05, 7.4699999999999998, new Guid("66666666-6666-6666-6666-666666666666"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000300000029"), new DateTime(2026, 3, 8, 9, 15, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 8, 17, 54, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 3, 8, 9, 15, 0, 0, DateTimeKind.Utc), 0.53000000000000003, 8.1199999999999992, new Guid("66666666-6666-6666-6666-666666666666"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000300000032"), new DateTime(2026, 3, 5, 8, 6, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 5, 16, 19, 0, 0, DateTimeKind.Utc), null, null, 1236.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 3, 5, 8, 6, 0, 0, DateTimeKind.Utc), 0.19, 8.0299999999999994, new Guid("66666666-6666-6666-6666-666666666666"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000300000033"), new DateTime(2026, 3, 4, 10, 24, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 4, 17, 53, 0, 0, DateTimeKind.Utc), null, null, 1936.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 3, 4, 10, 24, 0, 0, DateTimeKind.Utc), 1.3, 6.1799999999999997, new Guid("66666666-6666-6666-6666-666666666666"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000300000034"), new DateTime(2026, 3, 3, 10, 33, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 3, 17, 34, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 3, 3, 10, 33, 0, 0, DateTimeKind.Utc), 0.12, 6.9000000000000004, new Guid("66666666-6666-6666-6666-666666666666"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000300000035"), new DateTime(2026, 3, 2, 8, 59, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 17, 49, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 3, 2, 8, 59, 0, 0, DateTimeKind.Utc), 0.10000000000000001, 8.7300000000000004, new Guid("66666666-6666-6666-6666-666666666666"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000300000036"), new DateTime(2026, 3, 1, 8, 36, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 1, 17, 11, 0, 0, DateTimeKind.Utc), null, null, 712.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 3, 1, 8, 36, 0, 0, DateTimeKind.Utc), 1.03, 7.5499999999999998, new Guid("66666666-6666-6666-6666-666666666666"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000300000040"), new DateTime(2026, 2, 25, 10, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 25, 19, 11, 0, 0, DateTimeKind.Utc), null, null, 1919.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 2, 25, 10, 12, 0, 0, DateTimeKind.Utc), 0.64000000000000001, 8.3399999999999999, new Guid("66666666-6666-6666-6666-666666666666"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000300000043"), new DateTime(2026, 2, 22, 10, 31, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 22, 18, 57, 0, 0, DateTimeKind.Utc), null, null, 713.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 2, 22, 10, 31, 0, 0, DateTimeKind.Utc), 0.94999999999999996, 7.4800000000000004, new Guid("66666666-6666-6666-6666-666666666666"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000300000046"), new DateTime(2026, 2, 19, 8, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 19, 17, 8, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 2, 19, 8, 12, 0, 0, DateTimeKind.Utc), 0.089999999999999997, 8.8399999999999999, new Guid("66666666-6666-6666-6666-666666666666"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000300000047"), new DateTime(2026, 2, 18, 9, 8, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 18, 16, 47, 0, 0, DateTimeKind.Utc), null, null, 709.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 2, 18, 9, 8, 0, 0, DateTimeKind.Utc), 0.14000000000000001, 7.5099999999999998, new Guid("66666666-6666-6666-6666-666666666666"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000300000048"), new DateTime(2026, 2, 17, 9, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 17, 17, 37, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 2, 17, 9, 30, 0, 0, DateTimeKind.Utc), 0.40999999999999998, 7.71, new Guid("66666666-6666-6666-6666-666666666666"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000300000049"), new DateTime(2026, 2, 16, 8, 14, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 16, 15, 44, 0, 0, DateTimeKind.Utc), null, null, 1768.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 2, 16, 8, 14, 0, 0, DateTimeKind.Utc), 0.040000000000000001, 7.46, new Guid("66666666-6666-6666-6666-666666666666"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000300000050"), new DateTime(2026, 2, 15, 10, 31, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 15, 19, 38, 0, 0, DateTimeKind.Utc), null, null, 1632.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 2, 15, 10, 31, 0, 0, DateTimeKind.Utc), 0.34999999999999998, 8.7699999999999996, new Guid("66666666-6666-6666-6666-666666666666"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000300000053"), new DateTime(2026, 2, 12, 10, 43, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 12, 17, 43, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 2, 12, 10, 43, 0, 0, DateTimeKind.Utc), 0.68000000000000005, 6.3200000000000003, new Guid("66666666-6666-6666-6666-666666666666"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000300000054"), new DateTime(2026, 2, 11, 10, 17, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 11, 18, 47, 0, 0, DateTimeKind.Utc), null, null, 170.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 2, 11, 10, 17, 0, 0, DateTimeKind.Utc), 0.47999999999999998, 8.0199999999999996, new Guid("66666666-6666-6666-6666-666666666666"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000300000055"), new DateTime(2026, 2, 10, 8, 37, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 10, 16, 14, 0, 0, DateTimeKind.Utc), null, null, 1488.0, "Ahmed Fawzy", false, 0.0, 0.0, new DateTime(2026, 2, 10, 8, 37, 0, 0, DateTimeKind.Utc), 0.5, 7.1200000000000001, new Guid("66666666-6666-6666-6666-666666666666"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000300000057"), new DateTime(2026, 2, 8, 10, 59, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 8, 19, 29, 0, 0, DateTimeKind.Utc), null, null, 765.0, "Ahmed Fawzy", true, 0.0, 0.0, new DateTime(2026, 2, 8, 10, 59, 0, 0, DateTimeKind.Utc), 0.51000000000000001, 7.9900000000000002, new Guid("66666666-6666-6666-6666-666666666666"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000300000060"), new DateTime(2026, 2, 5, 8, 4, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 5, 17, 21, 0, 0, DateTimeKind.Utc), null, null, 1895.0, "Ahmed Fawzy", false, 0.0, 0.0, new DateTime(2026, 2, 5, 8, 4, 0, 0, DateTimeKind.Utc), 0.66000000000000003, 8.6199999999999992, new Guid("66666666-6666-6666-6666-666666666666"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000400000000"), new DateTime(2026, 4, 6, 8, 21, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 6, 17, 39, 0, 0, DateTimeKind.Utc), null, null, 388.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 4, 6, 8, 21, 0, 0, DateTimeKind.Utc), 1.3, 8.0, new Guid("77777777-7777-7777-7777-777777777777"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000400000001"), new DateTime(2026, 4, 5, 8, 7, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 5, 17, 13, 0, 0, DateTimeKind.Utc), null, null, 2318.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 4, 5, 8, 7, 0, 0, DateTimeKind.Utc), 0.76000000000000001, 8.3399999999999999, new Guid("77777777-7777-7777-7777-777777777777"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000400000004"), new DateTime(2026, 4, 2, 10, 58, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 2, 18, 52, 0, 0, DateTimeKind.Utc), null, null, 1155.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 4, 2, 10, 58, 0, 0, DateTimeKind.Utc), 0.59999999999999998, 7.2999999999999998, new Guid("77777777-7777-7777-7777-777777777777"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000400000005"), new DateTime(2026, 4, 1, 10, 45, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 1, 20, 6, 0, 0, DateTimeKind.Utc), null, null, 1838.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 4, 1, 10, 45, 0, 0, DateTimeKind.Utc), 1.1799999999999999, 8.1699999999999999, new Guid("77777777-7777-7777-7777-777777777777"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000400000006"), new DateTime(2026, 3, 31, 10, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 31, 17, 58, 0, 0, DateTimeKind.Utc), null, null, 1273.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 3, 31, 10, 23, 0, 0, DateTimeKind.Utc), 0.59999999999999998, 6.9800000000000004, new Guid("77777777-7777-7777-7777-777777777777"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000400000007"), new DateTime(2026, 3, 30, 10, 10, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 30, 18, 44, 0, 0, DateTimeKind.Utc), null, null, 1495.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 3, 30, 10, 10, 0, 0, DateTimeKind.Utc), 1.3999999999999999, 7.1699999999999999, new Guid("77777777-7777-7777-7777-777777777777"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000400000011"), new DateTime(2026, 3, 26, 9, 19, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 26, 16, 41, 0, 0, DateTimeKind.Utc), null, null, 1396.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 3, 26, 9, 19, 0, 0, DateTimeKind.Utc), 0.95999999999999996, 6.4100000000000001, new Guid("77777777-7777-7777-7777-777777777777"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000400000012"), new DateTime(2026, 3, 25, 8, 4, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 25, 15, 29, 0, 0, DateTimeKind.Utc), null, null, 1730.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 3, 25, 8, 4, 0, 0, DateTimeKind.Utc), 0.98999999999999999, 6.4299999999999997, new Guid("77777777-7777-7777-7777-777777777777"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000400000013"), new DateTime(2026, 3, 24, 10, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 24, 18, 1, 0, 0, DateTimeKind.Utc), null, null, 55.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 3, 24, 10, 23, 0, 0, DateTimeKind.Utc), 0.45000000000000001, 7.1799999999999997, new Guid("77777777-7777-7777-7777-777777777777"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000400000014"), new DateTime(2026, 3, 23, 8, 57, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 23, 16, 46, 0, 0, DateTimeKind.Utc), null, null, 1222.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 3, 23, 8, 57, 0, 0, DateTimeKind.Utc), 0.94999999999999996, 6.8700000000000001, new Guid("77777777-7777-7777-7777-777777777777"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000400000015"), new DateTime(2026, 3, 22, 10, 44, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 22, 19, 41, 0, 0, DateTimeKind.Utc), null, null, 2030.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 3, 22, 10, 44, 0, 0, DateTimeKind.Utc), 1.1699999999999999, 7.7800000000000002, new Guid("77777777-7777-7777-7777-777777777777"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000400000018"), new DateTime(2026, 3, 19, 8, 59, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 19, 16, 4, 0, 0, DateTimeKind.Utc), null, null, 1320.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 3, 19, 8, 59, 0, 0, DateTimeKind.Utc), 0.52000000000000002, 6.5599999999999996, new Guid("77777777-7777-7777-7777-777777777777"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000400000019"), new DateTime(2026, 3, 18, 9, 4, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 18, 16, 17, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 3, 18, 9, 4, 0, 0, DateTimeKind.Utc), 0.46000000000000002, 6.7599999999999998, new Guid("77777777-7777-7777-7777-777777777777"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000400000020"), new DateTime(2026, 3, 17, 9, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 17, 16, 57, 0, 0, DateTimeKind.Utc), null, null, 1319.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 3, 17, 9, 35, 0, 0, DateTimeKind.Utc), 0.55000000000000004, 6.8200000000000003, new Guid("77777777-7777-7777-7777-777777777777"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000400000021"), new DateTime(2026, 3, 16, 10, 11, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 16, 18, 40, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 3, 16, 10, 11, 0, 0, DateTimeKind.Utc), 0.17000000000000001, 8.3100000000000005, new Guid("77777777-7777-7777-7777-777777777777"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000400000022"), new DateTime(2026, 3, 15, 8, 6, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 15, 17, 33, 0, 0, DateTimeKind.Utc), null, null, 782.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 3, 15, 8, 6, 0, 0, DateTimeKind.Utc), 0.28000000000000003, 9.1699999999999999, new Guid("77777777-7777-7777-7777-777777777777"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000400000026"), new DateTime(2026, 3, 11, 10, 3, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 11, 19, 24, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 3, 11, 10, 3, 0, 0, DateTimeKind.Utc), 0.93999999999999995, 8.4100000000000001, new Guid("77777777-7777-7777-7777-777777777777"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000400000027"), new DateTime(2026, 3, 10, 8, 9, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 10, 16, 4, 0, 0, DateTimeKind.Utc), null, null, 998.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 3, 10, 8, 9, 0, 0, DateTimeKind.Utc), 1.1399999999999999, 6.7800000000000002, new Guid("77777777-7777-7777-7777-777777777777"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000400000028"), new DateTime(2026, 3, 9, 9, 47, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 9, 19, 16, 0, 0, DateTimeKind.Utc), null, null, 1343.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 3, 9, 9, 47, 0, 0, DateTimeKind.Utc), 0.059999999999999998, 9.4199999999999999, new Guid("77777777-7777-7777-7777-777777777777"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000400000029"), new DateTime(2026, 3, 8, 10, 46, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 8, 18, 24, 0, 0, DateTimeKind.Utc), null, null, 2234.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 3, 8, 10, 46, 0, 0, DateTimeKind.Utc), 1.0600000000000001, 6.5700000000000003, new Guid("77777777-7777-7777-7777-777777777777"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000400000032"), new DateTime(2026, 3, 5, 8, 21, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 5, 17, 30, 0, 0, DateTimeKind.Utc), null, null, 1181.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 3, 5, 8, 21, 0, 0, DateTimeKind.Utc), 1.45, 7.7000000000000002, new Guid("77777777-7777-7777-7777-777777777777"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000400000033"), new DateTime(2026, 3, 4, 9, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 4, 17, 33, 0, 0, DateTimeKind.Utc), null, null, 1404.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 3, 4, 9, 23, 0, 0, DateTimeKind.Utc), 0.97999999999999998, 7.1900000000000004, new Guid("77777777-7777-7777-7777-777777777777"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000400000034"), new DateTime(2026, 3, 3, 10, 16, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 3, 18, 46, 0, 0, DateTimeKind.Utc), null, null, 1353.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 3, 3, 10, 16, 0, 0, DateTimeKind.Utc), 1.26, 7.2400000000000002, new Guid("77777777-7777-7777-7777-777777777777"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000400000036"), new DateTime(2026, 3, 1, 9, 51, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 1, 17, 26, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 3, 1, 9, 51, 0, 0, DateTimeKind.Utc), 0.080000000000000002, 7.5, new Guid("77777777-7777-7777-7777-777777777777"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000400000039"), new DateTime(2026, 2, 26, 9, 14, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 26, 18, 35, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 2, 26, 9, 14, 0, 0, DateTimeKind.Utc), 0.58999999999999997, 8.7599999999999998, new Guid("77777777-7777-7777-7777-777777777777"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000400000040"), new DateTime(2026, 2, 25, 9, 10, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 25, 17, 1, 0, 0, DateTimeKind.Utc), null, null, 713.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 2, 25, 9, 10, 0, 0, DateTimeKind.Utc), 0.51000000000000001, 7.3399999999999999, new Guid("77777777-7777-7777-7777-777777777777"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000400000041"), new DateTime(2026, 2, 24, 9, 37, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 24, 18, 11, 0, 0, DateTimeKind.Utc), null, null, 1168.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 2, 24, 9, 37, 0, 0, DateTimeKind.Utc), 1.0600000000000001, 7.5099999999999998, new Guid("77777777-7777-7777-7777-777777777777"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000400000042"), new DateTime(2026, 2, 23, 10, 56, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 23, 18, 15, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 2, 23, 10, 56, 0, 0, DateTimeKind.Utc), 0.52000000000000002, 6.7999999999999998, new Guid("77777777-7777-7777-7777-777777777777"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000400000043"), new DateTime(2026, 2, 22, 9, 21, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 22, 17, 45, 0, 0, DateTimeKind.Utc), null, null, 2126.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 2, 22, 9, 21, 0, 0, DateTimeKind.Utc), 0.28000000000000003, 8.1199999999999992, new Guid("77777777-7777-7777-7777-777777777777"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000400000046"), new DateTime(2026, 2, 19, 8, 15, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 19, 17, 10, 0, 0, DateTimeKind.Utc), null, null, 146.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 2, 19, 8, 15, 0, 0, DateTimeKind.Utc), 0.41999999999999998, 8.5, new Guid("77777777-7777-7777-7777-777777777777"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000400000047"), new DateTime(2026, 2, 18, 8, 56, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 18, 17, 37, 0, 0, DateTimeKind.Utc), null, null, 259.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 2, 18, 8, 56, 0, 0, DateTimeKind.Utc), 0.67000000000000004, 8.0099999999999998, new Guid("77777777-7777-7777-7777-777777777777"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000400000048"), new DateTime(2026, 2, 17, 10, 51, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 17, 19, 22, 0, 0, DateTimeKind.Utc), null, null, 2361.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 2, 17, 10, 51, 0, 0, DateTimeKind.Utc), 0.19, 8.3300000000000001, new Guid("77777777-7777-7777-7777-777777777777"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000400000049"), new DateTime(2026, 2, 16, 10, 44, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 16, 18, 45, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 2, 16, 10, 44, 0, 0, DateTimeKind.Utc), 1.23, 6.79, new Guid("77777777-7777-7777-7777-777777777777"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000400000050"), new DateTime(2026, 2, 15, 8, 59, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 15, 16, 49, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 2, 15, 8, 59, 0, 0, DateTimeKind.Utc), 1.28, 6.5499999999999998, new Guid("77777777-7777-7777-7777-777777777777"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000400000054"), new DateTime(2026, 2, 11, 9, 36, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 11, 18, 19, 0, 0, DateTimeKind.Utc), null, null, 1545.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 2, 11, 9, 36, 0, 0, DateTimeKind.Utc), 1.3200000000000001, 7.4000000000000004, new Guid("77777777-7777-7777-7777-777777777777"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000400000055"), new DateTime(2026, 2, 10, 8, 6, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 10, 15, 17, 0, 0, DateTimeKind.Utc), null, null, 413.0, "Youssef Lashin", false, 0.0, 0.0, new DateTime(2026, 2, 10, 8, 6, 0, 0, DateTimeKind.Utc), 1.29, 5.8899999999999997, new Guid("77777777-7777-7777-7777-777777777777"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000400000060"), new DateTime(2026, 2, 5, 8, 7, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 5, 15, 32, 0, 0, DateTimeKind.Utc), null, null, 2243.0, "Youssef Lashin", true, 0.0, 0.0, new DateTime(2026, 2, 5, 8, 7, 0, 0, DateTimeKind.Utc), 0.040000000000000001, 7.3799999999999999, new Guid("77777777-7777-7777-7777-777777777777"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000500000000"), new DateTime(2026, 4, 6, 9, 5, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 6, 18, 15, 0, 0, DateTimeKind.Utc), null, null, 2055.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 4, 6, 9, 5, 0, 0, DateTimeKind.Utc), 1.21, 7.96, new Guid("88888888-8888-8888-8888-888888888888"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000500000001"), new DateTime(2026, 4, 5, 9, 4, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 5, 17, 1, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 4, 5, 9, 4, 0, 0, DateTimeKind.Utc), 0.63, 7.3200000000000003, new Guid("88888888-8888-8888-8888-888888888888"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000500000004"), new DateTime(2026, 4, 2, 8, 10, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 2, 15, 14, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 4, 2, 8, 10, 0, 0, DateTimeKind.Utc), 1.1599999999999999, 5.9100000000000001, new Guid("88888888-8888-8888-8888-888888888888"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000500000005"), new DateTime(2026, 4, 1, 9, 19, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 1, 18, 20, 0, 0, DateTimeKind.Utc), null, null, 2080.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 4, 1, 9, 19, 0, 0, DateTimeKind.Utc), 0.33000000000000002, 8.6899999999999995, new Guid("88888888-8888-8888-8888-888888888888"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000500000006"), new DateTime(2026, 3, 31, 8, 27, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 31, 16, 6, 0, 0, DateTimeKind.Utc), null, null, 2315.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 3, 31, 8, 27, 0, 0, DateTimeKind.Utc), 0.81000000000000005, 6.8399999999999999, new Guid("88888888-8888-8888-8888-888888888888"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000500000007"), new DateTime(2026, 3, 30, 10, 59, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 30, 19, 23, 0, 0, DateTimeKind.Utc), null, null, 262.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 3, 30, 10, 59, 0, 0, DateTimeKind.Utc), 1.25, 7.1500000000000004, new Guid("88888888-8888-8888-8888-888888888888"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000500000008"), new DateTime(2026, 3, 29, 10, 42, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 29, 19, 51, 0, 0, DateTimeKind.Utc), null, null, 873.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 3, 29, 10, 42, 0, 0, DateTimeKind.Utc), 0.88, 8.2699999999999996, new Guid("88888888-8888-8888-8888-888888888888"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000500000011"), new DateTime(2026, 3, 26, 9, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 26, 16, 28, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 3, 26, 9, 23, 0, 0, DateTimeKind.Utc), 0.90000000000000002, 6.1799999999999997, new Guid("88888888-8888-8888-8888-888888888888"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000500000012"), new DateTime(2026, 3, 25, 10, 59, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 25, 18, 26, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 3, 25, 10, 59, 0, 0, DateTimeKind.Utc), 0.41999999999999998, 7.0300000000000002, new Guid("88888888-8888-8888-8888-888888888888"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000500000013"), new DateTime(2026, 3, 24, 10, 43, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 24, 20, 1, 0, 0, DateTimeKind.Utc), null, null, 684.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 3, 24, 10, 43, 0, 0, DateTimeKind.Utc), 0.95999999999999996, 8.3399999999999999, new Guid("88888888-8888-8888-8888-888888888888"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000500000014"), new DateTime(2026, 3, 23, 10, 6, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 23, 17, 11, 0, 0, DateTimeKind.Utc), null, null, 2192.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 3, 23, 10, 6, 0, 0, DateTimeKind.Utc), 0.26000000000000001, 6.8200000000000003, new Guid("88888888-8888-8888-8888-888888888888"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000500000018"), new DateTime(2026, 3, 19, 8, 17, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 19, 16, 2, 0, 0, DateTimeKind.Utc), null, null, 1095.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 3, 19, 8, 17, 0, 0, DateTimeKind.Utc), 1.1399999999999999, 6.6100000000000003, new Guid("88888888-8888-8888-8888-888888888888"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000500000019"), new DateTime(2026, 3, 18, 10, 29, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 18, 18, 10, 0, 0, DateTimeKind.Utc), null, null, 116.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 3, 18, 10, 29, 0, 0, DateTimeKind.Utc), 0.51000000000000001, 7.1699999999999999, new Guid("88888888-8888-8888-8888-888888888888"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000500000020"), new DateTime(2026, 3, 17, 8, 58, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 17, 18, 26, 0, 0, DateTimeKind.Utc), null, null, 856.0, "Ahmed Elhennawy", false, 0.0, 0.0, new DateTime(2026, 3, 17, 8, 58, 0, 0, DateTimeKind.Utc), 0.95999999999999996, 8.5099999999999998, new Guid("88888888-8888-8888-8888-888888888888"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000500000021"), new DateTime(2026, 3, 16, 10, 55, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 16, 19, 53, 0, 0, DateTimeKind.Utc), null, null, 1423.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 3, 16, 10, 55, 0, 0, DateTimeKind.Utc), 0.5, 8.4700000000000006, new Guid("88888888-8888-8888-8888-888888888888"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000500000022"), new DateTime(2026, 3, 15, 8, 50, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 15, 17, 31, 0, 0, DateTimeKind.Utc), null, null, 2147.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 3, 15, 8, 50, 0, 0, DateTimeKind.Utc), 1.3899999999999999, 7.29, new Guid("88888888-8888-8888-8888-888888888888"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000500000025"), new DateTime(2026, 3, 12, 10, 38, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 12, 18, 34, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Elhennawy", false, 0.0, 0.0, new DateTime(2026, 3, 12, 10, 38, 0, 0, DateTimeKind.Utc), 1.0900000000000001, 6.8399999999999999, new Guid("88888888-8888-8888-8888-888888888888"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000500000026"), new DateTime(2026, 3, 11, 9, 17, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 11, 17, 55, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 3, 11, 9, 17, 0, 0, DateTimeKind.Utc), 1.3700000000000001, 7.2599999999999998, new Guid("88888888-8888-8888-8888-888888888888"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000500000027"), new DateTime(2026, 3, 10, 10, 17, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 10, 19, 17, 0, 0, DateTimeKind.Utc), null, null, 1616.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 3, 10, 10, 17, 0, 0, DateTimeKind.Utc), 1.0800000000000001, 7.9199999999999999, new Guid("88888888-8888-8888-8888-888888888888"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000500000028"), new DateTime(2026, 3, 9, 9, 2, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 9, 16, 38, 0, 0, DateTimeKind.Utc), null, null, 2355.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 3, 9, 9, 2, 0, 0, DateTimeKind.Utc), 1.3300000000000001, 6.2699999999999996, new Guid("88888888-8888-8888-8888-888888888888"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000500000029"), new DateTime(2026, 3, 8, 8, 40, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 8, 16, 24, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 3, 8, 8, 40, 0, 0, DateTimeKind.Utc), 0.54000000000000004, 7.1900000000000004, new Guid("88888888-8888-8888-8888-888888888888"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000500000032"), new DateTime(2026, 3, 5, 10, 27, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 5, 19, 34, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 3, 5, 10, 27, 0, 0, DateTimeKind.Utc), 1.1000000000000001, 8.0199999999999996, new Guid("88888888-8888-8888-8888-888888888888"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000500000033"), new DateTime(2026, 3, 4, 10, 32, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 4, 19, 43, 0, 0, DateTimeKind.Utc), null, null, 1843.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 3, 4, 10, 32, 0, 0, DateTimeKind.Utc), 0.13, 9.0500000000000007, new Guid("88888888-8888-8888-8888-888888888888"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000500000034"), new DateTime(2026, 3, 3, 9, 11, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 3, 18, 5, 0, 0, DateTimeKind.Utc), null, null, 463.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 3, 3, 9, 11, 0, 0, DateTimeKind.Utc), 0.56000000000000005, 8.3399999999999999, new Guid("88888888-8888-8888-8888-888888888888"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000500000035"), new DateTime(2026, 3, 2, 9, 47, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 19, 16, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 3, 2, 9, 47, 0, 0, DateTimeKind.Utc), 1.21, 8.2699999999999996, new Guid("88888888-8888-8888-8888-888888888888"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000500000039"), new DateTime(2026, 2, 26, 9, 5, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 26, 16, 11, 0, 0, DateTimeKind.Utc), null, null, 1401.0, "Ahmed Elhennawy", false, 0.0, 0.0, new DateTime(2026, 2, 26, 9, 5, 0, 0, DateTimeKind.Utc), 0.12, 6.9800000000000004, new Guid("88888888-8888-8888-8888-888888888888"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000500000040"), new DateTime(2026, 2, 25, 8, 26, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 25, 15, 56, 0, 0, DateTimeKind.Utc), null, null, 213.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 2, 25, 8, 26, 0, 0, DateTimeKind.Utc), 0.22, 7.2800000000000002, new Guid("88888888-8888-8888-8888-888888888888"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000500000041"), new DateTime(2026, 2, 24, 10, 57, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 24, 18, 59, 0, 0, DateTimeKind.Utc), null, null, 2078.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 2, 24, 10, 57, 0, 0, DateTimeKind.Utc), 0.51000000000000001, 7.5199999999999996, new Guid("88888888-8888-8888-8888-888888888888"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000500000043"), new DateTime(2026, 2, 22, 10, 9, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 22, 17, 50, 0, 0, DateTimeKind.Utc), null, null, 407.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 2, 22, 10, 9, 0, 0, DateTimeKind.Utc), 0.85999999999999999, 6.8200000000000003, new Guid("88888888-8888-8888-8888-888888888888"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000500000046"), new DateTime(2026, 2, 19, 8, 37, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 19, 17, 7, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 2, 19, 8, 37, 0, 0, DateTimeKind.Utc), 0.32000000000000001, 8.1799999999999997, new Guid("88888888-8888-8888-8888-888888888888"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000500000047"), new DateTime(2026, 2, 18, 10, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 18, 18, 56, 0, 0, DateTimeKind.Utc), null, null, 1438.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 2, 18, 10, 23, 0, 0, DateTimeKind.Utc), 0.050000000000000003, 8.5, new Guid("88888888-8888-8888-8888-888888888888"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000500000048"), new DateTime(2026, 2, 17, 9, 44, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 17, 18, 26, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 2, 17, 9, 44, 0, 0, DateTimeKind.Utc), 0.31, 8.3900000000000006, new Guid("88888888-8888-8888-8888-888888888888"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000500000049"), new DateTime(2026, 2, 16, 10, 45, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 16, 18, 29, 0, 0, DateTimeKind.Utc), null, null, 939.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 2, 16, 10, 45, 0, 0, DateTimeKind.Utc), 1.1299999999999999, 6.5999999999999996, new Guid("88888888-8888-8888-8888-888888888888"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000500000050"), new DateTime(2026, 2, 15, 9, 46, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 15, 17, 40, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 2, 15, 9, 46, 0, 0, DateTimeKind.Utc), 1.25, 6.6500000000000004, new Guid("88888888-8888-8888-8888-888888888888"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000500000053"), new DateTime(2026, 2, 12, 10, 48, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 12, 17, 59, 0, 0, DateTimeKind.Utc), null, null, 341.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 2, 12, 10, 48, 0, 0, DateTimeKind.Utc), 1.04, 6.1399999999999997, new Guid("88888888-8888-8888-8888-888888888888"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000500000054"), new DateTime(2026, 2, 11, 10, 4, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 11, 19, 1, 0, 0, DateTimeKind.Utc), null, null, 1246.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 2, 11, 10, 4, 0, 0, DateTimeKind.Utc), 0.55000000000000004, 8.4000000000000004, new Guid("88888888-8888-8888-8888-888888888888"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000500000055"), new DateTime(2026, 2, 10, 9, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 10, 17, 50, 0, 0, DateTimeKind.Utc), null, null, 960.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 2, 10, 9, 35, 0, 0, DateTimeKind.Utc), 0.33000000000000002, 7.9199999999999999, new Guid("88888888-8888-8888-8888-888888888888"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000500000057"), new DateTime(2026, 2, 8, 10, 34, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 8, 17, 49, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 2, 8, 10, 34, 0, 0, DateTimeKind.Utc), 0.40000000000000002, 6.8499999999999996, new Guid("88888888-8888-8888-8888-888888888888"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000500000060"), new DateTime(2026, 2, 5, 8, 56, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 5, 17, 10, 0, 0, DateTimeKind.Utc), null, null, 2336.0, "Ahmed Elhennawy", true, 0.0, 0.0, new DateTime(2026, 2, 5, 8, 56, 0, 0, DateTimeKind.Utc), 0.96999999999999997, 7.2599999999999998, new Guid("88888888-8888-8888-8888-888888888888"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000600000001"), new DateTime(2026, 4, 5, 10, 48, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 5, 19, 5, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 4, 5, 10, 48, 0, 0, DateTimeKind.Utc), 0.02, 8.2599999999999998, new Guid("99999999-9999-9999-9999-999999999999"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000600000004"), new DateTime(2026, 4, 2, 10, 46, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 2, 19, 46, 0, 0, DateTimeKind.Utc), null, null, 1277.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 4, 2, 10, 46, 0, 0, DateTimeKind.Utc), 0.34000000000000002, 8.6600000000000001, new Guid("99999999-9999-9999-9999-999999999999"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000600000006"), new DateTime(2026, 3, 31, 9, 28, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 31, 17, 23, 0, 0, DateTimeKind.Utc), null, null, 396.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 3, 31, 9, 28, 0, 0, DateTimeKind.Utc), 0.57999999999999996, 7.3399999999999999, new Guid("99999999-9999-9999-9999-999999999999"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000600000007"), new DateTime(2026, 3, 30, 8, 41, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 30, 17, 46, 0, 0, DateTimeKind.Utc), null, null, 847.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 3, 30, 8, 41, 0, 0, DateTimeKind.Utc), 0.56000000000000005, 8.5199999999999996, new Guid("99999999-9999-9999-9999-999999999999"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000600000008"), new DateTime(2026, 3, 29, 8, 13, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 29, 17, 34, 0, 0, DateTimeKind.Utc), null, null, 2055.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 3, 29, 8, 13, 0, 0, DateTimeKind.Utc), 1.23, 8.1199999999999992, new Guid("99999999-9999-9999-9999-999999999999"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000600000011"), new DateTime(2026, 3, 26, 9, 50, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 26, 18, 43, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 3, 26, 9, 50, 0, 0, DateTimeKind.Utc), 1.3999999999999999, 7.4800000000000004, new Guid("99999999-9999-9999-9999-999999999999"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000600000012"), new DateTime(2026, 3, 25, 9, 32, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 25, 17, 33, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 3, 25, 9, 32, 0, 0, DateTimeKind.Utc), 1.0800000000000001, 6.9400000000000004, new Guid("99999999-9999-9999-9999-999999999999"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000600000013"), new DateTime(2026, 3, 24, 10, 31, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 24, 19, 46, 0, 0, DateTimeKind.Utc), null, null, 1814.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 3, 24, 10, 31, 0, 0, DateTimeKind.Utc), 1.3700000000000001, 7.8799999999999999, new Guid("99999999-9999-9999-9999-999999999999"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000600000014"), new DateTime(2026, 3, 23, 9, 48, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 23, 17, 9, 0, 0, DateTimeKind.Utc), null, null, 718.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 3, 23, 9, 48, 0, 0, DateTimeKind.Utc), 0.040000000000000001, 7.3099999999999996, new Guid("99999999-9999-9999-9999-999999999999"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000600000018"), new DateTime(2026, 3, 19, 9, 14, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 19, 16, 38, 0, 0, DateTimeKind.Utc), null, null, 2055.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 3, 19, 9, 14, 0, 0, DateTimeKind.Utc), 1.5, 5.9000000000000004, new Guid("99999999-9999-9999-9999-999999999999"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000600000019"), new DateTime(2026, 3, 18, 10, 57, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 18, 18, 17, 0, 0, DateTimeKind.Utc), null, null, 365.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 3, 18, 10, 57, 0, 0, DateTimeKind.Utc), 0.01, 7.3200000000000003, new Guid("99999999-9999-9999-9999-999999999999"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000600000020"), new DateTime(2026, 3, 17, 10, 56, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 17, 19, 41, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 3, 17, 10, 56, 0, 0, DateTimeKind.Utc), 0.52000000000000002, 8.2300000000000004, new Guid("99999999-9999-9999-9999-999999999999"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000600000021"), new DateTime(2026, 3, 16, 9, 6, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 16, 17, 49, 0, 0, DateTimeKind.Utc), null, null, 1059.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 3, 16, 9, 6, 0, 0, DateTimeKind.Utc), 1.3700000000000001, 7.3499999999999996, new Guid("99999999-9999-9999-9999-999999999999"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000600000022"), new DateTime(2026, 3, 15, 9, 31, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 15, 18, 51, 0, 0, DateTimeKind.Utc), null, null, 480.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 3, 15, 9, 31, 0, 0, DateTimeKind.Utc), 0.089999999999999997, 9.2400000000000002, new Guid("99999999-9999-9999-9999-999999999999"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000600000025"), new DateTime(2026, 3, 12, 9, 59, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 12, 18, 32, 0, 0, DateTimeKind.Utc), null, null, 2067.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 3, 12, 9, 59, 0, 0, DateTimeKind.Utc), 1.24, 7.3099999999999996, new Guid("99999999-9999-9999-9999-999999999999"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000600000027"), new DateTime(2026, 3, 10, 9, 4, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 10, 16, 39, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 3, 10, 9, 4, 0, 0, DateTimeKind.Utc), 0.050000000000000003, 7.5300000000000002, new Guid("99999999-9999-9999-9999-999999999999"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000600000028"), new DateTime(2026, 3, 9, 10, 40, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 9, 18, 19, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 3, 9, 10, 40, 0, 0, DateTimeKind.Utc), 0.53000000000000003, 7.1200000000000001, new Guid("99999999-9999-9999-9999-999999999999"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000600000029"), new DateTime(2026, 3, 8, 8, 42, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 8, 16, 42, 0, 0, DateTimeKind.Utc), null, null, 2084.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 3, 8, 8, 42, 0, 0, DateTimeKind.Utc), 0.26000000000000001, 7.7400000000000002, new Guid("99999999-9999-9999-9999-999999999999"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000600000032"), new DateTime(2026, 3, 5, 9, 57, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 5, 18, 2, 0, 0, DateTimeKind.Utc), null, null, 2195.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 3, 5, 9, 57, 0, 0, DateTimeKind.Utc), 0.87, 7.21, new Guid("99999999-9999-9999-9999-999999999999"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000600000035"), new DateTime(2026, 3, 2, 10, 4, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 18, 14, 0, 0, DateTimeKind.Utc), null, null, 2013.0, "Farah Ashraf", false, 0.0, 0.0, new DateTime(2026, 3, 2, 10, 4, 0, 0, DateTimeKind.Utc), 0.39000000000000001, 7.7800000000000002, new Guid("99999999-9999-9999-9999-999999999999"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000600000036"), new DateTime(2026, 3, 1, 10, 18, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 1, 19, 29, 0, 0, DateTimeKind.Utc), null, null, 2389.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 3, 1, 10, 18, 0, 0, DateTimeKind.Utc), 0.87, 8.3100000000000005, new Guid("99999999-9999-9999-9999-999999999999"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000600000039"), new DateTime(2026, 2, 26, 8, 57, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 26, 16, 29, 0, 0, DateTimeKind.Utc), null, null, 1252.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 2, 26, 8, 57, 0, 0, DateTimeKind.Utc), 0.35999999999999999, 7.1699999999999999, new Guid("99999999-9999-9999-9999-999999999999"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000600000041"), new DateTime(2026, 2, 24, 8, 17, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 24, 15, 33, 0, 0, DateTimeKind.Utc), null, null, 950.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 2, 24, 8, 17, 0, 0, DateTimeKind.Utc), 0.17000000000000001, 7.0999999999999996, new Guid("99999999-9999-9999-9999-999999999999"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000600000042"), new DateTime(2026, 2, 23, 10, 59, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 23, 19, 8, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 2, 23, 10, 59, 0, 0, DateTimeKind.Utc), 0.28999999999999998, 7.8600000000000003, new Guid("99999999-9999-9999-9999-999999999999"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000600000043"), new DateTime(2026, 2, 22, 8, 58, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 22, 16, 56, 0, 0, DateTimeKind.Utc), null, null, 2242.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 2, 22, 8, 58, 0, 0, DateTimeKind.Utc), 1.1000000000000001, 6.8700000000000001, new Guid("99999999-9999-9999-9999-999999999999"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000600000046"), new DateTime(2026, 2, 19, 9, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 19, 18, 23, 0, 0, DateTimeKind.Utc), null, null, 1884.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 2, 19, 9, 30, 0, 0, DateTimeKind.Utc), 0.82999999999999996, 8.0500000000000007, new Guid("99999999-9999-9999-9999-999999999999"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000600000047"), new DateTime(2026, 2, 18, 8, 33, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 18, 15, 52, 0, 0, DateTimeKind.Utc), null, null, 921.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 2, 18, 8, 33, 0, 0, DateTimeKind.Utc), 1.21, 6.1100000000000003, new Guid("99999999-9999-9999-9999-999999999999"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000600000049"), new DateTime(2026, 2, 16, 9, 9, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 16, 18, 12, 0, 0, DateTimeKind.Utc), null, null, 132.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 2, 16, 9, 9, 0, 0, DateTimeKind.Utc), 0.82999999999999996, 8.2200000000000006, new Guid("99999999-9999-9999-9999-999999999999"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000600000050"), new DateTime(2026, 2, 15, 10, 28, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 15, 18, 6, 0, 0, DateTimeKind.Utc), null, null, 205.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 2, 15, 10, 28, 0, 0, DateTimeKind.Utc), 0.53000000000000003, 7.0999999999999996, new Guid("99999999-9999-9999-9999-999999999999"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000600000053"), new DateTime(2026, 2, 12, 10, 36, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 12, 19, 47, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 2, 12, 10, 36, 0, 0, DateTimeKind.Utc), 1.26, 7.9199999999999999, new Guid("99999999-9999-9999-9999-999999999999"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000600000054"), new DateTime(2026, 2, 11, 8, 21, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 11, 16, 58, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 2, 11, 8, 21, 0, 0, DateTimeKind.Utc), 0.52000000000000002, 8.0999999999999996, new Guid("99999999-9999-9999-9999-999999999999"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000600000055"), new DateTime(2026, 2, 10, 8, 6, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 10, 17, 25, 0, 0, DateTimeKind.Utc), null, null, 1471.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 2, 10, 8, 6, 0, 0, DateTimeKind.Utc), 0.40999999999999998, 8.9100000000000001, new Guid("99999999-9999-9999-9999-999999999999"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000600000057"), new DateTime(2026, 2, 8, 9, 15, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 8, 17, 55, 0, 0, DateTimeKind.Utc), null, null, 310.0, "Farah Ashraf", true, 0.0, 0.0, new DateTime(2026, 2, 8, 9, 15, 0, 0, DateTimeKind.Utc), 1.1200000000000001, 7.5499999999999998, new Guid("99999999-9999-9999-9999-999999999999"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000700000000"), new DateTime(2026, 4, 6, 8, 54, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 6, 15, 54, 0, 0, DateTimeKind.Utc), null, null, 281.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 4, 6, 8, 54, 0, 0, DateTimeKind.Utc), 0.28000000000000003, 6.7199999999999998, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000700000001"), new DateTime(2026, 4, 5, 9, 17, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 5, 17, 4, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 4, 5, 9, 17, 0, 0, DateTimeKind.Utc), 1.3799999999999999, 6.4000000000000004, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000700000004"), new DateTime(2026, 4, 2, 8, 54, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 2, 16, 21, 0, 0, DateTimeKind.Utc), null, null, 2303.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 4, 2, 8, 54, 0, 0, DateTimeKind.Utc), 0.070000000000000007, 7.3799999999999999, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000700000005"), new DateTime(2026, 4, 1, 9, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 1, 18, 46, 0, 0, DateTimeKind.Utc), null, null, 546.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 4, 1, 9, 23, 0, 0, DateTimeKind.Utc), 0.22, 9.1600000000000001, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000700000006"), new DateTime(2026, 3, 31, 8, 43, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 31, 16, 11, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 3, 31, 8, 43, 0, 0, DateTimeKind.Utc), 1.1799999999999999, 6.29, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000700000007"), new DateTime(2026, 3, 30, 9, 52, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 30, 17, 8, 0, 0, DateTimeKind.Utc), null, null, 2314.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 3, 30, 9, 52, 0, 0, DateTimeKind.Utc), 0.20000000000000001, 7.0700000000000003, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000700000008"), new DateTime(2026, 3, 29, 8, 42, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 29, 17, 6, 0, 0, DateTimeKind.Utc), null, null, 2311.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 3, 29, 8, 42, 0, 0, DateTimeKind.Utc), 0.40999999999999998, 7.9900000000000002, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000700000011"), new DateTime(2026, 3, 26, 10, 21, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 26, 17, 39, 0, 0, DateTimeKind.Utc), null, null, 1811.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 3, 26, 10, 21, 0, 0, DateTimeKind.Utc), 0.45000000000000001, 6.8499999999999996, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000700000012"), new DateTime(2026, 3, 25, 9, 43, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 25, 16, 47, 0, 0, DateTimeKind.Utc), null, null, 1397.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 3, 25, 9, 43, 0, 0, DateTimeKind.Utc), 0.94999999999999996, 6.1200000000000001, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000700000013"), new DateTime(2026, 3, 24, 9, 9, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 24, 17, 16, 0, 0, DateTimeKind.Utc), null, null, 211.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 3, 24, 9, 9, 0, 0, DateTimeKind.Utc), 1.48, 6.6399999999999997, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000700000014"), new DateTime(2026, 3, 23, 9, 57, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 23, 19, 16, 0, 0, DateTimeKind.Utc), null, null, 1927.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 3, 23, 9, 57, 0, 0, DateTimeKind.Utc), 0.11, 9.2100000000000009, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000700000015"), new DateTime(2026, 3, 22, 10, 22, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 22, 19, 43, 0, 0, DateTimeKind.Utc), null, null, 1020.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 3, 22, 10, 22, 0, 0, DateTimeKind.Utc), 1.0900000000000001, 8.2599999999999998, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000700000020"), new DateTime(2026, 3, 17, 9, 22, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 17, 17, 24, 0, 0, DateTimeKind.Utc), null, null, 537.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 3, 17, 9, 22, 0, 0, DateTimeKind.Utc), 1.1299999999999999, 6.9000000000000004, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000700000021"), new DateTime(2026, 3, 16, 10, 14, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 16, 17, 56, 0, 0, DateTimeKind.Utc), null, null, 1760.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 3, 16, 10, 14, 0, 0, DateTimeKind.Utc), 1.01, 6.6900000000000004, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000700000025"), new DateTime(2026, 3, 12, 8, 4, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 12, 16, 55, 0, 0, DateTimeKind.Utc), null, null, 1817.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 3, 12, 8, 4, 0, 0, DateTimeKind.Utc), 1.3999999999999999, 7.4500000000000002, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000700000026"), new DateTime(2026, 3, 11, 8, 14, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 11, 16, 59, 0, 0, DateTimeKind.Utc), null, null, 1128.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 3, 11, 8, 14, 0, 0, DateTimeKind.Utc), 1.22, 7.5300000000000002, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000700000027"), new DateTime(2026, 3, 10, 10, 10, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 10, 19, 28, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Shimaa Mohamed", false, 0.0, 0.0, new DateTime(2026, 3, 10, 10, 10, 0, 0, DateTimeKind.Utc), 0.97999999999999998, 8.3200000000000003, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000700000028"), new DateTime(2026, 3, 9, 9, 48, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 9, 19, 3, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 3, 9, 9, 48, 0, 0, DateTimeKind.Utc), 1.1399999999999999, 8.1099999999999994, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000700000029"), new DateTime(2026, 3, 8, 10, 36, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 8, 19, 8, 0, 0, DateTimeKind.Utc), null, null, 2079.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 3, 8, 10, 36, 0, 0, DateTimeKind.Utc), 0.46999999999999997, 8.0600000000000005, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000700000032"), new DateTime(2026, 3, 5, 10, 34, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 5, 18, 19, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 3, 5, 10, 34, 0, 0, DateTimeKind.Utc), 0.029999999999999999, 7.7199999999999998, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000700000033"), new DateTime(2026, 3, 4, 10, 7, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 4, 17, 42, 0, 0, DateTimeKind.Utc), null, null, 1195.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 3, 4, 10, 7, 0, 0, DateTimeKind.Utc), 0.050000000000000003, 7.5300000000000002, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000700000034"), new DateTime(2026, 3, 3, 10, 11, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 3, 18, 16, 0, 0, DateTimeKind.Utc), null, null, 610.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 3, 3, 10, 11, 0, 0, DateTimeKind.Utc), 0.01, 8.0700000000000003, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000700000035"), new DateTime(2026, 3, 2, 9, 20, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 16, 39, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 3, 2, 9, 20, 0, 0, DateTimeKind.Utc), 0.66000000000000003, 6.6600000000000001, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000700000036"), new DateTime(2026, 3, 1, 9, 44, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 1, 17, 43, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 3, 1, 9, 44, 0, 0, DateTimeKind.Utc), 0.95999999999999996, 7.0199999999999996, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000700000039"), new DateTime(2026, 2, 26, 10, 51, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 26, 19, 18, 0, 0, DateTimeKind.Utc), null, null, 813.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 2, 26, 10, 51, 0, 0, DateTimeKind.Utc), 0.10000000000000001, 8.3499999999999996, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000700000040"), new DateTime(2026, 2, 25, 10, 1, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 25, 18, 44, 0, 0, DateTimeKind.Utc), null, null, 1100.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 2, 25, 10, 1, 0, 0, DateTimeKind.Utc), 0.080000000000000002, 8.6400000000000006, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000700000041"), new DateTime(2026, 2, 24, 8, 36, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 24, 17, 54, 0, 0, DateTimeKind.Utc), null, null, 499.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 2, 24, 8, 36, 0, 0, DateTimeKind.Utc), 0.53000000000000003, 8.7699999999999996, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000700000043"), new DateTime(2026, 2, 22, 8, 55, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 22, 18, 2, 0, 0, DateTimeKind.Utc), null, null, 2388.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 2, 22, 8, 55, 0, 0, DateTimeKind.Utc), 0.34000000000000002, 8.7799999999999994, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000700000046"), new DateTime(2026, 2, 19, 8, 20, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 19, 17, 20, 0, 0, DateTimeKind.Utc), null, null, 2324.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 2, 19, 8, 20, 0, 0, DateTimeKind.Utc), 1.3100000000000001, 7.6900000000000004, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000700000047"), new DateTime(2026, 2, 18, 9, 32, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 18, 16, 40, 0, 0, DateTimeKind.Utc), null, null, 1221.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 2, 18, 9, 32, 0, 0, DateTimeKind.Utc), 0.62, 6.5099999999999998, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000700000048"), new DateTime(2026, 2, 17, 9, 57, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 17, 18, 43, 0, 0, DateTimeKind.Utc), null, null, 68.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 2, 17, 9, 57, 0, 0, DateTimeKind.Utc), 0.76000000000000001, 8.0099999999999998, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000700000049"), new DateTime(2026, 2, 16, 8, 54, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 16, 16, 4, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 2, 16, 8, 54, 0, 0, DateTimeKind.Utc), 0.46999999999999997, 6.7000000000000002, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000700000050"), new DateTime(2026, 2, 15, 9, 1, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 15, 16, 10, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 2, 15, 9, 1, 0, 0, DateTimeKind.Utc), 0.050000000000000003, 7.0999999999999996, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000700000053"), new DateTime(2026, 2, 12, 9, 4, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 12, 18, 30, 0, 0, DateTimeKind.Utc), null, null, 2319.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 2, 12, 9, 4, 0, 0, DateTimeKind.Utc), 1.3999999999999999, 8.0299999999999994, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000700000054"), new DateTime(2026, 2, 11, 10, 41, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 11, 19, 9, 0, 0, DateTimeKind.Utc), null, null, 475.0, "Shimaa Mohamed", false, 0.0, 0.0, new DateTime(2026, 2, 11, 10, 41, 0, 0, DateTimeKind.Utc), 0.93000000000000005, 7.54, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000700000056"), new DateTime(2026, 2, 9, 9, 51, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 9, 17, 39, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 2, 9, 9, 51, 0, 0, DateTimeKind.Utc), 1.21, 6.5899999999999999, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000700000057"), new DateTime(2026, 2, 8, 8, 51, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 8, 17, 48, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Shimaa Mohamed", true, 0.0, 0.0, new DateTime(2026, 2, 8, 8, 51, 0, 0, DateTimeKind.Utc), 0.90000000000000002, 8.0500000000000007, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000700000060"), new DateTime(2026, 2, 5, 10, 53, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 5, 18, 47, 0, 0, DateTimeKind.Utc), null, null, 371.0, "Shimaa Mohamed", false, 0.0, 0.0, new DateTime(2026, 2, 5, 10, 53, 0, 0, DateTimeKind.Utc), 1.1399999999999999, 6.7599999999999998, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000800000000"), new DateTime(2026, 4, 6, 10, 7, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 6, 18, 59, 0, 0, DateTimeKind.Utc), null, null, 1835.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 4, 6, 10, 7, 0, 0, DateTimeKind.Utc), 0.34000000000000002, 8.5299999999999994, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000800000001"), new DateTime(2026, 4, 5, 9, 6, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 5, 17, 40, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 4, 5, 9, 6, 0, 0, DateTimeKind.Utc), 0.029999999999999999, 8.5399999999999991, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000800000004"), new DateTime(2026, 4, 2, 8, 45, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 2, 17, 33, 0, 0, DateTimeKind.Utc), null, null, 2006.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 4, 2, 8, 45, 0, 0, DateTimeKind.Utc), 0.12, 8.6799999999999997, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000800000005"), new DateTime(2026, 4, 1, 8, 31, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 1, 16, 39, 0, 0, DateTimeKind.Utc), null, null, 2085.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 4, 1, 8, 31, 0, 0, DateTimeKind.Utc), 0.22, 7.9100000000000001, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000800000006"), new DateTime(2026, 3, 31, 10, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 31, 19, 19, 0, 0, DateTimeKind.Utc), null, null, 1463.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 3, 31, 10, 23, 0, 0, DateTimeKind.Utc), 1.3700000000000001, 7.5599999999999996, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000800000007"), new DateTime(2026, 3, 30, 9, 58, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 30, 19, 2, 0, 0, DateTimeKind.Utc), null, null, 2019.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 3, 30, 9, 58, 0, 0, DateTimeKind.Utc), 0.81999999999999995, 8.25, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000800000008"), new DateTime(2026, 3, 29, 8, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 29, 16, 8, 0, 0, DateTimeKind.Utc), null, null, 2072.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 3, 29, 8, 0, 0, 0, DateTimeKind.Utc), 1.27, 6.8600000000000003, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000800000011"), new DateTime(2026, 3, 26, 8, 19, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 26, 15, 37, 0, 0, DateTimeKind.Utc), null, null, 962.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 3, 26, 8, 19, 0, 0, DateTimeKind.Utc), 0.28999999999999998, 7.0099999999999998, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000800000013"), new DateTime(2026, 3, 24, 10, 25, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 24, 17, 55, 0, 0, DateTimeKind.Utc), null, null, 1175.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 3, 24, 10, 25, 0, 0, DateTimeKind.Utc), 0.02, 7.4800000000000004, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000800000014"), new DateTime(2026, 3, 23, 8, 45, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 23, 17, 30, 0, 0, DateTimeKind.Utc), null, null, 1453.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 3, 23, 8, 45, 0, 0, DateTimeKind.Utc), 0.26000000000000001, 8.4900000000000002, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000800000015"), new DateTime(2026, 3, 22, 10, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 22, 19, 12, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 3, 22, 10, 35, 0, 0, DateTimeKind.Utc), 1.49, 7.1299999999999999, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000800000018"), new DateTime(2026, 3, 19, 8, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 19, 17, 46, 0, 0, DateTimeKind.Utc), null, null, 633.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 3, 19, 8, 35, 0, 0, DateTimeKind.Utc), 0.11, 9.0700000000000003, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000800000019"), new DateTime(2026, 3, 18, 9, 19, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 18, 17, 7, 0, 0, DateTimeKind.Utc), null, null, 977.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 3, 18, 9, 19, 0, 0, DateTimeKind.Utc), 1.1599999999999999, 6.6399999999999997, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000800000020"), new DateTime(2026, 3, 17, 9, 55, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 17, 17, 2, 0, 0, DateTimeKind.Utc), null, null, 500.0, "Nour Safan", false, 0.0, 0.0, new DateTime(2026, 3, 17, 9, 55, 0, 0, DateTimeKind.Utc), 0.39000000000000001, 6.7300000000000004, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000800000021"), new DateTime(2026, 3, 16, 9, 1, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 16, 16, 1, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 3, 16, 9, 1, 0, 0, DateTimeKind.Utc), 1.23, 5.7699999999999996, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000800000022"), new DateTime(2026, 3, 15, 9, 1, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 15, 17, 39, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 3, 15, 9, 1, 0, 0, DateTimeKind.Utc), 1.3700000000000001, 7.2599999999999998, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000800000025"), new DateTime(2026, 3, 12, 8, 51, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 12, 16, 57, 0, 0, DateTimeKind.Utc), null, null, 1452.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 3, 12, 8, 51, 0, 0, DateTimeKind.Utc), 0.11, 7.9900000000000002, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000800000026"), new DateTime(2026, 3, 11, 10, 44, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 11, 18, 28, 0, 0, DateTimeKind.Utc), null, null, 1010.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 3, 11, 10, 44, 0, 0, DateTimeKind.Utc), 1.4299999999999999, 6.2999999999999998, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000800000027"), new DateTime(2026, 3, 10, 8, 53, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 10, 18, 16, 0, 0, DateTimeKind.Utc), null, null, 1919.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 3, 10, 8, 53, 0, 0, DateTimeKind.Utc), 0.12, 9.2599999999999998, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000800000028"), new DateTime(2026, 3, 9, 9, 4, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 9, 17, 46, 0, 0, DateTimeKind.Utc), null, null, 2071.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 3, 9, 9, 4, 0, 0, DateTimeKind.Utc), 0.13, 8.5700000000000003, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000800000029"), new DateTime(2026, 3, 8, 9, 59, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 8, 18, 6, 0, 0, DateTimeKind.Utc), null, null, 1868.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 3, 8, 9, 59, 0, 0, DateTimeKind.Utc), 0.40000000000000002, 7.7199999999999998, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000800000033"), new DateTime(2026, 3, 4, 9, 50, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 4, 19, 7, 0, 0, DateTimeKind.Utc), null, null, 818.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 3, 4, 9, 50, 0, 0, DateTimeKind.Utc), 0.93000000000000005, 8.3499999999999996, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000800000034"), new DateTime(2026, 3, 3, 10, 25, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 3, 18, 19, 0, 0, DateTimeKind.Utc), null, null, 1792.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 3, 3, 10, 25, 0, 0, DateTimeKind.Utc), 0.87, 7.0300000000000002, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000800000036"), new DateTime(2026, 3, 1, 10, 11, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 1, 19, 36, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 3, 1, 10, 11, 0, 0, DateTimeKind.Utc), 0.40000000000000002, 9.0199999999999996, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000800000039"), new DateTime(2026, 2, 26, 8, 14, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 26, 17, 41, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 2, 26, 8, 14, 0, 0, DateTimeKind.Utc), 0.93000000000000005, 8.5199999999999996, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000800000040"), new DateTime(2026, 2, 25, 10, 40, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 25, 18, 35, 0, 0, DateTimeKind.Utc), null, null, 1659.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 2, 25, 10, 40, 0, 0, DateTimeKind.Utc), 0.080000000000000002, 7.8399999999999999, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000800000041"), new DateTime(2026, 2, 24, 9, 33, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 24, 17, 13, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 2, 24, 9, 33, 0, 0, DateTimeKind.Utc), 1.0700000000000001, 6.5999999999999996, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000800000042"), new DateTime(2026, 2, 23, 10, 4, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 23, 18, 16, 0, 0, DateTimeKind.Utc), null, null, 54.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 2, 23, 10, 4, 0, 0, DateTimeKind.Utc), 0.78000000000000003, 7.4199999999999999, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000800000043"), new DateTime(2026, 2, 22, 10, 1, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 22, 18, 29, 0, 0, DateTimeKind.Utc), null, null, 1281.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 2, 22, 10, 1, 0, 0, DateTimeKind.Utc), 1.3, 7.1699999999999999, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000800000046"), new DateTime(2026, 2, 19, 8, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 19, 15, 34, 0, 0, DateTimeKind.Utc), null, null, 0.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 2, 19, 8, 23, 0, 0, DateTimeKind.Utc), 0.23000000000000001, 6.9500000000000002, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "WFH" },
                    { new Guid("a0000000-0000-0000-0000-000800000047"), new DateTime(2026, 2, 18, 8, 58, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 18, 17, 26, 0, 0, DateTimeKind.Utc), null, null, 1345.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 2, 18, 8, 58, 0, 0, DateTimeKind.Utc), 0.67000000000000004, 7.7999999999999998, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000800000049"), new DateTime(2026, 2, 16, 10, 42, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 16, 20, 4, 0, 0, DateTimeKind.Utc), null, null, 49.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 2, 16, 10, 42, 0, 0, DateTimeKind.Utc), 0.64000000000000001, 8.7300000000000004, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000800000053"), new DateTime(2026, 2, 12, 9, 31, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 12, 16, 40, 0, 0, DateTimeKind.Utc), null, null, 1798.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 2, 12, 9, 31, 0, 0, DateTimeKind.Utc), 0.29999999999999999, 6.8499999999999996, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000800000054"), new DateTime(2026, 2, 11, 9, 22, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 11, 18, 11, 0, 0, DateTimeKind.Utc), null, null, 171.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 2, 11, 9, 22, 0, 0, DateTimeKind.Utc), 0.17000000000000001, 8.6500000000000004, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000800000055"), new DateTime(2026, 2, 10, 10, 54, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 10, 20, 16, 0, 0, DateTimeKind.Utc), null, null, 906.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 2, 10, 10, 54, 0, 0, DateTimeKind.Utc), 1.03, 8.3399999999999999, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000800000056"), new DateTime(2026, 2, 9, 8, 38, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 9, 15, 55, 0, 0, DateTimeKind.Utc), null, null, 28.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 2, 9, 8, 38, 0, 0, DateTimeKind.Utc), 0.41999999999999998, 6.8600000000000003, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000800000057"), new DateTime(2026, 2, 8, 9, 51, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 8, 19, 19, 0, 0, DateTimeKind.Utc), null, null, 32.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 2, 8, 9, 51, 0, 0, DateTimeKind.Utc), 0.67000000000000004, 8.8000000000000007, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Office" },
                    { new Guid("a0000000-0000-0000-0000-000800000060"), new DateTime(2026, 2, 5, 10, 50, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 5, 19, 12, 0, 0, DateTimeKind.Utc), null, null, 1818.0, "Nour Safan", true, 0.0, 0.0, new DateTime(2026, 2, 5, 10, 50, 0, 0, DateTimeKind.Utc), 0.81999999999999995, 7.5499999999999998, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Office" }
                });

            migrationBuilder.InsertData(
                table: "TodoTasks",
                columns: new[] { "Id", "ActualEndTime", "ActualStartTime", "AttendanceRecordId", "Date", "Duration", "EndTime", "StartTime", "Status", "TaskDescription", "TaskDetails", "UserId" },
                values: new object[,]
                {
                    { new Guid("b0000000-0000-0000-0000-000100000000"), new TimeSpan(0, 11, 29, 0, 0), new TimeSpan(0, 9, 27, 0, 0), new Guid("a0000000-0000-0000-0000-000100000000"), new DateTime(2026, 4, 6, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 2, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100000001"), new TimeSpan(0, 13, 52, 0, 0), new TimeSpan(0, 12, 2, 0, 0), new Guid("a0000000-0000-0000-0000-000100000000"), new DateTime(2026, 4, 6, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 50, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100000002"), new TimeSpan(0, 15, 17, 0, 0), new TimeSpan(0, 14, 45, 0, 0), new Guid("a0000000-0000-0000-0000-000100000000"), new DateTime(2026, 4, 6, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 32, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100000003"), new TimeSpan(0, 16, 49, 0, 0), new TimeSpan(0, 15, 31, 0, 0), new Guid("a0000000-0000-0000-0000-000100000000"), new DateTime(2026, 4, 6, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 18, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100000004"), new TimeSpan(0, 17, 47, 0, 0), new TimeSpan(0, 17, 35, 0, 0), new Guid("a0000000-0000-0000-0000-000100000000"), new DateTime(2026, 4, 6, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 12, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100040000"), new TimeSpan(0, 14, 14, 0, 0), new TimeSpan(0, 11, 16, 0, 0), new Guid("a0000000-0000-0000-0000-000100000004"), new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 58, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100040001"), new TimeSpan(0, 17, 56, 0, 0), new TimeSpan(0, 15, 9, 0, 0), new Guid("a0000000-0000-0000-0000-000100000004"), new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 47, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100050000"), new TimeSpan(0, 11, 33, 0, 0), new TimeSpan(0, 8, 59, 0, 0), new Guid("a0000000-0000-0000-0000-000100000005"), new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 34, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100050001"), new TimeSpan(0, 13, 53, 0, 0), new TimeSpan(0, 11, 59, 0, 0), new Guid("a0000000-0000-0000-0000-000100000005"), new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 54, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100050002"), new TimeSpan(0, 17, 21, 0, 0), new TimeSpan(0, 14, 21, 0, 0), new Guid("a0000000-0000-0000-0000-000100000005"), new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 0, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100050003"), new TimeSpan(0, 17, 32, 0, 0), new TimeSpan(0, 17, 31, 0, 0), new Guid("a0000000-0000-0000-0000-000100000005"), new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 1, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100060000"), new TimeSpan(0, 11, 24, 0, 0), new TimeSpan(0, 9, 38, 0, 0), new Guid("a0000000-0000-0000-0000-000100000006"), new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 46, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100060001"), new TimeSpan(0, 14, 34, 0, 0), new TimeSpan(0, 12, 15, 0, 0), new Guid("a0000000-0000-0000-0000-000100000006"), new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 19, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100060002"), new TimeSpan(0, 16, 54, 0, 0), new TimeSpan(0, 15, 19, 0, 0), new Guid("a0000000-0000-0000-0000-000100000006"), new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 35, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100070000"), new TimeSpan(0, 12, 21, 0, 0), new TimeSpan(0, 9, 7, 0, 0), new Guid("a0000000-0000-0000-0000-000100000007"), new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 14, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100070001"), new TimeSpan(0, 14, 24, 0, 0), new TimeSpan(0, 12, 57, 0, 0), new Guid("a0000000-0000-0000-0000-000100000007"), new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 27, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100070002"), new TimeSpan(0, 16, 31, 0, 0), new TimeSpan(0, 15, 11, 0, 0), new Guid("a0000000-0000-0000-0000-000100000007"), new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 20, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100070003"), new TimeSpan(0, 17, 39, 0, 0), new TimeSpan(0, 16, 45, 0, 0), new Guid("a0000000-0000-0000-0000-000100000007"), new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 54, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100080000"), new TimeSpan(0, 12, 59, 0, 0), new TimeSpan(0, 9, 55, 0, 0), new Guid("a0000000-0000-0000-0000-000100000008"), new DateTime(2026, 3, 29, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 4, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100080001"), new TimeSpan(0, 17, 0, 0, 0), new TimeSpan(0, 13, 41, 0, 0), new Guid("a0000000-0000-0000-0000-000100000008"), new DateTime(2026, 3, 29, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 19, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100080002"), new TimeSpan(0, 17, 48, 0, 0), new TimeSpan(0, 17, 24, 0, 0), new Guid("a0000000-0000-0000-0000-000100000008"), new DateTime(2026, 3, 29, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 24, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100110000"), new TimeSpan(0, 12, 47, 0, 0), new TimeSpan(0, 11, 0, 0, 0), new Guid("a0000000-0000-0000-0000-000100000011"), new DateTime(2026, 3, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 47, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100110001"), new TimeSpan(0, 14, 30, 0, 0), new TimeSpan(0, 13, 46, 0, 0), new Guid("a0000000-0000-0000-0000-000100000011"), new DateTime(2026, 3, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 44, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100110002"), new TimeSpan(0, 17, 4, 0, 0), new TimeSpan(0, 14, 49, 0, 0), new Guid("a0000000-0000-0000-0000-000100000011"), new DateTime(2026, 3, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 15, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100110003"), new TimeSpan(0, 18, 19, 0, 0), new TimeSpan(0, 17, 39, 0, 0), new Guid("a0000000-0000-0000-0000-000100000011"), new DateTime(2026, 3, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 40, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100120000"), new TimeSpan(0, 13, 43, 0, 0), new TimeSpan(0, 10, 53, 0, 0), new Guid("a0000000-0000-0000-0000-000100000012"), new DateTime(2026, 3, 25, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 50, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100120001"), new TimeSpan(0, 14, 32, 0, 0), new TimeSpan(0, 13, 56, 0, 0), new Guid("a0000000-0000-0000-0000-000100000012"), new DateTime(2026, 3, 25, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 36, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100130000"), new TimeSpan(0, 12, 22, 0, 0), new TimeSpan(0, 9, 12, 0, 0), new Guid("a0000000-0000-0000-0000-000100000013"), new DateTime(2026, 3, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 10, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100130001"), new TimeSpan(0, 13, 53, 0, 0), new TimeSpan(0, 13, 7, 0, 0), new Guid("a0000000-0000-0000-0000-000100000013"), new DateTime(2026, 3, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 46, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100130002"), new TimeSpan(0, 16, 49, 0, 0), new TimeSpan(0, 14, 48, 0, 0), new Guid("a0000000-0000-0000-0000-000100000013"), new DateTime(2026, 3, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 1, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100140000"), new TimeSpan(0, 13, 5, 0, 0), new TimeSpan(0, 10, 18, 0, 0), new Guid("a0000000-0000-0000-0000-000100000014"), new DateTime(2026, 3, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 47, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100140001"), new TimeSpan(0, 16, 19, 0, 0), new TimeSpan(0, 13, 39, 0, 0), new Guid("a0000000-0000-0000-0000-000100000014"), new DateTime(2026, 3, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 40, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100140002"), new TimeSpan(0, 17, 21, 0, 0), new TimeSpan(0, 16, 59, 0, 0), new Guid("a0000000-0000-0000-0000-000100000014"), new DateTime(2026, 3, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 22, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100150000"), new TimeSpan(0, 11, 58, 0, 0), new TimeSpan(0, 9, 49, 0, 0), new Guid("a0000000-0000-0000-0000-000100000015"), new DateTime(2026, 3, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 9, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100150001"), new TimeSpan(0, 14, 27, 0, 0), new TimeSpan(0, 12, 10, 0, 0), new Guid("a0000000-0000-0000-0000-000100000015"), new DateTime(2026, 3, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 17, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100180000"), new TimeSpan(0, 13, 54, 0, 0), new TimeSpan(0, 10, 35, 0, 0), new Guid("a0000000-0000-0000-0000-000100000018"), new DateTime(2026, 3, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 19, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100180001"), new TimeSpan(0, 15, 18, 0, 0), new TimeSpan(0, 14, 36, 0, 0), new Guid("a0000000-0000-0000-0000-000100000018"), new DateTime(2026, 3, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 42, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100190000"), new TimeSpan(0, 10, 44, 0, 0), new TimeSpan(0, 9, 20, 0, 0), new Guid("a0000000-0000-0000-0000-000100000019"), new DateTime(2026, 3, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 24, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100190001"), new TimeSpan(0, 13, 58, 0, 0), new TimeSpan(0, 11, 18, 0, 0), new Guid("a0000000-0000-0000-0000-000100000019"), new DateTime(2026, 3, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 40, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100190002"), new TimeSpan(0, 15, 42, 0, 0), new TimeSpan(0, 14, 43, 0, 0), new Guid("a0000000-0000-0000-0000-000100000019"), new DateTime(2026, 3, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 59, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100190003"), new TimeSpan(0, 16, 51, 0, 0), new TimeSpan(0, 15, 56, 0, 0), new Guid("a0000000-0000-0000-0000-000100000019"), new DateTime(2026, 3, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 55, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100200000"), new TimeSpan(0, 8, 51, 0, 0), new TimeSpan(0, 8, 29, 0, 0), new Guid("a0000000-0000-0000-0000-000100000020"), new DateTime(2026, 3, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 22, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100200001"), new TimeSpan(0, 10, 10, 0, 0), new TimeSpan(0, 9, 34, 0, 0), new Guid("a0000000-0000-0000-0000-000100000020"), new DateTime(2026, 3, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 36, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100200002"), new TimeSpan(0, 12, 32, 0, 0), new TimeSpan(0, 10, 41, 0, 0), new Guid("a0000000-0000-0000-0000-000100000020"), new DateTime(2026, 3, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 51, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100200003"), new TimeSpan(0, 14, 18, 0, 0), new TimeSpan(0, 13, 4, 0, 0), new Guid("a0000000-0000-0000-0000-000100000020"), new DateTime(2026, 3, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 14, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100210000"), new TimeSpan(0, 13, 18, 0, 0), new TimeSpan(0, 11, 39, 0, 0), new Guid("a0000000-0000-0000-0000-000100000021"), new DateTime(2026, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 39, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100210001"), new TimeSpan(0, 15, 13, 0, 0), new TimeSpan(0, 13, 34, 0, 0), new Guid("a0000000-0000-0000-0000-000100000021"), new DateTime(2026, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 39, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100210002"), new TimeSpan(0, 18, 1, 0, 0), new TimeSpan(0, 15, 27, 0, 0), new Guid("a0000000-0000-0000-0000-000100000021"), new DateTime(2026, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 34, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100220000"), new TimeSpan(0, 12, 23, 0, 0), new TimeSpan(0, 11, 10, 0, 0), new Guid("a0000000-0000-0000-0000-000100000022"), new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 13, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100220001"), new TimeSpan(0, 14, 40, 0, 0), new TimeSpan(0, 12, 36, 0, 0), new Guid("a0000000-0000-0000-0000-000100000022"), new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 4, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100220002"), new TimeSpan(0, 15, 54, 0, 0), new TimeSpan(0, 14, 58, 0, 0), new Guid("a0000000-0000-0000-0000-000100000022"), new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 56, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100220003"), new TimeSpan(0, 17, 24, 0, 0), new TimeSpan(0, 16, 16, 0, 0), new Guid("a0000000-0000-0000-0000-000100000022"), new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 8, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100250000"), new TimeSpan(0, 11, 56, 0, 0), new TimeSpan(0, 9, 42, 0, 0), new Guid("a0000000-0000-0000-0000-000100000025"), new DateTime(2026, 3, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 14, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100260000"), new TimeSpan(0, 10, 52, 0, 0), new TimeSpan(0, 9, 16, 0, 0), new Guid("a0000000-0000-0000-0000-000100000026"), new DateTime(2026, 3, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 36, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100260001"), new TimeSpan(0, 13, 58, 0, 0), new TimeSpan(0, 11, 48, 0, 0), new Guid("a0000000-0000-0000-0000-000100000026"), new DateTime(2026, 3, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 10, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100260002"), new TimeSpan(0, 15, 48, 0, 0), new TimeSpan(0, 14, 55, 0, 0), new Guid("a0000000-0000-0000-0000-000100000026"), new DateTime(2026, 3, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 53, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100270000"), new TimeSpan(0, 11, 35, 0, 0), new TimeSpan(0, 9, 1, 0, 0), new Guid("a0000000-0000-0000-0000-000100000027"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 34, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100270001"), new TimeSpan(0, 14, 22, 0, 0), new TimeSpan(0, 12, 27, 0, 0), new Guid("a0000000-0000-0000-0000-000100000027"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 55, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100270002"), new TimeSpan(0, 16, 34, 0, 0), new TimeSpan(0, 14, 47, 0, 0), new Guid("a0000000-0000-0000-0000-000100000027"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 47, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100280000"), new TimeSpan(0, 9, 50, 0, 0), new TimeSpan(0, 8, 31, 0, 0), new Guid("a0000000-0000-0000-0000-000100000028"), new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 19, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100280001"), new TimeSpan(0, 12, 0, 0, 0), new TimeSpan(0, 10, 22, 0, 0), new Guid("a0000000-0000-0000-0000-000100000028"), new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 38, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100290000"), new TimeSpan(0, 11, 32, 0, 0), new TimeSpan(0, 11, 11, 0, 0), new Guid("a0000000-0000-0000-0000-000100000029"), new DateTime(2026, 3, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 21, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100290001"), new TimeSpan(0, 13, 45, 0, 0), new TimeSpan(0, 11, 44, 0, 0), new Guid("a0000000-0000-0000-0000-000100000029"), new DateTime(2026, 3, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 1, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100320000"), new TimeSpan(0, 10, 53, 0, 0), new TimeSpan(0, 9, 36, 0, 0), new Guid("a0000000-0000-0000-0000-000100000032"), new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 17, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100330000"), new TimeSpan(0, 13, 3, 0, 0), new TimeSpan(0, 11, 4, 0, 0), new Guid("a0000000-0000-0000-0000-000100000033"), new DateTime(2026, 3, 4, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 59, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100330001"), new TimeSpan(0, 14, 33, 0, 0), new TimeSpan(0, 13, 20, 0, 0), new Guid("a0000000-0000-0000-0000-000100000033"), new DateTime(2026, 3, 4, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 13, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100340000"), new TimeSpan(0, 12, 23, 0, 0), new TimeSpan(0, 10, 37, 0, 0), new Guid("a0000000-0000-0000-0000-000100000034"), new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 46, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100350000"), new TimeSpan(0, 12, 50, 0, 0), new TimeSpan(0, 10, 53, 0, 0), new Guid("a0000000-0000-0000-0000-000100000035"), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 57, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100350001"), new TimeSpan(0, 15, 10, 0, 0), new TimeSpan(0, 13, 44, 0, 0), new Guid("a0000000-0000-0000-0000-000100000035"), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 26, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100350002"), new TimeSpan(0, 17, 29, 0, 0), new TimeSpan(0, 15, 31, 0, 0), new Guid("a0000000-0000-0000-0000-000100000035"), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 58, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100350003"), new TimeSpan(0, 18, 8, 0, 0), new TimeSpan(0, 17, 46, 0, 0), new Guid("a0000000-0000-0000-0000-000100000035"), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 22, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100390000"), new TimeSpan(0, 13, 8, 0, 0), new TimeSpan(0, 10, 43, 0, 0), new Guid("a0000000-0000-0000-0000-000100000039"), new DateTime(2026, 2, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 25, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100390001"), new TimeSpan(0, 16, 53, 0, 0), new TimeSpan(0, 13, 54, 0, 0), new Guid("a0000000-0000-0000-0000-000100000039"), new DateTime(2026, 2, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 59, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100390002"), new TimeSpan(0, 18, 48, 0, 0), new TimeSpan(0, 17, 14, 0, 0), new Guid("a0000000-0000-0000-0000-000100000039"), new DateTime(2026, 2, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 34, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100400000"), new TimeSpan(0, 9, 59, 0, 0), new TimeSpan(0, 8, 39, 0, 0), new Guid("a0000000-0000-0000-0000-000100000040"), new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 20, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100400001"), new TimeSpan(0, 12, 7, 0, 0), new TimeSpan(0, 10, 4, 0, 0), new Guid("a0000000-0000-0000-0000-000100000040"), new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 3, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100410000"), new TimeSpan(0, 11, 6, 0, 0), new TimeSpan(0, 9, 33, 0, 0), new Guid("a0000000-0000-0000-0000-000100000041"), new DateTime(2026, 2, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 33, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100410001"), new TimeSpan(0, 13, 31, 0, 0), new TimeSpan(0, 11, 47, 0, 0), new Guid("a0000000-0000-0000-0000-000100000041"), new DateTime(2026, 2, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 44, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100410002"), new TimeSpan(0, 15, 43, 0, 0), new TimeSpan(0, 13, 59, 0, 0), new Guid("a0000000-0000-0000-0000-000100000041"), new DateTime(2026, 2, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 44, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100410003"), new TimeSpan(0, 16, 49, 0, 0), new TimeSpan(0, 16, 39, 0, 0), new Guid("a0000000-0000-0000-0000-000100000041"), new DateTime(2026, 2, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 10, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100420000"), new TimeSpan(0, 12, 8, 0, 0), new TimeSpan(0, 11, 14, 0, 0), new Guid("a0000000-0000-0000-0000-000100000042"), new DateTime(2026, 2, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 54, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100420001"), new TimeSpan(0, 15, 25, 0, 0), new TimeSpan(0, 12, 25, 0, 0), new Guid("a0000000-0000-0000-0000-000100000042"), new DateTime(2026, 2, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 0, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100430000"), new TimeSpan(0, 10, 50, 0, 0), new TimeSpan(0, 10, 14, 0, 0), new Guid("a0000000-0000-0000-0000-000100000043"), new DateTime(2026, 2, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 36, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100430001"), new TimeSpan(0, 12, 18, 0, 0), new TimeSpan(0, 11, 13, 0, 0), new Guid("a0000000-0000-0000-0000-000100000043"), new DateTime(2026, 2, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 5, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100460000"), new TimeSpan(0, 13, 30, 0, 0), new TimeSpan(0, 10, 17, 0, 0), new Guid("a0000000-0000-0000-0000-000100000046"), new DateTime(2026, 2, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 13, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100470000"), new TimeSpan(0, 11, 45, 0, 0), new TimeSpan(0, 8, 36, 0, 0), new Guid("a0000000-0000-0000-0000-000100000047"), new DateTime(2026, 2, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 9, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100470001"), new TimeSpan(0, 13, 16, 0, 0), new TimeSpan(0, 12, 17, 0, 0), new Guid("a0000000-0000-0000-0000-000100000047"), new DateTime(2026, 2, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 59, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100470002"), new TimeSpan(0, 14, 6, 0, 0), new TimeSpan(0, 13, 33, 0, 0), new Guid("a0000000-0000-0000-0000-000100000047"), new DateTime(2026, 2, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 33, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100470003"), new TimeSpan(0, 16, 10, 0, 0), new TimeSpan(0, 14, 47, 0, 0), new Guid("a0000000-0000-0000-0000-000100000047"), new DateTime(2026, 2, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 23, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100470004"), new TimeSpan(0, 17, 0, 0, 0), new TimeSpan(0, 16, 17, 0, 0), new Guid("a0000000-0000-0000-0000-000100000047"), new DateTime(2026, 2, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 43, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100480000"), new TimeSpan(0, 9, 59, 0, 0), new TimeSpan(0, 9, 30, 0, 0), new Guid("a0000000-0000-0000-0000-000100000048"), new DateTime(2026, 2, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 29, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100480001"), new TimeSpan(0, 11, 32, 0, 0), new TimeSpan(0, 10, 39, 0, 0), new Guid("a0000000-0000-0000-0000-000100000048"), new DateTime(2026, 2, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 53, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100480002"), new TimeSpan(0, 15, 9, 0, 0), new TimeSpan(0, 12, 4, 0, 0), new Guid("a0000000-0000-0000-0000-000100000048"), new DateTime(2026, 2, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 5, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100490000"), new TimeSpan(0, 11, 43, 0, 0), new TimeSpan(0, 9, 46, 0, 0), new Guid("a0000000-0000-0000-0000-000100000049"), new DateTime(2026, 2, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 57, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100490001"), new TimeSpan(0, 15, 34, 0, 0), new TimeSpan(0, 12, 23, 0, 0), new Guid("a0000000-0000-0000-0000-000100000049"), new DateTime(2026, 2, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 11, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100500000"), new TimeSpan(0, 10, 28, 0, 0), new TimeSpan(0, 9, 33, 0, 0), new Guid("a0000000-0000-0000-0000-000100000050"), new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 55, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100500001"), new TimeSpan(0, 11, 34, 0, 0), new TimeSpan(0, 11, 9, 0, 0), new Guid("a0000000-0000-0000-0000-000100000050"), new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 25, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100500002"), new TimeSpan(0, 14, 17, 0, 0), new TimeSpan(0, 11, 56, 0, 0), new Guid("a0000000-0000-0000-0000-000100000050"), new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 21, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100530000"), new TimeSpan(0, 10, 21, 0, 0), new TimeSpan(0, 9, 30, 0, 0), new Guid("a0000000-0000-0000-0000-000100000053"), new DateTime(2026, 2, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 51, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100530001"), new TimeSpan(0, 13, 59, 0, 0), new TimeSpan(0, 11, 15, 0, 0), new Guid("a0000000-0000-0000-0000-000100000053"), new DateTime(2026, 2, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 44, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100530002"), new TimeSpan(0, 16, 8, 0, 0), new TimeSpan(0, 14, 53, 0, 0), new Guid("a0000000-0000-0000-0000-000100000053"), new DateTime(2026, 2, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 15, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100530003"), new TimeSpan(0, 17, 16, 0, 0), new TimeSpan(0, 16, 52, 0, 0), new Guid("a0000000-0000-0000-0000-000100000053"), new DateTime(2026, 2, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 24, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100540000"), new TimeSpan(0, 11, 39, 0, 0), new TimeSpan(0, 10, 28, 0, 0), new Guid("a0000000-0000-0000-0000-000100000054"), new DateTime(2026, 2, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 11, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100540001"), new TimeSpan(0, 12, 48, 0, 0), new TimeSpan(0, 12, 19, 0, 0), new Guid("a0000000-0000-0000-0000-000100000054"), new DateTime(2026, 2, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 29, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100540002"), new TimeSpan(0, 14, 59, 0, 0), new TimeSpan(0, 13, 41, 0, 0), new Guid("a0000000-0000-0000-0000-000100000054"), new DateTime(2026, 2, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 18, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100540003"), new TimeSpan(0, 18, 43, 0, 0), new TimeSpan(0, 15, 58, 0, 0), new Guid("a0000000-0000-0000-0000-000100000054"), new DateTime(2026, 2, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 45, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100550000"), new TimeSpan(0, 11, 11, 0, 0), new TimeSpan(0, 8, 38, 0, 0), new Guid("a0000000-0000-0000-0000-000100000055"), new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 33, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100550001"), new TimeSpan(0, 12, 51, 0, 0), new TimeSpan(0, 11, 30, 0, 0), new Guid("a0000000-0000-0000-0000-000100000055"), new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 21, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100550002"), new TimeSpan(0, 13, 51, 0, 0), new TimeSpan(0, 13, 23, 0, 0), new Guid("a0000000-0000-0000-0000-000100000055"), new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 28, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100560000"), new TimeSpan(0, 13, 50, 0, 0), new TimeSpan(0, 11, 34, 0, 0), new Guid("a0000000-0000-0000-0000-000100000056"), new DateTime(2026, 2, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 16, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100560001"), new TimeSpan(0, 16, 5, 0, 0), new TimeSpan(0, 14, 44, 0, 0), new Guid("a0000000-0000-0000-0000-000100000056"), new DateTime(2026, 2, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 21, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100560002"), new TimeSpan(0, 18, 36, 0, 0), new TimeSpan(0, 16, 55, 0, 0), new Guid("a0000000-0000-0000-0000-000100000056"), new DateTime(2026, 2, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 41, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100560003"), new TimeSpan(0, 19, 44, 0, 0), new TimeSpan(0, 19, 6, 0, 0), new Guid("a0000000-0000-0000-0000-000100000056"), new DateTime(2026, 2, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 38, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100570000"), new TimeSpan(0, 11, 55, 0, 0), new TimeSpan(0, 10, 15, 0, 0), new Guid("a0000000-0000-0000-0000-000100000057"), new DateTime(2026, 2, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 40, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100570001"), new TimeSpan(0, 14, 19, 0, 0), new TimeSpan(0, 12, 53, 0, 0), new Guid("a0000000-0000-0000-0000-000100000057"), new DateTime(2026, 2, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 26, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100570002"), new TimeSpan(0, 17, 1, 0, 0), new TimeSpan(0, 15, 2, 0, 0), new Guid("a0000000-0000-0000-0000-000100000057"), new DateTime(2026, 2, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 59, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100570003"), new TimeSpan(0, 18, 50, 0, 0), new TimeSpan(0, 17, 17, 0, 0), new Guid("a0000000-0000-0000-0000-000100000057"), new DateTime(2026, 2, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 33, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100600000"), new TimeSpan(0, 11, 8, 0, 0), new TimeSpan(0, 10, 22, 0, 0), new Guid("a0000000-0000-0000-0000-000100000060"), new DateTime(2026, 2, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 46, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100600001"), new TimeSpan(0, 13, 22, 0, 0), new TimeSpan(0, 11, 33, 0, 0), new Guid("a0000000-0000-0000-0000-000100000060"), new DateTime(2026, 2, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 49, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100600002"), new TimeSpan(0, 17, 35, 0, 0), new TimeSpan(0, 14, 16, 0, 0), new Guid("a0000000-0000-0000-0000-000100000060"), new DateTime(2026, 2, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 19, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000100600003"), new TimeSpan(0, 19, 13, 0, 0), new TimeSpan(0, 17, 45, 0, 0), new Guid("a0000000-0000-0000-0000-000100000060"), new DateTime(2026, 2, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 28, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("b0000000-0000-0000-0000-000200000000"), new TimeSpan(0, 12, 15, 0, 0), new TimeSpan(0, 10, 57, 0, 0), new Guid("a0000000-0000-0000-0000-000200000000"), new DateTime(2026, 4, 6, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 18, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200000001"), new TimeSpan(0, 13, 20, 0, 0), new TimeSpan(0, 12, 36, 0, 0), new Guid("a0000000-0000-0000-0000-000200000000"), new DateTime(2026, 4, 6, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 44, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200000002"), new TimeSpan(0, 16, 33, 0, 0), new TimeSpan(0, 13, 38, 0, 0), new Guid("a0000000-0000-0000-0000-000200000000"), new DateTime(2026, 4, 6, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 55, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200010000"), new TimeSpan(0, 11, 37, 0, 0), new TimeSpan(0, 9, 11, 0, 0), new Guid("a0000000-0000-0000-0000-000200000001"), new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 26, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200010001"), new TimeSpan(0, 14, 30, 0, 0), new TimeSpan(0, 12, 25, 0, 0), new Guid("a0000000-0000-0000-0000-000200000001"), new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 5, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200010002"), new TimeSpan(0, 16, 27, 0, 0), new TimeSpan(0, 14, 59, 0, 0), new Guid("a0000000-0000-0000-0000-000200000001"), new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 28, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200040000"), new TimeSpan(0, 10, 55, 0, 0), new TimeSpan(0, 9, 23, 0, 0), new Guid("a0000000-0000-0000-0000-000200000004"), new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 32, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200040001"), new TimeSpan(0, 12, 37, 0, 0), new TimeSpan(0, 11, 39, 0, 0), new Guid("a0000000-0000-0000-0000-000200000004"), new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 58, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200040002"), new TimeSpan(0, 15, 48, 0, 0), new TimeSpan(0, 13, 33, 0, 0), new Guid("a0000000-0000-0000-0000-000200000004"), new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 15, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200050000"), new TimeSpan(0, 14, 13, 0, 0), new TimeSpan(0, 11, 18, 0, 0), new Guid("a0000000-0000-0000-0000-000200000005"), new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 55, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200050001"), new TimeSpan(0, 16, 56, 0, 0), new TimeSpan(0, 15, 8, 0, 0), new Guid("a0000000-0000-0000-0000-000200000005"), new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 48, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200050002"), new TimeSpan(0, 19, 22, 0, 0), new TimeSpan(0, 17, 44, 0, 0), new Guid("a0000000-0000-0000-0000-000200000005"), new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 38, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200050003"), new TimeSpan(0, 19, 58, 0, 0), new TimeSpan(0, 19, 46, 0, 0), new Guid("a0000000-0000-0000-0000-000200000005"), new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 12, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200060000"), new TimeSpan(0, 12, 29, 0, 0), new TimeSpan(0, 9, 12, 0, 0), new Guid("a0000000-0000-0000-0000-000200000006"), new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 17, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200060001"), new TimeSpan(0, 13, 54, 0, 0), new TimeSpan(0, 12, 39, 0, 0), new Guid("a0000000-0000-0000-0000-000200000006"), new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 15, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200060002"), new TimeSpan(0, 16, 47, 0, 0), new TimeSpan(0, 14, 17, 0, 0), new Guid("a0000000-0000-0000-0000-000200000006"), new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 30, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200070000"), new TimeSpan(0, 12, 3, 0, 0), new TimeSpan(0, 9, 29, 0, 0), new Guid("a0000000-0000-0000-0000-000200000007"), new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 34, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200070001"), new TimeSpan(0, 14, 34, 0, 0), new TimeSpan(0, 12, 24, 0, 0), new Guid("a0000000-0000-0000-0000-000200000007"), new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 10, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200070002"), new TimeSpan(0, 16, 0, 0, 0), new TimeSpan(0, 15, 33, 0, 0), new Guid("a0000000-0000-0000-0000-000200000007"), new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 27, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200080000"), new TimeSpan(0, 12, 35, 0, 0), new TimeSpan(0, 11, 2, 0, 0), new Guid("a0000000-0000-0000-0000-000200000008"), new DateTime(2026, 3, 29, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 33, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200080001"), new TimeSpan(0, 13, 29, 0, 0), new TimeSpan(0, 12, 59, 0, 0), new Guid("a0000000-0000-0000-0000-000200000008"), new DateTime(2026, 3, 29, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 30, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200080002"), new TimeSpan(0, 17, 8, 0, 0), new TimeSpan(0, 14, 15, 0, 0), new Guid("a0000000-0000-0000-0000-000200000008"), new DateTime(2026, 3, 29, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 53, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200080003"), new TimeSpan(0, 19, 18, 0, 0), new TimeSpan(0, 18, 7, 0, 0), new Guid("a0000000-0000-0000-0000-000200000008"), new DateTime(2026, 3, 29, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 11, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200110000"), new TimeSpan(0, 10, 20, 0, 0), new TimeSpan(0, 8, 14, 0, 0), new Guid("a0000000-0000-0000-0000-000200000011"), new DateTime(2026, 3, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 6, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200110001"), new TimeSpan(0, 13, 16, 0, 0), new TimeSpan(0, 10, 29, 0, 0), new Guid("a0000000-0000-0000-0000-000200000011"), new DateTime(2026, 3, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 47, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200110002"), new TimeSpan(0, 16, 26, 0, 0), new TimeSpan(0, 13, 26, 0, 0), new Guid("a0000000-0000-0000-0000-000200000011"), new DateTime(2026, 3, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 0, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200120000"), new TimeSpan(0, 11, 20, 0, 0), new TimeSpan(0, 9, 28, 0, 0), new Guid("a0000000-0000-0000-0000-000200000012"), new DateTime(2026, 3, 25, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 52, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200120001"), new TimeSpan(0, 13, 39, 0, 0), new TimeSpan(0, 11, 39, 0, 0), new Guid("a0000000-0000-0000-0000-000200000012"), new DateTime(2026, 3, 25, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 0, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200130000"), new TimeSpan(0, 11, 28, 0, 0), new TimeSpan(0, 8, 57, 0, 0), new Guid("a0000000-0000-0000-0000-000200000013"), new DateTime(2026, 3, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 31, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200130001"), new TimeSpan(0, 13, 20, 0, 0), new TimeSpan(0, 11, 58, 0, 0), new Guid("a0000000-0000-0000-0000-000200000013"), new DateTime(2026, 3, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 22, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200140000"), new TimeSpan(0, 12, 7, 0, 0), new TimeSpan(0, 9, 38, 0, 0), new Guid("a0000000-0000-0000-0000-000200000014"), new DateTime(2026, 3, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 29, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200140001"), new TimeSpan(0, 14, 21, 0, 0), new TimeSpan(0, 12, 39, 0, 0), new Guid("a0000000-0000-0000-0000-000200000014"), new DateTime(2026, 3, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 42, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200140002"), new TimeSpan(0, 16, 23, 0, 0), new TimeSpan(0, 14, 27, 0, 0), new Guid("a0000000-0000-0000-0000-000200000014"), new DateTime(2026, 3, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 56, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200140003"), new TimeSpan(0, 17, 28, 0, 0), new TimeSpan(0, 16, 44, 0, 0), new Guid("a0000000-0000-0000-0000-000200000014"), new DateTime(2026, 3, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 44, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200150000"), new TimeSpan(0, 11, 7, 0, 0), new TimeSpan(0, 9, 32, 0, 0), new Guid("a0000000-0000-0000-0000-000200000015"), new DateTime(2026, 3, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 35, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200150001"), new TimeSpan(0, 12, 13, 0, 0), new TimeSpan(0, 11, 12, 0, 0), new Guid("a0000000-0000-0000-0000-000200000015"), new DateTime(2026, 3, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 1, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200180000"), new TimeSpan(0, 11, 55, 0, 0), new TimeSpan(0, 10, 20, 0, 0), new Guid("a0000000-0000-0000-0000-000200000018"), new DateTime(2026, 3, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 35, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200180001"), new TimeSpan(0, 15, 45, 0, 0), new TimeSpan(0, 12, 40, 0, 0), new Guid("a0000000-0000-0000-0000-000200000018"), new DateTime(2026, 3, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 5, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200190000"), new TimeSpan(0, 10, 50, 0, 0), new TimeSpan(0, 9, 26, 0, 0), new Guid("a0000000-0000-0000-0000-000200000019"), new DateTime(2026, 3, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 24, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200190001"), new TimeSpan(0, 13, 12, 0, 0), new TimeSpan(0, 11, 8, 0, 0), new Guid("a0000000-0000-0000-0000-000200000019"), new DateTime(2026, 3, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 4, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200190002"), new TimeSpan(0, 14, 5, 0, 0), new TimeSpan(0, 13, 20, 0, 0), new Guid("a0000000-0000-0000-0000-000200000019"), new DateTime(2026, 3, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 45, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200190003"), new TimeSpan(0, 16, 20, 0, 0), new TimeSpan(0, 14, 47, 0, 0), new Guid("a0000000-0000-0000-0000-000200000019"), new DateTime(2026, 3, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 33, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200210000"), new TimeSpan(0, 11, 14, 0, 0), new TimeSpan(0, 10, 45, 0, 0), new Guid("a0000000-0000-0000-0000-000200000021"), new DateTime(2026, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 29, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200210001"), new TimeSpan(0, 15, 6, 0, 0), new TimeSpan(0, 11, 58, 0, 0), new Guid("a0000000-0000-0000-0000-000200000021"), new DateTime(2026, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 8, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200210002"), new TimeSpan(0, 18, 11, 0, 0), new TimeSpan(0, 15, 21, 0, 0), new Guid("a0000000-0000-0000-0000-000200000021"), new DateTime(2026, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 50, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200210003"), new TimeSpan(0, 19, 16, 0, 0), new TimeSpan(0, 19, 4, 0, 0), new Guid("a0000000-0000-0000-0000-000200000021"), new DateTime(2026, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 12, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200220000"), new TimeSpan(0, 12, 33, 0, 0), new TimeSpan(0, 9, 50, 0, 0), new Guid("a0000000-0000-0000-0000-000200000022"), new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 43, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200220001"), new TimeSpan(0, 14, 45, 0, 0), new TimeSpan(0, 12, 50, 0, 0), new Guid("a0000000-0000-0000-0000-000200000022"), new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 55, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200220002"), new TimeSpan(0, 18, 13, 0, 0), new TimeSpan(0, 15, 29, 0, 0), new Guid("a0000000-0000-0000-0000-000200000022"), new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 44, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200250000"), new TimeSpan(0, 11, 54, 0, 0), new TimeSpan(0, 10, 14, 0, 0), new Guid("a0000000-0000-0000-0000-000200000025"), new DateTime(2026, 3, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 40, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200250001"), new TimeSpan(0, 12, 58, 0, 0), new TimeSpan(0, 12, 29, 0, 0), new Guid("a0000000-0000-0000-0000-000200000025"), new DateTime(2026, 3, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 29, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200250002"), new TimeSpan(0, 14, 17, 0, 0), new TimeSpan(0, 13, 16, 0, 0), new Guid("a0000000-0000-0000-0000-000200000025"), new DateTime(2026, 3, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 1, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200270000"), new TimeSpan(0, 13, 52, 0, 0), new TimeSpan(0, 10, 45, 0, 0), new Guid("a0000000-0000-0000-0000-000200000027"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 7, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200270001"), new TimeSpan(0, 14, 22, 0, 0), new TimeSpan(0, 14, 2, 0, 0), new Guid("a0000000-0000-0000-0000-000200000027"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 20, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200280000"), new TimeSpan(0, 11, 25, 0, 0), new TimeSpan(0, 9, 53, 0, 0), new Guid("a0000000-0000-0000-0000-000200000028"), new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 32, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200280001"), new TimeSpan(0, 12, 43, 0, 0), new TimeSpan(0, 11, 52, 0, 0), new Guid("a0000000-0000-0000-0000-000200000028"), new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 51, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200320000"), new TimeSpan(0, 12, 1, 0, 0), new TimeSpan(0, 10, 45, 0, 0), new Guid("a0000000-0000-0000-0000-000200000032"), new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 16, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200320001"), new TimeSpan(0, 13, 31, 0, 0), new TimeSpan(0, 12, 44, 0, 0), new Guid("a0000000-0000-0000-0000-000200000032"), new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 47, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200320002"), new TimeSpan(0, 14, 25, 0, 0), new TimeSpan(0, 13, 43, 0, 0), new Guid("a0000000-0000-0000-0000-000200000032"), new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 42, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200320003"), new TimeSpan(0, 15, 29, 0, 0), new TimeSpan(0, 14, 36, 0, 0), new Guid("a0000000-0000-0000-0000-000200000032"), new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 53, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200320004"), new TimeSpan(0, 17, 46, 0, 0), new TimeSpan(0, 15, 43, 0, 0), new Guid("a0000000-0000-0000-0000-000200000032"), new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 3, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200330000"), new TimeSpan(0, 12, 36, 0, 0), new TimeSpan(0, 10, 42, 0, 0), new Guid("a0000000-0000-0000-0000-000200000033"), new DateTime(2026, 3, 4, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 54, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200330001"), new TimeSpan(0, 13, 35, 0, 0), new TimeSpan(0, 12, 53, 0, 0), new Guid("a0000000-0000-0000-0000-000200000033"), new DateTime(2026, 3, 4, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 42, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200330002"), new TimeSpan(0, 14, 58, 0, 0), new TimeSpan(0, 14, 11, 0, 0), new Guid("a0000000-0000-0000-0000-000200000033"), new DateTime(2026, 3, 4, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 47, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200330003"), new TimeSpan(0, 18, 25, 0, 0), new TimeSpan(0, 15, 55, 0, 0), new Guid("a0000000-0000-0000-0000-000200000033"), new DateTime(2026, 3, 4, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 30, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200330004"), new TimeSpan(0, 19, 2, 0, 0), new TimeSpan(0, 18, 50, 0, 0), new Guid("a0000000-0000-0000-0000-000200000033"), new DateTime(2026, 3, 4, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 12, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200340000"), new TimeSpan(0, 11, 25, 0, 0), new TimeSpan(0, 10, 43, 0, 0), new Guid("a0000000-0000-0000-0000-000200000034"), new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 42, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200340001"), new TimeSpan(0, 12, 28, 0, 0), new TimeSpan(0, 11, 42, 0, 0), new Guid("a0000000-0000-0000-0000-000200000034"), new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 46, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200340002"), new TimeSpan(0, 16, 18, 0, 0), new TimeSpan(0, 13, 13, 0, 0), new Guid("a0000000-0000-0000-0000-000200000034"), new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 5, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200340003"), new TimeSpan(0, 18, 59, 0, 0), new TimeSpan(0, 16, 44, 0, 0), new Guid("a0000000-0000-0000-0000-000200000034"), new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 15, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200350000"), new TimeSpan(0, 11, 39, 0, 0), new TimeSpan(0, 9, 13, 0, 0), new Guid("a0000000-0000-0000-0000-000200000035"), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 26, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200350001"), new TimeSpan(0, 13, 47, 0, 0), new TimeSpan(0, 11, 51, 0, 0), new Guid("a0000000-0000-0000-0000-000200000035"), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 56, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200350002"), new TimeSpan(0, 16, 44, 0, 0), new TimeSpan(0, 14, 14, 0, 0), new Guid("a0000000-0000-0000-0000-000200000035"), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 30, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200350003"), new TimeSpan(0, 17, 43, 0, 0), new TimeSpan(0, 17, 16, 0, 0), new Guid("a0000000-0000-0000-0000-000200000035"), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 27, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200350004"), new TimeSpan(0, 18, 30, 0, 0), new TimeSpan(0, 18, 23, 0, 0), new Guid("a0000000-0000-0000-0000-000200000035"), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 7, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200360000"), new TimeSpan(0, 12, 20, 0, 0), new TimeSpan(0, 10, 12, 0, 0), new Guid("a0000000-0000-0000-0000-000200000036"), new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 8, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200360001"), new TimeSpan(0, 15, 26, 0, 0), new TimeSpan(0, 12, 51, 0, 0), new Guid("a0000000-0000-0000-0000-000200000036"), new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 35, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200360002"), new TimeSpan(0, 16, 47, 0, 0), new TimeSpan(0, 15, 57, 0, 0), new Guid("a0000000-0000-0000-0000-000200000036"), new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 50, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200390000"), new TimeSpan(0, 13, 34, 0, 0), new TimeSpan(0, 10, 27, 0, 0), new Guid("a0000000-0000-0000-0000-000200000039"), new DateTime(2026, 2, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 7, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200390001"), new TimeSpan(0, 17, 3, 0, 0), new TimeSpan(0, 14, 24, 0, 0), new Guid("a0000000-0000-0000-0000-000200000039"), new DateTime(2026, 2, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 39, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200400000"), new TimeSpan(0, 10, 45, 0, 0), new TimeSpan(0, 8, 20, 0, 0), new Guid("a0000000-0000-0000-0000-000200000040"), new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 25, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200410000"), new TimeSpan(0, 9, 59, 0, 0), new TimeSpan(0, 9, 33, 0, 0), new Guid("a0000000-0000-0000-0000-000200000041"), new DateTime(2026, 2, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 26, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200420000"), new TimeSpan(0, 12, 2, 0, 0), new TimeSpan(0, 11, 34, 0, 0), new Guid("a0000000-0000-0000-0000-000200000042"), new DateTime(2026, 2, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 28, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200420001"), new TimeSpan(0, 14, 16, 0, 0), new TimeSpan(0, 12, 56, 0, 0), new Guid("a0000000-0000-0000-0000-000200000042"), new DateTime(2026, 2, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 20, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200420002"), new TimeSpan(0, 15, 50, 0, 0), new TimeSpan(0, 14, 58, 0, 0), new Guid("a0000000-0000-0000-0000-000200000042"), new DateTime(2026, 2, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 52, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200430000"), new TimeSpan(0, 13, 24, 0, 0), new TimeSpan(0, 10, 16, 0, 0), new Guid("a0000000-0000-0000-0000-000200000043"), new DateTime(2026, 2, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 8, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200430001"), new TimeSpan(0, 16, 5, 0, 0), new TimeSpan(0, 13, 45, 0, 0), new Guid("a0000000-0000-0000-0000-000200000043"), new DateTime(2026, 2, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 20, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200430002"), new TimeSpan(0, 18, 45, 0, 0), new TimeSpan(0, 16, 20, 0, 0), new Guid("a0000000-0000-0000-0000-000200000043"), new DateTime(2026, 2, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 25, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200460000"), new TimeSpan(0, 10, 32, 0, 0), new TimeSpan(0, 9, 44, 0, 0), new Guid("a0000000-0000-0000-0000-000200000046"), new DateTime(2026, 2, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 48, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200460001"), new TimeSpan(0, 12, 6, 0, 0), new TimeSpan(0, 11, 19, 0, 0), new Guid("a0000000-0000-0000-0000-000200000046"), new DateTime(2026, 2, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 47, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200460002"), new TimeSpan(0, 15, 13, 0, 0), new TimeSpan(0, 12, 39, 0, 0), new Guid("a0000000-0000-0000-0000-000200000046"), new DateTime(2026, 2, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 34, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200470000"), new TimeSpan(0, 10, 56, 0, 0), new TimeSpan(0, 8, 44, 0, 0), new Guid("a0000000-0000-0000-0000-000200000047"), new DateTime(2026, 2, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 12, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200470001"), new TimeSpan(0, 12, 2, 0, 0), new TimeSpan(0, 11, 7, 0, 0), new Guid("a0000000-0000-0000-0000-000200000047"), new DateTime(2026, 2, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 55, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200480000"), new TimeSpan(0, 9, 48, 0, 0), new TimeSpan(0, 9, 7, 0, 0), new Guid("a0000000-0000-0000-0000-000200000048"), new DateTime(2026, 2, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 41, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200480001"), new TimeSpan(0, 13, 17, 0, 0), new TimeSpan(0, 10, 35, 0, 0), new Guid("a0000000-0000-0000-0000-000200000048"), new DateTime(2026, 2, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 42, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200480002"), new TimeSpan(0, 14, 46, 0, 0), new TimeSpan(0, 13, 56, 0, 0), new Guid("a0000000-0000-0000-0000-000200000048"), new DateTime(2026, 2, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 50, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200490000"), new TimeSpan(0, 10, 39, 0, 0), new TimeSpan(0, 9, 24, 0, 0), new Guid("a0000000-0000-0000-0000-000200000049"), new DateTime(2026, 2, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 15, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200500000"), new TimeSpan(0, 9, 44, 0, 0), new TimeSpan(0, 8, 39, 0, 0), new Guid("a0000000-0000-0000-0000-000200000050"), new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 5, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200500001"), new TimeSpan(0, 13, 15, 0, 0), new TimeSpan(0, 10, 0, 0, 0), new Guid("a0000000-0000-0000-0000-000200000050"), new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 15, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200530000"), new TimeSpan(0, 12, 1, 0, 0), new TimeSpan(0, 8, 47, 0, 0), new Guid("a0000000-0000-0000-0000-000200000053"), new DateTime(2026, 2, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 14, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200530001"), new TimeSpan(0, 14, 27, 0, 0), new TimeSpan(0, 12, 45, 0, 0), new Guid("a0000000-0000-0000-0000-000200000053"), new DateTime(2026, 2, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 42, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200530002"), new TimeSpan(0, 16, 11, 0, 0), new TimeSpan(0, 15, 8, 0, 0), new Guid("a0000000-0000-0000-0000-000200000053"), new DateTime(2026, 2, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 3, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200530003"), new TimeSpan(0, 16, 32, 0, 0), new TimeSpan(0, 16, 28, 0, 0), new Guid("a0000000-0000-0000-0000-000200000053"), new DateTime(2026, 2, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 4, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200540000"), new TimeSpan(0, 11, 57, 0, 0), new TimeSpan(0, 10, 37, 0, 0), new Guid("a0000000-0000-0000-0000-000200000054"), new DateTime(2026, 2, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 20, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200540001"), new TimeSpan(0, 14, 14, 0, 0), new TimeSpan(0, 12, 2, 0, 0), new Guid("a0000000-0000-0000-0000-000200000054"), new DateTime(2026, 2, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 12, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200540002"), new TimeSpan(0, 15, 38, 0, 0), new TimeSpan(0, 14, 19, 0, 0), new Guid("a0000000-0000-0000-0000-000200000054"), new DateTime(2026, 2, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 19, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200540003"), new TimeSpan(0, 17, 45, 0, 0), new TimeSpan(0, 16, 29, 0, 0), new Guid("a0000000-0000-0000-0000-000200000054"), new DateTime(2026, 2, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 16, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200550000"), new TimeSpan(0, 11, 44, 0, 0), new TimeSpan(0, 8, 29, 0, 0), new Guid("a0000000-0000-0000-0000-000200000055"), new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 15, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200550001"), new TimeSpan(0, 12, 39, 0, 0), new TimeSpan(0, 12, 18, 0, 0), new Guid("a0000000-0000-0000-0000-000200000055"), new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 21, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200560000"), new TimeSpan(0, 12, 26, 0, 0), new TimeSpan(0, 11, 6, 0, 0), new Guid("a0000000-0000-0000-0000-000200000056"), new DateTime(2026, 2, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 20, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200570000"), new TimeSpan(0, 9, 59, 0, 0), new TimeSpan(0, 9, 6, 0, 0), new Guid("a0000000-0000-0000-0000-000200000057"), new DateTime(2026, 2, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 53, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200570001"), new TimeSpan(0, 12, 9, 0, 0), new TimeSpan(0, 10, 38, 0, 0), new Guid("a0000000-0000-0000-0000-000200000057"), new DateTime(2026, 2, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 31, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200570002"), new TimeSpan(0, 16, 16, 0, 0), new TimeSpan(0, 13, 8, 0, 0), new Guid("a0000000-0000-0000-0000-000200000057"), new DateTime(2026, 2, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 8, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200570003"), new TimeSpan(0, 17, 19, 0, 0), new TimeSpan(0, 16, 28, 0, 0), new Guid("a0000000-0000-0000-0000-000200000057"), new DateTime(2026, 2, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 51, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200600000"), new TimeSpan(0, 12, 12, 0, 0), new TimeSpan(0, 10, 23, 0, 0), new Guid("a0000000-0000-0000-0000-000200000060"), new DateTime(2026, 2, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 49, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200600001"), new TimeSpan(0, 14, 59, 0, 0), new TimeSpan(0, 13, 4, 0, 0), new Guid("a0000000-0000-0000-0000-000200000060"), new DateTime(2026, 2, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 55, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000200600002"), new TimeSpan(0, 17, 8, 0, 0), new TimeSpan(0, 15, 19, 0, 0), new Guid("a0000000-0000-0000-0000-000200000060"), new DateTime(2026, 2, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 49, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b0000000-0000-0000-0000-000300000000"), new TimeSpan(0, 11, 32, 0, 0), new TimeSpan(0, 8, 47, 0, 0), new Guid("a0000000-0000-0000-0000-000300000000"), new DateTime(2026, 4, 6, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 45, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300000001"), new TimeSpan(0, 15, 4, 0, 0), new TimeSpan(0, 12, 4, 0, 0), new Guid("a0000000-0000-0000-0000-000300000000"), new DateTime(2026, 4, 6, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 0, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300000002"), new TimeSpan(0, 17, 42, 0, 0), new TimeSpan(0, 15, 52, 0, 0), new Guid("a0000000-0000-0000-0000-000300000000"), new DateTime(2026, 4, 6, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 50, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300010000"), new TimeSpan(0, 9, 42, 0, 0), new TimeSpan(0, 9, 19, 0, 0), new Guid("a0000000-0000-0000-0000-000300000001"), new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 23, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300010001"), new TimeSpan(0, 13, 8, 0, 0), new TimeSpan(0, 10, 6, 0, 0), new Guid("a0000000-0000-0000-0000-000300000001"), new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 2, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300010002"), new TimeSpan(0, 16, 40, 0, 0), new TimeSpan(0, 13, 45, 0, 0), new Guid("a0000000-0000-0000-0000-000300000001"), new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 55, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300040000"), new TimeSpan(0, 14, 34, 0, 0), new TimeSpan(0, 11, 16, 0, 0), new Guid("a0000000-0000-0000-0000-000300000004"), new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 18, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300040001"), new TimeSpan(0, 15, 24, 0, 0), new TimeSpan(0, 14, 43, 0, 0), new Guid("a0000000-0000-0000-0000-000300000004"), new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 41, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300050000"), new TimeSpan(0, 13, 0, 0, 0), new TimeSpan(0, 9, 57, 0, 0), new Guid("a0000000-0000-0000-0000-000300000005"), new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 3, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300060000"), new TimeSpan(0, 12, 43, 0, 0), new TimeSpan(0, 11, 17, 0, 0), new Guid("a0000000-0000-0000-0000-000300000006"), new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 26, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300060001"), new TimeSpan(0, 13, 43, 0, 0), new TimeSpan(0, 13, 6, 0, 0), new Guid("a0000000-0000-0000-0000-000300000006"), new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 37, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300060002"), new TimeSpan(0, 15, 35, 0, 0), new TimeSpan(0, 14, 31, 0, 0), new Guid("a0000000-0000-0000-0000-000300000006"), new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 4, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300060003"), new TimeSpan(0, 18, 30, 0, 0), new TimeSpan(0, 15, 52, 0, 0), new Guid("a0000000-0000-0000-0000-000300000006"), new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 38, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300070000"), new TimeSpan(0, 11, 40, 0, 0), new TimeSpan(0, 9, 39, 0, 0), new Guid("a0000000-0000-0000-0000-000300000007"), new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 1, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300070001"), new TimeSpan(0, 13, 46, 0, 0), new TimeSpan(0, 12, 3, 0, 0), new Guid("a0000000-0000-0000-0000-000300000007"), new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 43, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300070002"), new TimeSpan(0, 15, 0, 0, 0), new TimeSpan(0, 13, 56, 0, 0), new Guid("a0000000-0000-0000-0000-000300000007"), new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 4, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300070003"), new TimeSpan(0, 17, 48, 0, 0), new TimeSpan(0, 15, 12, 0, 0), new Guid("a0000000-0000-0000-0000-000300000007"), new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 36, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300080000"), new TimeSpan(0, 13, 8, 0, 0), new TimeSpan(0, 11, 12, 0, 0), new Guid("a0000000-0000-0000-0000-000300000008"), new DateTime(2026, 3, 29, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 56, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300080001"), new TimeSpan(0, 16, 18, 0, 0), new TimeSpan(0, 13, 16, 0, 0), new Guid("a0000000-0000-0000-0000-000300000008"), new DateTime(2026, 3, 29, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 2, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300080002"), new TimeSpan(0, 17, 29, 0, 0), new TimeSpan(0, 16, 23, 0, 0), new Guid("a0000000-0000-0000-0000-000300000008"), new DateTime(2026, 3, 29, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 6, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300110000"), new TimeSpan(0, 12, 29, 0, 0), new TimeSpan(0, 9, 20, 0, 0), new Guid("a0000000-0000-0000-0000-000300000011"), new DateTime(2026, 3, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 9, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300110001"), new TimeSpan(0, 13, 43, 0, 0), new TimeSpan(0, 13, 3, 0, 0), new Guid("a0000000-0000-0000-0000-000300000011"), new DateTime(2026, 3, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 40, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300110002"), new TimeSpan(0, 15, 23, 0, 0), new TimeSpan(0, 14, 36, 0, 0), new Guid("a0000000-0000-0000-0000-000300000011"), new DateTime(2026, 3, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 47, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300110003"), new TimeSpan(0, 17, 31, 0, 0), new TimeSpan(0, 16, 2, 0, 0), new Guid("a0000000-0000-0000-0000-000300000011"), new DateTime(2026, 3, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 29, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300120000"), new TimeSpan(0, 12, 24, 0, 0), new TimeSpan(0, 10, 24, 0, 0), new Guid("a0000000-0000-0000-0000-000300000012"), new DateTime(2026, 3, 25, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 0, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300120001"), new TimeSpan(0, 13, 32, 0, 0), new TimeSpan(0, 12, 52, 0, 0), new Guid("a0000000-0000-0000-0000-000300000012"), new DateTime(2026, 3, 25, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 40, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300120002"), new TimeSpan(0, 15, 49, 0, 0), new TimeSpan(0, 13, 54, 0, 0), new Guid("a0000000-0000-0000-0000-000300000012"), new DateTime(2026, 3, 25, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 55, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300120003"), new TimeSpan(0, 18, 7, 0, 0), new TimeSpan(0, 16, 21, 0, 0), new Guid("a0000000-0000-0000-0000-000300000012"), new DateTime(2026, 3, 25, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 46, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300130000"), new TimeSpan(0, 12, 6, 0, 0), new TimeSpan(0, 10, 44, 0, 0), new Guid("a0000000-0000-0000-0000-000300000013"), new DateTime(2026, 3, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 22, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300130001"), new TimeSpan(0, 15, 9, 0, 0), new TimeSpan(0, 12, 44, 0, 0), new Guid("a0000000-0000-0000-0000-000300000013"), new DateTime(2026, 3, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 25, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300130002"), new TimeSpan(0, 17, 7, 0, 0), new TimeSpan(0, 15, 59, 0, 0), new Guid("a0000000-0000-0000-0000-000300000013"), new DateTime(2026, 3, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 8, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300140000"), new TimeSpan(0, 11, 4, 0, 0), new TimeSpan(0, 9, 16, 0, 0), new Guid("a0000000-0000-0000-0000-000300000014"), new DateTime(2026, 3, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 48, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300140001"), new TimeSpan(0, 13, 30, 0, 0), new TimeSpan(0, 11, 26, 0, 0), new Guid("a0000000-0000-0000-0000-000300000014"), new DateTime(2026, 3, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 4, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300140002"), new TimeSpan(0, 16, 3, 0, 0), new TimeSpan(0, 13, 46, 0, 0), new Guid("a0000000-0000-0000-0000-000300000014"), new DateTime(2026, 3, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 17, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300150000"), new TimeSpan(0, 12, 17, 0, 0), new TimeSpan(0, 10, 30, 0, 0), new Guid("a0000000-0000-0000-0000-000300000015"), new DateTime(2026, 3, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 47, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300150001"), new TimeSpan(0, 14, 48, 0, 0), new TimeSpan(0, 13, 14, 0, 0), new Guid("a0000000-0000-0000-0000-000300000015"), new DateTime(2026, 3, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 34, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300180000"), new TimeSpan(0, 11, 49, 0, 0), new TimeSpan(0, 10, 13, 0, 0), new Guid("a0000000-0000-0000-0000-000300000018"), new DateTime(2026, 3, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 36, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300180001"), new TimeSpan(0, 14, 35, 0, 0), new TimeSpan(0, 12, 18, 0, 0), new Guid("a0000000-0000-0000-0000-000300000018"), new DateTime(2026, 3, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 17, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300180002"), new TimeSpan(0, 17, 47, 0, 0), new TimeSpan(0, 15, 4, 0, 0), new Guid("a0000000-0000-0000-0000-000300000018"), new DateTime(2026, 3, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 43, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300190000"), new TimeSpan(0, 13, 10, 0, 0), new TimeSpan(0, 11, 14, 0, 0), new Guid("a0000000-0000-0000-0000-000300000019"), new DateTime(2026, 3, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 56, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300210000"), new TimeSpan(0, 11, 45, 0, 0), new TimeSpan(0, 9, 46, 0, 0), new Guid("a0000000-0000-0000-0000-000300000021"), new DateTime(2026, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 59, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300210001"), new TimeSpan(0, 14, 22, 0, 0), new TimeSpan(0, 12, 13, 0, 0), new Guid("a0000000-0000-0000-0000-000300000021"), new DateTime(2026, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 9, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300210002"), new TimeSpan(0, 17, 2, 0, 0), new TimeSpan(0, 14, 34, 0, 0), new Guid("a0000000-0000-0000-0000-000300000021"), new DateTime(2026, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 28, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300210003"), new TimeSpan(0, 17, 45, 0, 0), new TimeSpan(0, 17, 8, 0, 0), new Guid("a0000000-0000-0000-0000-000300000021"), new DateTime(2026, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 37, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300220000"), new TimeSpan(0, 13, 1, 0, 0), new TimeSpan(0, 11, 15, 0, 0), new Guid("a0000000-0000-0000-0000-000300000022"), new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 46, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300220001"), new TimeSpan(0, 16, 8, 0, 0), new TimeSpan(0, 14, 0, 0, 0), new Guid("a0000000-0000-0000-0000-000300000022"), new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 8, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300250000"), new TimeSpan(0, 14, 14, 0, 0), new TimeSpan(0, 10, 57, 0, 0), new Guid("a0000000-0000-0000-0000-000300000025"), new DateTime(2026, 3, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 17, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300250001"), new TimeSpan(0, 15, 54, 0, 0), new TimeSpan(0, 14, 53, 0, 0), new Guid("a0000000-0000-0000-0000-000300000025"), new DateTime(2026, 3, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 1, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300260000"), new TimeSpan(0, 12, 49, 0, 0), new TimeSpan(0, 9, 34, 0, 0), new Guid("a0000000-0000-0000-0000-000300000026"), new DateTime(2026, 3, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 15, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300260001"), new TimeSpan(0, 15, 29, 0, 0), new TimeSpan(0, 13, 34, 0, 0), new Guid("a0000000-0000-0000-0000-000300000026"), new DateTime(2026, 3, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 55, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300270000"), new TimeSpan(0, 11, 11, 0, 0), new TimeSpan(0, 9, 34, 0, 0), new Guid("a0000000-0000-0000-0000-000300000027"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 37, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300280000"), new TimeSpan(0, 13, 4, 0, 0), new TimeSpan(0, 10, 19, 0, 0), new Guid("a0000000-0000-0000-0000-000300000028"), new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 45, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300280001"), new TimeSpan(0, 14, 42, 0, 0), new TimeSpan(0, 13, 32, 0, 0), new Guid("a0000000-0000-0000-0000-000300000028"), new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 10, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300280002"), new TimeSpan(0, 18, 32, 0, 0), new TimeSpan(0, 15, 33, 0, 0), new Guid("a0000000-0000-0000-0000-000300000028"), new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 59, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300290000"), new TimeSpan(0, 12, 17, 0, 0), new TimeSpan(0, 9, 26, 0, 0), new Guid("a0000000-0000-0000-0000-000300000029"), new DateTime(2026, 3, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 51, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300320000"), new TimeSpan(0, 11, 11, 0, 0), new TimeSpan(0, 8, 29, 0, 0), new Guid("a0000000-0000-0000-0000-000300000032"), new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 42, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300320001"), new TimeSpan(0, 13, 35, 0, 0), new TimeSpan(0, 11, 30, 0, 0), new Guid("a0000000-0000-0000-0000-000300000032"), new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 5, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300330000"), new TimeSpan(0, 14, 4, 0, 0), new TimeSpan(0, 11, 1, 0, 0), new Guid("a0000000-0000-0000-0000-000300000033"), new DateTime(2026, 3, 4, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 3, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300330001"), new TimeSpan(0, 17, 53, 0, 0), new TimeSpan(0, 14, 56, 0, 0), new Guid("a0000000-0000-0000-0000-000300000033"), new DateTime(2026, 3, 4, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 57, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300340000"), new TimeSpan(0, 11, 56, 0, 0), new TimeSpan(0, 10, 50, 0, 0), new Guid("a0000000-0000-0000-0000-000300000034"), new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 6, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300340001"), new TimeSpan(0, 14, 1, 0, 0), new TimeSpan(0, 12, 22, 0, 0), new Guid("a0000000-0000-0000-0000-000300000034"), new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 39, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300340002"), new TimeSpan(0, 15, 38, 0, 0), new TimeSpan(0, 14, 26, 0, 0), new Guid("a0000000-0000-0000-0000-000300000034"), new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 12, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300350000"), new TimeSpan(0, 11, 30, 0, 0), new TimeSpan(0, 9, 18, 0, 0), new Guid("a0000000-0000-0000-0000-000300000035"), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 12, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300350001"), new TimeSpan(0, 13, 2, 0, 0), new TimeSpan(0, 11, 53, 0, 0), new Guid("a0000000-0000-0000-0000-000300000035"), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 9, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300350002"), new TimeSpan(0, 15, 10, 0, 0), new TimeSpan(0, 13, 42, 0, 0), new Guid("a0000000-0000-0000-0000-000300000035"), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 28, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300350003"), new TimeSpan(0, 17, 21, 0, 0), new TimeSpan(0, 15, 38, 0, 0), new Guid("a0000000-0000-0000-0000-000300000035"), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 43, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300350004"), new TimeSpan(0, 17, 49, 0, 0), new TimeSpan(0, 17, 29, 0, 0), new Guid("a0000000-0000-0000-0000-000300000035"), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 20, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300360000"), new TimeSpan(0, 11, 33, 0, 0), new TimeSpan(0, 9, 1, 0, 0), new Guid("a0000000-0000-0000-0000-000300000036"), new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 32, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300360001"), new TimeSpan(0, 15, 16, 0, 0), new TimeSpan(0, 11, 57, 0, 0), new Guid("a0000000-0000-0000-0000-000300000036"), new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 19, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300360002"), new TimeSpan(0, 17, 11, 0, 0), new TimeSpan(0, 15, 59, 0, 0), new Guid("a0000000-0000-0000-0000-000300000036"), new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 12, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300400000"), new TimeSpan(0, 11, 38, 0, 0), new TimeSpan(0, 10, 31, 0, 0), new Guid("a0000000-0000-0000-0000-000300000040"), new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 7, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300400001"), new TimeSpan(0, 14, 9, 0, 0), new TimeSpan(0, 12, 5, 0, 0), new Guid("a0000000-0000-0000-0000-000300000040"), new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 4, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300400002"), new TimeSpan(0, 17, 12, 0, 0), new TimeSpan(0, 15, 3, 0, 0), new Guid("a0000000-0000-0000-0000-000300000040"), new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 9, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300430000"), new TimeSpan(0, 13, 5, 0, 0), new TimeSpan(0, 10, 42, 0, 0), new Guid("a0000000-0000-0000-0000-000300000043"), new DateTime(2026, 2, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 23, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300430001"), new TimeSpan(0, 15, 36, 0, 0), new TimeSpan(0, 13, 41, 0, 0), new Guid("a0000000-0000-0000-0000-000300000043"), new DateTime(2026, 2, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 55, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300430002"), new TimeSpan(0, 18, 57, 0, 0), new TimeSpan(0, 16, 24, 0, 0), new Guid("a0000000-0000-0000-0000-000300000043"), new DateTime(2026, 2, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 33, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300460000"), new TimeSpan(0, 10, 48, 0, 0), new TimeSpan(0, 8, 52, 0, 0), new Guid("a0000000-0000-0000-0000-000300000046"), new DateTime(2026, 2, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 56, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300460001"), new TimeSpan(0, 12, 38, 0, 0), new TimeSpan(0, 11, 39, 0, 0), new Guid("a0000000-0000-0000-0000-000300000046"), new DateTime(2026, 2, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 59, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300460002"), new TimeSpan(0, 13, 42, 0, 0), new TimeSpan(0, 12, 54, 0, 0), new Guid("a0000000-0000-0000-0000-000300000046"), new DateTime(2026, 2, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 48, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300460003"), new TimeSpan(0, 15, 38, 0, 0), new TimeSpan(0, 13, 57, 0, 0), new Guid("a0000000-0000-0000-0000-000300000046"), new DateTime(2026, 2, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 41, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300460004"), new TimeSpan(0, 17, 8, 0, 0), new TimeSpan(0, 16, 30, 0, 0), new Guid("a0000000-0000-0000-0000-000300000046"), new DateTime(2026, 2, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 38, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300470000"), new TimeSpan(0, 11, 36, 0, 0), new TimeSpan(0, 9, 30, 0, 0), new Guid("a0000000-0000-0000-0000-000300000047"), new DateTime(2026, 2, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 6, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300470001"), new TimeSpan(0, 13, 53, 0, 0), new TimeSpan(0, 12, 22, 0, 0), new Guid("a0000000-0000-0000-0000-000300000047"), new DateTime(2026, 2, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 31, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300470002"), new TimeSpan(0, 16, 19, 0, 0), new TimeSpan(0, 14, 27, 0, 0), new Guid("a0000000-0000-0000-0000-000300000047"), new DateTime(2026, 2, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 52, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300480000"), new TimeSpan(0, 10, 45, 0, 0), new TimeSpan(0, 10, 7, 0, 0), new Guid("a0000000-0000-0000-0000-000300000048"), new DateTime(2026, 2, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 38, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300490000"), new TimeSpan(0, 10, 25, 0, 0), new TimeSpan(0, 8, 45, 0, 0), new Guid("a0000000-0000-0000-0000-000300000049"), new DateTime(2026, 2, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 40, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300490001"), new TimeSpan(0, 12, 15, 0, 0), new TimeSpan(0, 10, 48, 0, 0), new Guid("a0000000-0000-0000-0000-000300000049"), new DateTime(2026, 2, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 27, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300490002"), new TimeSpan(0, 13, 40, 0, 0), new TimeSpan(0, 12, 41, 0, 0), new Guid("a0000000-0000-0000-0000-000300000049"), new DateTime(2026, 2, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 59, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300490003"), new TimeSpan(0, 15, 44, 0, 0), new TimeSpan(0, 14, 9, 0, 0), new Guid("a0000000-0000-0000-0000-000300000049"), new DateTime(2026, 2, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 35, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300500000"), new TimeSpan(0, 11, 45, 0, 0), new TimeSpan(0, 10, 55, 0, 0), new Guid("a0000000-0000-0000-0000-000300000050"), new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 50, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300500001"), new TimeSpan(0, 14, 51, 0, 0), new TimeSpan(0, 12, 33, 0, 0), new Guid("a0000000-0000-0000-0000-000300000050"), new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 18, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300500002"), new TimeSpan(0, 18, 19, 0, 0), new TimeSpan(0, 15, 2, 0, 0), new Guid("a0000000-0000-0000-0000-000300000050"), new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 17, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300530000"), new TimeSpan(0, 11, 33, 0, 0), new TimeSpan(0, 11, 12, 0, 0), new Guid("a0000000-0000-0000-0000-000300000053"), new DateTime(2026, 2, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 21, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300530001"), new TimeSpan(0, 14, 40, 0, 0), new TimeSpan(0, 11, 53, 0, 0), new Guid("a0000000-0000-0000-0000-000300000053"), new DateTime(2026, 2, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 47, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300530002"), new TimeSpan(0, 17, 22, 0, 0), new TimeSpan(0, 15, 18, 0, 0), new Guid("a0000000-0000-0000-0000-000300000053"), new DateTime(2026, 2, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 4, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300540000"), new TimeSpan(0, 13, 46, 0, 0), new TimeSpan(0, 10, 48, 0, 0), new Guid("a0000000-0000-0000-0000-000300000054"), new DateTime(2026, 2, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 58, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300540001"), new TimeSpan(0, 17, 0, 0, 0), new TimeSpan(0, 14, 26, 0, 0), new Guid("a0000000-0000-0000-0000-000300000054"), new DateTime(2026, 2, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 34, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300550000"), new TimeSpan(0, 9, 42, 0, 0), new TimeSpan(0, 9, 11, 0, 0), new Guid("a0000000-0000-0000-0000-000300000055"), new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 31, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300550001"), new TimeSpan(0, 11, 18, 0, 0), new TimeSpan(0, 10, 7, 0, 0), new Guid("a0000000-0000-0000-0000-000300000055"), new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 11, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300570000"), new TimeSpan(0, 12, 35, 0, 0), new TimeSpan(0, 11, 41, 0, 0), new Guid("a0000000-0000-0000-0000-000300000057"), new DateTime(2026, 2, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 54, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300570001"), new TimeSpan(0, 13, 39, 0, 0), new TimeSpan(0, 12, 53, 0, 0), new Guid("a0000000-0000-0000-0000-000300000057"), new DateTime(2026, 2, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 46, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300570002"), new TimeSpan(0, 16, 43, 0, 0), new TimeSpan(0, 14, 35, 0, 0), new Guid("a0000000-0000-0000-0000-000300000057"), new DateTime(2026, 2, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 8, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300600000"), new TimeSpan(0, 9, 43, 0, 0), new TimeSpan(0, 8, 44, 0, 0), new Guid("a0000000-0000-0000-0000-000300000060"), new DateTime(2026, 2, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 59, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000300600001"), new TimeSpan(0, 11, 58, 0, 0), new TimeSpan(0, 10, 26, 0, 0), new Guid("a0000000-0000-0000-0000-000300000060"), new DateTime(2026, 2, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 32, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("b0000000-0000-0000-0000-000400000000"), new TimeSpan(0, 9, 26, 0, 0), new TimeSpan(0, 8, 48, 0, 0), new Guid("a0000000-0000-0000-0000-000400000000"), new DateTime(2026, 4, 6, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 38, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400000001"), new TimeSpan(0, 12, 23, 0, 0), new TimeSpan(0, 9, 57, 0, 0), new Guid("a0000000-0000-0000-0000-000400000000"), new DateTime(2026, 4, 6, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 26, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400000002"), new TimeSpan(0, 15, 34, 0, 0), new TimeSpan(0, 13, 12, 0, 0), new Guid("a0000000-0000-0000-0000-000400000000"), new DateTime(2026, 4, 6, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 22, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400010000"), new TimeSpan(0, 10, 47, 0, 0), new TimeSpan(0, 8, 36, 0, 0), new Guid("a0000000-0000-0000-0000-000400000001"), new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 11, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400010001"), new TimeSpan(0, 14, 24, 0, 0), new TimeSpan(0, 11, 11, 0, 0), new Guid("a0000000-0000-0000-0000-000400000001"), new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 13, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400010002"), new TimeSpan(0, 16, 27, 0, 0), new TimeSpan(0, 15, 13, 0, 0), new Guid("a0000000-0000-0000-0000-000400000001"), new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 14, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400010003"), new TimeSpan(0, 17, 13, 0, 0), new TimeSpan(0, 16, 43, 0, 0), new Guid("a0000000-0000-0000-0000-000400000001"), new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 30, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400040000"), new TimeSpan(0, 13, 50, 0, 0), new TimeSpan(0, 11, 30, 0, 0), new Guid("a0000000-0000-0000-0000-000400000004"), new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 20, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400050000"), new TimeSpan(0, 12, 43, 0, 0), new TimeSpan(0, 11, 12, 0, 0), new Guid("a0000000-0000-0000-0000-000400000005"), new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 31, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400050001"), new TimeSpan(0, 14, 2, 0, 0), new TimeSpan(0, 13, 5, 0, 0), new Guid("a0000000-0000-0000-0000-000400000005"), new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 57, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400060000"), new TimeSpan(0, 13, 16, 0, 0), new TimeSpan(0, 10, 51, 0, 0), new Guid("a0000000-0000-0000-0000-000400000006"), new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 25, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400060001"), new TimeSpan(0, 14, 48, 0, 0), new TimeSpan(0, 13, 34, 0, 0), new Guid("a0000000-0000-0000-0000-000400000006"), new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 14, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400060002"), new TimeSpan(0, 17, 58, 0, 0), new TimeSpan(0, 14, 55, 0, 0), new Guid("a0000000-0000-0000-0000-000400000006"), new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 3, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400070000"), new TimeSpan(0, 12, 19, 0, 0), new TimeSpan(0, 10, 53, 0, 0), new Guid("a0000000-0000-0000-0000-000400000007"), new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 26, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400070001"), new TimeSpan(0, 14, 50, 0, 0), new TimeSpan(0, 12, 26, 0, 0), new Guid("a0000000-0000-0000-0000-000400000007"), new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 24, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400070002"), new TimeSpan(0, 17, 37, 0, 0), new TimeSpan(0, 15, 10, 0, 0), new Guid("a0000000-0000-0000-0000-000400000007"), new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 27, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400070003"), new TimeSpan(0, 18, 44, 0, 0), new TimeSpan(0, 18, 18, 0, 0), new Guid("a0000000-0000-0000-0000-000400000007"), new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 26, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400110000"), new TimeSpan(0, 13, 20, 0, 0), new TimeSpan(0, 10, 2, 0, 0), new Guid("a0000000-0000-0000-0000-000400000011"), new DateTime(2026, 3, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 18, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400120000"), new TimeSpan(0, 10, 40, 0, 0), new TimeSpan(0, 8, 43, 0, 0), new Guid("a0000000-0000-0000-0000-000400000012"), new DateTime(2026, 3, 25, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 57, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400130000"), new TimeSpan(0, 13, 25, 0, 0), new TimeSpan(0, 10, 42, 0, 0), new Guid("a0000000-0000-0000-0000-000400000013"), new DateTime(2026, 3, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 43, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400130001"), new TimeSpan(0, 14, 40, 0, 0), new TimeSpan(0, 14, 9, 0, 0), new Guid("a0000000-0000-0000-0000-000400000013"), new DateTime(2026, 3, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 31, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400130002"), new TimeSpan(0, 16, 58, 0, 0), new TimeSpan(0, 15, 27, 0, 0), new Guid("a0000000-0000-0000-0000-000400000013"), new DateTime(2026, 3, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 31, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400130003"), new TimeSpan(0, 18, 1, 0, 0), new TimeSpan(0, 17, 29, 0, 0), new Guid("a0000000-0000-0000-0000-000400000013"), new DateTime(2026, 3, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 32, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400140000"), new TimeSpan(0, 10, 43, 0, 0), new TimeSpan(0, 9, 39, 0, 0), new Guid("a0000000-0000-0000-0000-000400000014"), new DateTime(2026, 3, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 4, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400140001"), new TimeSpan(0, 12, 18, 0, 0), new TimeSpan(0, 11, 25, 0, 0), new Guid("a0000000-0000-0000-0000-000400000014"), new DateTime(2026, 3, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 53, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400140002"), new TimeSpan(0, 14, 44, 0, 0), new TimeSpan(0, 12, 34, 0, 0), new Guid("a0000000-0000-0000-0000-000400000014"), new DateTime(2026, 3, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 10, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400140003"), new TimeSpan(0, 15, 24, 0, 0), new TimeSpan(0, 14, 59, 0, 0), new Guid("a0000000-0000-0000-0000-000400000014"), new DateTime(2026, 3, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 25, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400150000"), new TimeSpan(0, 12, 41, 0, 0), new TimeSpan(0, 11, 10, 0, 0), new Guid("a0000000-0000-0000-0000-000400000015"), new DateTime(2026, 3, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 31, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400150001"), new TimeSpan(0, 15, 45, 0, 0), new TimeSpan(0, 13, 40, 0, 0), new Guid("a0000000-0000-0000-0000-000400000015"), new DateTime(2026, 3, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 5, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400150002"), new TimeSpan(0, 18, 31, 0, 0), new TimeSpan(0, 15, 54, 0, 0), new Guid("a0000000-0000-0000-0000-000400000015"), new DateTime(2026, 3, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 37, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400180000"), new TimeSpan(0, 11, 4, 0, 0), new TimeSpan(0, 9, 38, 0, 0), new Guid("a0000000-0000-0000-0000-000400000018"), new DateTime(2026, 3, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 26, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400180001"), new TimeSpan(0, 13, 14, 0, 0), new TimeSpan(0, 11, 22, 0, 0), new Guid("a0000000-0000-0000-0000-000400000018"), new DateTime(2026, 3, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 52, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400180002"), new TimeSpan(0, 14, 21, 0, 0), new TimeSpan(0, 13, 43, 0, 0), new Guid("a0000000-0000-0000-0000-000400000018"), new DateTime(2026, 3, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 38, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400190000"), new TimeSpan(0, 11, 29, 0, 0), new TimeSpan(0, 9, 41, 0, 0), new Guid("a0000000-0000-0000-0000-000400000019"), new DateTime(2026, 3, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 48, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400190001"), new TimeSpan(0, 12, 56, 0, 0), new TimeSpan(0, 12, 16, 0, 0), new Guid("a0000000-0000-0000-0000-000400000019"), new DateTime(2026, 3, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 40, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400190002"), new TimeSpan(0, 14, 32, 0, 0), new TimeSpan(0, 13, 7, 0, 0), new Guid("a0000000-0000-0000-0000-000400000019"), new DateTime(2026, 3, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 25, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400190003"), new TimeSpan(0, 16, 17, 0, 0), new TimeSpan(0, 15, 23, 0, 0), new Guid("a0000000-0000-0000-0000-000400000019"), new DateTime(2026, 3, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 54, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400200000"), new TimeSpan(0, 12, 0, 0, 0), new TimeSpan(0, 10, 7, 0, 0), new Guid("a0000000-0000-0000-0000-000400000020"), new DateTime(2026, 3, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 53, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400200001"), new TimeSpan(0, 13, 51, 0, 0), new TimeSpan(0, 12, 12, 0, 0), new Guid("a0000000-0000-0000-0000-000400000020"), new DateTime(2026, 3, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 39, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400200002"), new TimeSpan(0, 14, 39, 0, 0), new TimeSpan(0, 14, 1, 0, 0), new Guid("a0000000-0000-0000-0000-000400000020"), new DateTime(2026, 3, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 38, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400200003"), new TimeSpan(0, 16, 57, 0, 0), new TimeSpan(0, 15, 23, 0, 0), new Guid("a0000000-0000-0000-0000-000400000020"), new DateTime(2026, 3, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 34, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400210000"), new TimeSpan(0, 11, 2, 0, 0), new TimeSpan(0, 10, 30, 0, 0), new Guid("a0000000-0000-0000-0000-000400000021"), new DateTime(2026, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 32, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400210001"), new TimeSpan(0, 12, 18, 0, 0), new TimeSpan(0, 11, 45, 0, 0), new Guid("a0000000-0000-0000-0000-000400000021"), new DateTime(2026, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 33, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400210002"), new TimeSpan(0, 13, 16, 0, 0), new TimeSpan(0, 12, 30, 0, 0), new Guid("a0000000-0000-0000-0000-000400000021"), new DateTime(2026, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 46, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400210003"), new TimeSpan(0, 16, 6, 0, 0), new TimeSpan(0, 13, 41, 0, 0), new Guid("a0000000-0000-0000-0000-000400000021"), new DateTime(2026, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 25, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400210004"), new TimeSpan(0, 18, 40, 0, 0), new TimeSpan(0, 16, 43, 0, 0), new Guid("a0000000-0000-0000-0000-000400000021"), new DateTime(2026, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 57, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400220000"), new TimeSpan(0, 11, 11, 0, 0), new TimeSpan(0, 8, 41, 0, 0), new Guid("a0000000-0000-0000-0000-000400000022"), new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 30, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400220001"), new TimeSpan(0, 13, 17, 0, 0), new TimeSpan(0, 11, 48, 0, 0), new Guid("a0000000-0000-0000-0000-000400000022"), new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 29, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400220002"), new TimeSpan(0, 15, 24, 0, 0), new TimeSpan(0, 13, 48, 0, 0), new Guid("a0000000-0000-0000-0000-000400000022"), new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 36, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400260000"), new TimeSpan(0, 12, 4, 0, 0), new TimeSpan(0, 10, 42, 0, 0), new Guid("a0000000-0000-0000-0000-000400000026"), new DateTime(2026, 3, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 22, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400260001"), new TimeSpan(0, 13, 29, 0, 0), new TimeSpan(0, 12, 24, 0, 0), new Guid("a0000000-0000-0000-0000-000400000026"), new DateTime(2026, 3, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 5, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400260002"), new TimeSpan(0, 15, 11, 0, 0), new TimeSpan(0, 14, 3, 0, 0), new Guid("a0000000-0000-0000-0000-000400000026"), new DateTime(2026, 3, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 8, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400260003"), new TimeSpan(0, 16, 20, 0, 0), new TimeSpan(0, 15, 40, 0, 0), new Guid("a0000000-0000-0000-0000-000400000026"), new DateTime(2026, 3, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 40, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400260004"), new TimeSpan(0, 17, 39, 0, 0), new TimeSpan(0, 16, 37, 0, 0), new Guid("a0000000-0000-0000-0000-000400000026"), new DateTime(2026, 3, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 2, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400270000"), new TimeSpan(0, 10, 51, 0, 0), new TimeSpan(0, 8, 19, 0, 0), new Guid("a0000000-0000-0000-0000-000400000027"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 32, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400270001"), new TimeSpan(0, 13, 44, 0, 0), new TimeSpan(0, 10, 58, 0, 0), new Guid("a0000000-0000-0000-0000-000400000027"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 46, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400270002"), new TimeSpan(0, 16, 4, 0, 0), new TimeSpan(0, 14, 30, 0, 0), new Guid("a0000000-0000-0000-0000-000400000027"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 34, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400280000"), new TimeSpan(0, 10, 30, 0, 0), new TimeSpan(0, 10, 2, 0, 0), new Guid("a0000000-0000-0000-0000-000400000028"), new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 28, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400280001"), new TimeSpan(0, 12, 42, 0, 0), new TimeSpan(0, 11, 24, 0, 0), new Guid("a0000000-0000-0000-0000-000400000028"), new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 18, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400280002"), new TimeSpan(0, 14, 36, 0, 0), new TimeSpan(0, 13, 13, 0, 0), new Guid("a0000000-0000-0000-0000-000400000028"), new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 23, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400290000"), new TimeSpan(0, 11, 32, 0, 0), new TimeSpan(0, 10, 59, 0, 0), new Guid("a0000000-0000-0000-0000-000400000029"), new DateTime(2026, 3, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 33, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400320000"), new TimeSpan(0, 10, 24, 0, 0), new TimeSpan(0, 8, 32, 0, 0), new Guid("a0000000-0000-0000-0000-000400000032"), new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 52, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400320001"), new TimeSpan(0, 12, 47, 0, 0), new TimeSpan(0, 11, 19, 0, 0), new Guid("a0000000-0000-0000-0000-000400000032"), new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 28, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400320002"), new TimeSpan(0, 16, 36, 0, 0), new TimeSpan(0, 13, 19, 0, 0), new Guid("a0000000-0000-0000-0000-000400000032"), new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 17, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400330000"), new TimeSpan(0, 10, 33, 0, 0), new TimeSpan(0, 9, 37, 0, 0), new Guid("a0000000-0000-0000-0000-000400000033"), new DateTime(2026, 3, 4, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 56, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400330001"), new TimeSpan(0, 13, 27, 0, 0), new TimeSpan(0, 10, 59, 0, 0), new Guid("a0000000-0000-0000-0000-000400000033"), new DateTime(2026, 3, 4, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 28, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400330002"), new TimeSpan(0, 15, 10, 0, 0), new TimeSpan(0, 14, 19, 0, 0), new Guid("a0000000-0000-0000-0000-000400000033"), new DateTime(2026, 3, 4, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 51, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400330003"), new TimeSpan(0, 17, 5, 0, 0), new TimeSpan(0, 15, 41, 0, 0), new Guid("a0000000-0000-0000-0000-000400000033"), new DateTime(2026, 3, 4, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 24, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400340000"), new TimeSpan(0, 12, 36, 0, 0), new TimeSpan(0, 10, 28, 0, 0), new Guid("a0000000-0000-0000-0000-000400000034"), new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 8, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400340001"), new TimeSpan(0, 13, 46, 0, 0), new TimeSpan(0, 13, 13, 0, 0), new Guid("a0000000-0000-0000-0000-000400000034"), new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 33, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400360000"), new TimeSpan(0, 10, 56, 0, 0), new TimeSpan(0, 10, 8, 0, 0), new Guid("a0000000-0000-0000-0000-000400000036"), new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 48, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400390000"), new TimeSpan(0, 11, 29, 0, 0), new TimeSpan(0, 9, 32, 0, 0), new Guid("a0000000-0000-0000-0000-000400000039"), new DateTime(2026, 2, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 57, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400400000"), new TimeSpan(0, 12, 25, 0, 0), new TimeSpan(0, 9, 50, 0, 0), new Guid("a0000000-0000-0000-0000-000400000040"), new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 35, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400410000"), new TimeSpan(0, 13, 0, 0, 0), new TimeSpan(0, 9, 49, 0, 0), new Guid("a0000000-0000-0000-0000-000400000041"), new DateTime(2026, 2, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 11, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400410001"), new TimeSpan(0, 14, 37, 0, 0), new TimeSpan(0, 13, 50, 0, 0), new Guid("a0000000-0000-0000-0000-000400000041"), new DateTime(2026, 2, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 47, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400410002"), new TimeSpan(0, 17, 32, 0, 0), new TimeSpan(0, 15, 27, 0, 0), new Guid("a0000000-0000-0000-0000-000400000041"), new DateTime(2026, 2, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 5, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400420000"), new TimeSpan(0, 12, 43, 0, 0), new TimeSpan(0, 11, 17, 0, 0), new Guid("a0000000-0000-0000-0000-000400000042"), new DateTime(2026, 2, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 26, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400430000"), new TimeSpan(0, 11, 35, 0, 0), new TimeSpan(0, 9, 36, 0, 0), new Guid("a0000000-0000-0000-0000-000400000043"), new DateTime(2026, 2, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 59, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400460000"), new TimeSpan(0, 11, 13, 0, 0), new TimeSpan(0, 8, 55, 0, 0), new Guid("a0000000-0000-0000-0000-000400000046"), new DateTime(2026, 2, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 18, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400460001"), new TimeSpan(0, 13, 59, 0, 0), new TimeSpan(0, 11, 40, 0, 0), new Guid("a0000000-0000-0000-0000-000400000046"), new DateTime(2026, 2, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 19, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400460002"), new TimeSpan(0, 15, 35, 0, 0), new TimeSpan(0, 14, 29, 0, 0), new Guid("a0000000-0000-0000-0000-000400000046"), new DateTime(2026, 2, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 6, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400460003"), new TimeSpan(0, 17, 10, 0, 0), new TimeSpan(0, 16, 31, 0, 0), new Guid("a0000000-0000-0000-0000-000400000046"), new DateTime(2026, 2, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 39, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400470000"), new TimeSpan(0, 10, 13, 0, 0), new TimeSpan(0, 9, 25, 0, 0), new Guid("a0000000-0000-0000-0000-000400000047"), new DateTime(2026, 2, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 48, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400470001"), new TimeSpan(0, 13, 16, 0, 0), new TimeSpan(0, 11, 11, 0, 0), new Guid("a0000000-0000-0000-0000-000400000047"), new DateTime(2026, 2, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 5, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400470002"), new TimeSpan(0, 14, 6, 0, 0), new TimeSpan(0, 13, 30, 0, 0), new Guid("a0000000-0000-0000-0000-000400000047"), new DateTime(2026, 2, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 36, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400480000"), new TimeSpan(0, 12, 23, 0, 0), new TimeSpan(0, 11, 28, 0, 0), new Guid("a0000000-0000-0000-0000-000400000048"), new DateTime(2026, 2, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 55, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400490000"), new TimeSpan(0, 14, 33, 0, 0), new TimeSpan(0, 11, 28, 0, 0), new Guid("a0000000-0000-0000-0000-000400000049"), new DateTime(2026, 2, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 5, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400490001"), new TimeSpan(0, 16, 48, 0, 0), new TimeSpan(0, 15, 9, 0, 0), new Guid("a0000000-0000-0000-0000-000400000049"), new DateTime(2026, 2, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 39, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400500000"), new TimeSpan(0, 11, 14, 0, 0), new TimeSpan(0, 9, 35, 0, 0), new Guid("a0000000-0000-0000-0000-000400000050"), new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 39, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400500001"), new TimeSpan(0, 15, 2, 0, 0), new TimeSpan(0, 11, 49, 0, 0), new Guid("a0000000-0000-0000-0000-000400000050"), new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 13, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400500002"), new TimeSpan(0, 15, 42, 0, 0), new TimeSpan(0, 15, 17, 0, 0), new Guid("a0000000-0000-0000-0000-000400000050"), new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 25, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400500003"), new TimeSpan(0, 16, 49, 0, 0), new TimeSpan(0, 16, 7, 0, 0), new Guid("a0000000-0000-0000-0000-000400000050"), new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 42, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400540000"), new TimeSpan(0, 12, 5, 0, 0), new TimeSpan(0, 10, 19, 0, 0), new Guid("a0000000-0000-0000-0000-000400000054"), new DateTime(2026, 2, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 46, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400540001"), new TimeSpan(0, 15, 8, 0, 0), new TimeSpan(0, 12, 36, 0, 0), new Guid("a0000000-0000-0000-0000-000400000054"), new DateTime(2026, 2, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 32, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400540002"), new TimeSpan(0, 18, 1, 0, 0), new TimeSpan(0, 15, 50, 0, 0), new Guid("a0000000-0000-0000-0000-000400000054"), new DateTime(2026, 2, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 11, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400540003"), new TimeSpan(0, 18, 19, 0, 0), new TimeSpan(0, 18, 12, 0, 0), new Guid("a0000000-0000-0000-0000-000400000054"), new DateTime(2026, 2, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 7, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400550000"), new TimeSpan(0, 10, 56, 0, 0), new TimeSpan(0, 8, 18, 0, 0), new Guid("a0000000-0000-0000-0000-000400000055"), new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 38, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400550001"), new TimeSpan(0, 13, 1, 0, 0), new TimeSpan(0, 11, 41, 0, 0), new Guid("a0000000-0000-0000-0000-000400000055"), new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 20, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400600000"), new TimeSpan(0, 10, 4, 0, 0), new TimeSpan(0, 8, 38, 0, 0), new Guid("a0000000-0000-0000-0000-000400000060"), new DateTime(2026, 2, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 26, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400600001"), new TimeSpan(0, 12, 59, 0, 0), new TimeSpan(0, 10, 50, 0, 0), new Guid("a0000000-0000-0000-0000-000400000060"), new DateTime(2026, 2, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 9, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000400600002"), new TimeSpan(0, 15, 32, 0, 0), new TimeSpan(0, 13, 22, 0, 0), new Guid("a0000000-0000-0000-0000-000400000060"), new DateTime(2026, 2, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 10, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("b0000000-0000-0000-0000-000500000000"), new TimeSpan(0, 10, 56, 0, 0), new TimeSpan(0, 9, 31, 0, 0), new Guid("a0000000-0000-0000-0000-000500000000"), new DateTime(2026, 4, 6, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 25, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500000001"), new TimeSpan(0, 14, 48, 0, 0), new TimeSpan(0, 11, 39, 0, 0), new Guid("a0000000-0000-0000-0000-000500000000"), new DateTime(2026, 4, 6, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 9, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500000002"), new TimeSpan(0, 16, 38, 0, 0), new TimeSpan(0, 14, 56, 0, 0), new Guid("a0000000-0000-0000-0000-000500000000"), new DateTime(2026, 4, 6, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 42, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500010000"), new TimeSpan(0, 12, 48, 0, 0), new TimeSpan(0, 9, 44, 0, 0), new Guid("a0000000-0000-0000-0000-000500000001"), new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 4, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500010001"), new TimeSpan(0, 15, 29, 0, 0), new TimeSpan(0, 13, 36, 0, 0), new Guid("a0000000-0000-0000-0000-000500000001"), new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 53, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500010002"), new TimeSpan(0, 17, 1, 0, 0), new TimeSpan(0, 16, 22, 0, 0), new Guid("a0000000-0000-0000-0000-000500000001"), new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 39, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500040000"), new TimeSpan(0, 10, 40, 0, 0), new TimeSpan(0, 8, 53, 0, 0), new Guid("a0000000-0000-0000-0000-000500000004"), new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 47, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500040001"), new TimeSpan(0, 14, 25, 0, 0), new TimeSpan(0, 11, 11, 0, 0), new Guid("a0000000-0000-0000-0000-000500000004"), new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 14, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500050000"), new TimeSpan(0, 11, 32, 0, 0), new TimeSpan(0, 9, 40, 0, 0), new Guid("a0000000-0000-0000-0000-000500000005"), new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 52, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500050001"), new TimeSpan(0, 13, 50, 0, 0), new TimeSpan(0, 11, 45, 0, 0), new Guid("a0000000-0000-0000-0000-000500000005"), new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 5, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500050002"), new TimeSpan(0, 17, 12, 0, 0), new TimeSpan(0, 14, 32, 0, 0), new Guid("a0000000-0000-0000-0000-000500000005"), new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 40, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500050003"), new TimeSpan(0, 18, 20, 0, 0), new TimeSpan(0, 17, 39, 0, 0), new Guid("a0000000-0000-0000-0000-000500000005"), new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 41, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500060000"), new TimeSpan(0, 11, 19, 0, 0), new TimeSpan(0, 8, 58, 0, 0), new Guid("a0000000-0000-0000-0000-000500000006"), new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 21, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500070000"), new TimeSpan(0, 13, 50, 0, 0), new TimeSpan(0, 11, 43, 0, 0), new Guid("a0000000-0000-0000-0000-000500000007"), new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 7, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500080000"), new TimeSpan(0, 14, 22, 0, 0), new TimeSpan(0, 11, 9, 0, 0), new Guid("a0000000-0000-0000-0000-000500000008"), new DateTime(2026, 3, 29, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 13, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500080001"), new TimeSpan(0, 16, 37, 0, 0), new TimeSpan(0, 14, 39, 0, 0), new Guid("a0000000-0000-0000-0000-000500000008"), new DateTime(2026, 3, 29, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 58, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500110000"), new TimeSpan(0, 13, 8, 0, 0), new TimeSpan(0, 9, 53, 0, 0), new Guid("a0000000-0000-0000-0000-000500000011"), new DateTime(2026, 3, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 15, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500120000"), new TimeSpan(0, 13, 39, 0, 0), new TimeSpan(0, 11, 25, 0, 0), new Guid("a0000000-0000-0000-0000-000500000012"), new DateTime(2026, 3, 25, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 14, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500120001"), new TimeSpan(0, 16, 57, 0, 0), new TimeSpan(0, 13, 49, 0, 0), new Guid("a0000000-0000-0000-0000-000500000012"), new DateTime(2026, 3, 25, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 8, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500120002"), new TimeSpan(0, 18, 26, 0, 0), new TimeSpan(0, 17, 55, 0, 0), new Guid("a0000000-0000-0000-0000-000500000012"), new DateTime(2026, 3, 25, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 31, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500130000"), new TimeSpan(0, 12, 25, 0, 0), new TimeSpan(0, 11, 18, 0, 0), new Guid("a0000000-0000-0000-0000-000500000013"), new DateTime(2026, 3, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 7, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500140000"), new TimeSpan(0, 12, 3, 0, 0), new TimeSpan(0, 10, 37, 0, 0), new Guid("a0000000-0000-0000-0000-000500000014"), new DateTime(2026, 3, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 26, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500180000"), new TimeSpan(0, 12, 5, 0, 0), new TimeSpan(0, 8, 59, 0, 0), new Guid("a0000000-0000-0000-0000-000500000018"), new DateTime(2026, 3, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 6, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500180001"), new TimeSpan(0, 12, 43, 0, 0), new TimeSpan(0, 12, 18, 0, 0), new Guid("a0000000-0000-0000-0000-000500000018"), new DateTime(2026, 3, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 25, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500180002"), new TimeSpan(0, 13, 44, 0, 0), new TimeSpan(0, 13, 19, 0, 0), new Guid("a0000000-0000-0000-0000-000500000018"), new DateTime(2026, 3, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 25, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500180003"), new TimeSpan(0, 16, 1, 0, 0), new TimeSpan(0, 14, 5, 0, 0), new Guid("a0000000-0000-0000-0000-000500000018"), new DateTime(2026, 3, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 56, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500190000"), new TimeSpan(0, 12, 50, 0, 0), new TimeSpan(0, 11, 4, 0, 0), new Guid("a0000000-0000-0000-0000-000500000019"), new DateTime(2026, 3, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 46, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500190001"), new TimeSpan(0, 15, 44, 0, 0), new TimeSpan(0, 13, 38, 0, 0), new Guid("a0000000-0000-0000-0000-000500000019"), new DateTime(2026, 3, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 6, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500190002"), new TimeSpan(0, 18, 10, 0, 0), new TimeSpan(0, 16, 38, 0, 0), new Guid("a0000000-0000-0000-0000-000500000019"), new DateTime(2026, 3, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 32, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500200000"), new TimeSpan(0, 10, 39, 0, 0), new TimeSpan(0, 9, 40, 0, 0), new Guid("a0000000-0000-0000-0000-000500000020"), new DateTime(2026, 3, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 59, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500200001"), new TimeSpan(0, 12, 46, 0, 0), new TimeSpan(0, 11, 31, 0, 0), new Guid("a0000000-0000-0000-0000-000500000020"), new DateTime(2026, 3, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 15, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500200002"), new TimeSpan(0, 14, 29, 0, 0), new TimeSpan(0, 12, 59, 0, 0), new Guid("a0000000-0000-0000-0000-000500000020"), new DateTime(2026, 3, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 30, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500200003"), new TimeSpan(0, 15, 7, 0, 0), new TimeSpan(0, 14, 39, 0, 0), new Guid("a0000000-0000-0000-0000-000500000020"), new DateTime(2026, 3, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 28, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500210000"), new TimeSpan(0, 12, 17, 0, 0), new TimeSpan(0, 11, 9, 0, 0), new Guid("a0000000-0000-0000-0000-000500000021"), new DateTime(2026, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 8, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500210001"), new TimeSpan(0, 15, 24, 0, 0), new TimeSpan(0, 12, 24, 0, 0), new Guid("a0000000-0000-0000-0000-000500000021"), new DateTime(2026, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 0, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500210002"), new TimeSpan(0, 16, 56, 0, 0), new TimeSpan(0, 16, 12, 0, 0), new Guid("a0000000-0000-0000-0000-000500000021"), new DateTime(2026, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 44, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500210003"), new TimeSpan(0, 19, 5, 0, 0), new TimeSpan(0, 17, 9, 0, 0), new Guid("a0000000-0000-0000-0000-000500000021"), new DateTime(2026, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 56, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500210004"), new TimeSpan(0, 19, 53, 0, 0), new TimeSpan(0, 19, 16, 0, 0), new Guid("a0000000-0000-0000-0000-000500000021"), new DateTime(2026, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 37, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500220000"), new TimeSpan(0, 12, 14, 0, 0), new TimeSpan(0, 9, 8, 0, 0), new Guid("a0000000-0000-0000-0000-000500000022"), new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 6, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500220001"), new TimeSpan(0, 16, 24, 0, 0), new TimeSpan(0, 13, 12, 0, 0), new Guid("a0000000-0000-0000-0000-000500000022"), new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 12, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500220002"), new TimeSpan(0, 17, 31, 0, 0), new TimeSpan(0, 16, 52, 0, 0), new Guid("a0000000-0000-0000-0000-000500000022"), new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 39, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500250000"), new TimeSpan(0, 12, 11, 0, 0), new TimeSpan(0, 10, 52, 0, 0), new Guid("a0000000-0000-0000-0000-000500000025"), new DateTime(2026, 3, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 19, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500250001"), new TimeSpan(0, 14, 57, 0, 0), new TimeSpan(0, 12, 30, 0, 0), new Guid("a0000000-0000-0000-0000-000500000025"), new DateTime(2026, 3, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 27, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500260000"), new TimeSpan(0, 11, 31, 0, 0), new TimeSpan(0, 10, 1, 0, 0), new Guid("a0000000-0000-0000-0000-000500000026"), new DateTime(2026, 3, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 30, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500260001"), new TimeSpan(0, 13, 34, 0, 0), new TimeSpan(0, 12, 2, 0, 0), new Guid("a0000000-0000-0000-0000-000500000026"), new DateTime(2026, 3, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 32, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500260002"), new TimeSpan(0, 15, 19, 0, 0), new TimeSpan(0, 14, 12, 0, 0), new Guid("a0000000-0000-0000-0000-000500000026"), new DateTime(2026, 3, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 7, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500260003"), new TimeSpan(0, 16, 12, 0, 0), new TimeSpan(0, 15, 28, 0, 0), new Guid("a0000000-0000-0000-0000-000500000026"), new DateTime(2026, 3, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 44, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500260004"), new TimeSpan(0, 17, 55, 0, 0), new TimeSpan(0, 16, 20, 0, 0), new Guid("a0000000-0000-0000-0000-000500000026"), new DateTime(2026, 3, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 35, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500270000"), new TimeSpan(0, 13, 31, 0, 0), new TimeSpan(0, 10, 38, 0, 0), new Guid("a0000000-0000-0000-0000-000500000027"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 53, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500270001"), new TimeSpan(0, 14, 15, 0, 0), new TimeSpan(0, 13, 39, 0, 0), new Guid("a0000000-0000-0000-0000-000500000027"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 36, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500270002"), new TimeSpan(0, 16, 4, 0, 0), new TimeSpan(0, 15, 0, 0, 0), new Guid("a0000000-0000-0000-0000-000500000027"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 4, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500270003"), new TimeSpan(0, 19, 17, 0, 0), new TimeSpan(0, 16, 27, 0, 0), new Guid("a0000000-0000-0000-0000-000500000027"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 50, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500280000"), new TimeSpan(0, 10, 58, 0, 0), new TimeSpan(0, 9, 19, 0, 0), new Guid("a0000000-0000-0000-0000-000500000028"), new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 39, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500280001"), new TimeSpan(0, 11, 54, 0, 0), new TimeSpan(0, 11, 32, 0, 0), new Guid("a0000000-0000-0000-0000-000500000028"), new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 22, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500280002"), new TimeSpan(0, 14, 38, 0, 0), new TimeSpan(0, 12, 36, 0, 0), new Guid("a0000000-0000-0000-0000-000500000028"), new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 2, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500280003"), new TimeSpan(0, 15, 31, 0, 0), new TimeSpan(0, 14, 58, 0, 0), new Guid("a0000000-0000-0000-0000-000500000028"), new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 33, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500290000"), new TimeSpan(0, 11, 8, 0, 0), new TimeSpan(0, 9, 23, 0, 0), new Guid("a0000000-0000-0000-0000-000500000029"), new DateTime(2026, 3, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 45, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500290001"), new TimeSpan(0, 14, 4, 0, 0), new TimeSpan(0, 11, 47, 0, 0), new Guid("a0000000-0000-0000-0000-000500000029"), new DateTime(2026, 3, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 17, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500320000"), new TimeSpan(0, 13, 45, 0, 0), new TimeSpan(0, 10, 51, 0, 0), new Guid("a0000000-0000-0000-0000-000500000032"), new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 54, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500330000"), new TimeSpan(0, 12, 52, 0, 0), new TimeSpan(0, 11, 5, 0, 0), new Guid("a0000000-0000-0000-0000-000500000033"), new DateTime(2026, 3, 4, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 47, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500330001"), new TimeSpan(0, 16, 26, 0, 0), new TimeSpan(0, 13, 32, 0, 0), new Guid("a0000000-0000-0000-0000-000500000033"), new DateTime(2026, 3, 4, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 54, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500330002"), new TimeSpan(0, 19, 33, 0, 0), new TimeSpan(0, 17, 1, 0, 0), new Guid("a0000000-0000-0000-0000-000500000033"), new DateTime(2026, 3, 4, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 32, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500330003"), new TimeSpan(0, 19, 43, 0, 0), new TimeSpan(0, 19, 38, 0, 0), new Guid("a0000000-0000-0000-0000-000500000033"), new DateTime(2026, 3, 4, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 5, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500340000"), new TimeSpan(0, 11, 5, 0, 0), new TimeSpan(0, 9, 52, 0, 0), new Guid("a0000000-0000-0000-0000-000500000034"), new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 13, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500350000"), new TimeSpan(0, 12, 39, 0, 0), new TimeSpan(0, 10, 10, 0, 0), new Guid("a0000000-0000-0000-0000-000500000035"), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 29, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500350001"), new TimeSpan(0, 15, 5, 0, 0), new TimeSpan(0, 12, 50, 0, 0), new Guid("a0000000-0000-0000-0000-000500000035"), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 15, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500350002"), new TimeSpan(0, 17, 24, 0, 0), new TimeSpan(0, 16, 3, 0, 0), new Guid("a0000000-0000-0000-0000-000500000035"), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 21, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500350003"), new TimeSpan(0, 18, 26, 0, 0), new TimeSpan(0, 17, 36, 0, 0), new Guid("a0000000-0000-0000-0000-000500000035"), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 50, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500390000"), new TimeSpan(0, 10, 8, 0, 0), new TimeSpan(0, 9, 28, 0, 0), new Guid("a0000000-0000-0000-0000-000500000039"), new DateTime(2026, 2, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 40, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500390001"), new TimeSpan(0, 11, 49, 0, 0), new TimeSpan(0, 11, 6, 0, 0), new Guid("a0000000-0000-0000-0000-000500000039"), new DateTime(2026, 2, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 43, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500400000"), new TimeSpan(0, 10, 11, 0, 0), new TimeSpan(0, 8, 41, 0, 0), new Guid("a0000000-0000-0000-0000-000500000040"), new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 30, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500400001"), new TimeSpan(0, 11, 14, 0, 0), new TimeSpan(0, 10, 25, 0, 0), new Guid("a0000000-0000-0000-0000-000500000040"), new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 49, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500410000"), new TimeSpan(0, 13, 31, 0, 0), new TimeSpan(0, 11, 28, 0, 0), new Guid("a0000000-0000-0000-0000-000500000041"), new DateTime(2026, 2, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 3, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500410001"), new TimeSpan(0, 14, 34, 0, 0), new TimeSpan(0, 13, 54, 0, 0), new Guid("a0000000-0000-0000-0000-000500000041"), new DateTime(2026, 2, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 40, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500410002"), new TimeSpan(0, 16, 50, 0, 0), new TimeSpan(0, 14, 55, 0, 0), new Guid("a0000000-0000-0000-0000-000500000041"), new DateTime(2026, 2, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 55, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500410003"), new TimeSpan(0, 18, 37, 0, 0), new TimeSpan(0, 17, 29, 0, 0), new Guid("a0000000-0000-0000-0000-000500000041"), new DateTime(2026, 2, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 8, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500410004"), new TimeSpan(0, 18, 59, 0, 0), new TimeSpan(0, 18, 44, 0, 0), new Guid("a0000000-0000-0000-0000-000500000041"), new DateTime(2026, 2, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 15, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500430000"), new TimeSpan(0, 11, 47, 0, 0), new TimeSpan(0, 10, 43, 0, 0), new Guid("a0000000-0000-0000-0000-000500000043"), new DateTime(2026, 2, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 4, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500460000"), new TimeSpan(0, 9, 54, 0, 0), new TimeSpan(0, 8, 51, 0, 0), new Guid("a0000000-0000-0000-0000-000500000046"), new DateTime(2026, 2, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 3, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500460001"), new TimeSpan(0, 12, 5, 0, 0), new TimeSpan(0, 10, 46, 0, 0), new Guid("a0000000-0000-0000-0000-000500000046"), new DateTime(2026, 2, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 19, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500470000"), new TimeSpan(0, 13, 16, 0, 0), new TimeSpan(0, 10, 53, 0, 0), new Guid("a0000000-0000-0000-0000-000500000047"), new DateTime(2026, 2, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 23, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500470001"), new TimeSpan(0, 15, 5, 0, 0), new TimeSpan(0, 13, 43, 0, 0), new Guid("a0000000-0000-0000-0000-000500000047"), new DateTime(2026, 2, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 22, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500480000"), new TimeSpan(0, 12, 11, 0, 0), new TimeSpan(0, 10, 24, 0, 0), new Guid("a0000000-0000-0000-0000-000500000048"), new DateTime(2026, 2, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 47, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500480001"), new TimeSpan(0, 15, 18, 0, 0), new TimeSpan(0, 12, 34, 0, 0), new Guid("a0000000-0000-0000-0000-000500000048"), new DateTime(2026, 2, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 44, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500480002"), new TimeSpan(0, 18, 22, 0, 0), new TimeSpan(0, 15, 47, 0, 0), new Guid("a0000000-0000-0000-0000-000500000048"), new DateTime(2026, 2, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 35, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500490000"), new TimeSpan(0, 14, 28, 0, 0), new TimeSpan(0, 11, 16, 0, 0), new Guid("a0000000-0000-0000-0000-000500000049"), new DateTime(2026, 2, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 12, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500490001"), new TimeSpan(0, 17, 24, 0, 0), new TimeSpan(0, 15, 9, 0, 0), new Guid("a0000000-0000-0000-0000-000500000049"), new DateTime(2026, 2, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 15, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500500000"), new TimeSpan(0, 11, 56, 0, 0), new TimeSpan(0, 10, 29, 0, 0), new Guid("a0000000-0000-0000-0000-000500000050"), new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 27, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500500001"), new TimeSpan(0, 14, 5, 0, 0), new TimeSpan(0, 12, 13, 0, 0), new Guid("a0000000-0000-0000-0000-000500000050"), new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 52, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500500002"), new TimeSpan(0, 17, 32, 0, 0), new TimeSpan(0, 14, 17, 0, 0), new Guid("a0000000-0000-0000-0000-000500000050"), new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 15, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500530000"), new TimeSpan(0, 13, 23, 0, 0), new TimeSpan(0, 11, 5, 0, 0), new Guid("a0000000-0000-0000-0000-000500000053"), new DateTime(2026, 2, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 18, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500530001"), new TimeSpan(0, 15, 42, 0, 0), new TimeSpan(0, 13, 53, 0, 0), new Guid("a0000000-0000-0000-0000-000500000053"), new DateTime(2026, 2, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 49, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500530002"), new TimeSpan(0, 17, 59, 0, 0), new TimeSpan(0, 16, 22, 0, 0), new Guid("a0000000-0000-0000-0000-000500000053"), new DateTime(2026, 2, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 37, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500540000"), new TimeSpan(0, 12, 27, 0, 0), new TimeSpan(0, 10, 30, 0, 0), new Guid("a0000000-0000-0000-0000-000500000054"), new DateTime(2026, 2, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 57, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500550000"), new TimeSpan(0, 12, 43, 0, 0), new TimeSpan(0, 10, 16, 0, 0), new Guid("a0000000-0000-0000-0000-000500000055"), new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 27, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500550001"), new TimeSpan(0, 15, 17, 0, 0), new TimeSpan(0, 12, 54, 0, 0), new Guid("a0000000-0000-0000-0000-000500000055"), new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 23, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500550002"), new TimeSpan(0, 17, 50, 0, 0), new TimeSpan(0, 15, 25, 0, 0), new Guid("a0000000-0000-0000-0000-000500000055"), new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 25, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500570000"), new TimeSpan(0, 13, 37, 0, 0), new TimeSpan(0, 11, 14, 0, 0), new Guid("a0000000-0000-0000-0000-000500000057"), new DateTime(2026, 2, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 23, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500570001"), new TimeSpan(0, 15, 36, 0, 0), new TimeSpan(0, 14, 20, 0, 0), new Guid("a0000000-0000-0000-0000-000500000057"), new DateTime(2026, 2, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 16, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500570002"), new TimeSpan(0, 16, 52, 0, 0), new TimeSpan(0, 15, 59, 0, 0), new Guid("a0000000-0000-0000-0000-000500000057"), new DateTime(2026, 2, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 53, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500600000"), new TimeSpan(0, 9, 54, 0, 0), new TimeSpan(0, 9, 11, 0, 0), new Guid("a0000000-0000-0000-0000-000500000060"), new DateTime(2026, 2, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 43, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500600001"), new TimeSpan(0, 10, 40, 0, 0), new TimeSpan(0, 10, 10, 0, 0), new Guid("a0000000-0000-0000-0000-000500000060"), new DateTime(2026, 2, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 30, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500600002"), new TimeSpan(0, 13, 59, 0, 0), new TimeSpan(0, 11, 10, 0, 0), new Guid("a0000000-0000-0000-0000-000500000060"), new DateTime(2026, 2, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 49, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000500600003"), new TimeSpan(0, 16, 52, 0, 0), new TimeSpan(0, 14, 5, 0, 0), new Guid("a0000000-0000-0000-0000-000500000060"), new DateTime(2026, 2, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 47, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("b0000000-0000-0000-0000-000600010000"), new TimeSpan(0, 14, 18, 0, 0), new TimeSpan(0, 11, 32, 0, 0), new Guid("a0000000-0000-0000-0000-000600000001"), new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 46, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600010001"), new TimeSpan(0, 16, 12, 0, 0), new TimeSpan(0, 15, 0, 0, 0), new Guid("a0000000-0000-0000-0000-000600000001"), new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 12, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600010002"), new TimeSpan(0, 19, 5, 0, 0), new TimeSpan(0, 17, 0, 0, 0), new Guid("a0000000-0000-0000-0000-000600000001"), new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 5, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600040000"), new TimeSpan(0, 12, 12, 0, 0), new TimeSpan(0, 11, 29, 0, 0), new Guid("a0000000-0000-0000-0000-000600000004"), new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 43, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600040001"), new TimeSpan(0, 13, 1, 0, 0), new TimeSpan(0, 12, 18, 0, 0), new Guid("a0000000-0000-0000-0000-000600000004"), new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 43, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600060000"), new TimeSpan(0, 11, 37, 0, 0), new TimeSpan(0, 10, 6, 0, 0), new Guid("a0000000-0000-0000-0000-000600000006"), new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 31, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600070000"), new TimeSpan(0, 10, 53, 0, 0), new TimeSpan(0, 8, 53, 0, 0), new Guid("a0000000-0000-0000-0000-000600000007"), new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 0, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600070001"), new TimeSpan(0, 12, 49, 0, 0), new TimeSpan(0, 11, 44, 0, 0), new Guid("a0000000-0000-0000-0000-000600000007"), new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 5, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600070002"), new TimeSpan(0, 14, 28, 0, 0), new TimeSpan(0, 13, 31, 0, 0), new Guid("a0000000-0000-0000-0000-000600000007"), new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 57, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600080000"), new TimeSpan(0, 12, 9, 0, 0), new TimeSpan(0, 8, 52, 0, 0), new Guid("a0000000-0000-0000-0000-000600000008"), new DateTime(2026, 3, 29, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 17, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600110000"), new TimeSpan(0, 13, 23, 0, 0), new TimeSpan(0, 10, 18, 0, 0), new Guid("a0000000-0000-0000-0000-000600000011"), new DateTime(2026, 3, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 5, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600110001"), new TimeSpan(0, 16, 36, 0, 0), new TimeSpan(0, 14, 16, 0, 0), new Guid("a0000000-0000-0000-0000-000600000011"), new DateTime(2026, 3, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 20, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600110002"), new TimeSpan(0, 18, 1, 0, 0), new TimeSpan(0, 17, 31, 0, 0), new Guid("a0000000-0000-0000-0000-000600000011"), new DateTime(2026, 3, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 30, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600110003"), new TimeSpan(0, 18, 43, 0, 0), new TimeSpan(0, 18, 40, 0, 0), new Guid("a0000000-0000-0000-0000-000600000011"), new DateTime(2026, 3, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 3, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600120000"), new TimeSpan(0, 12, 34, 0, 0), new TimeSpan(0, 9, 57, 0, 0), new Guid("a0000000-0000-0000-0000-000600000012"), new DateTime(2026, 3, 25, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 37, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600120001"), new TimeSpan(0, 14, 59, 0, 0), new TimeSpan(0, 13, 8, 0, 0), new Guid("a0000000-0000-0000-0000-000600000012"), new DateTime(2026, 3, 25, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 51, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600130000"), new TimeSpan(0, 13, 26, 0, 0), new TimeSpan(0, 11, 12, 0, 0), new Guid("a0000000-0000-0000-0000-000600000013"), new DateTime(2026, 3, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 14, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600130001"), new TimeSpan(0, 16, 31, 0, 0), new TimeSpan(0, 13, 34, 0, 0), new Guid("a0000000-0000-0000-0000-000600000013"), new DateTime(2026, 3, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 57, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600130002"), new TimeSpan(0, 17, 54, 0, 0), new TimeSpan(0, 17, 30, 0, 0), new Guid("a0000000-0000-0000-0000-000600000013"), new DateTime(2026, 3, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 24, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600130003"), new TimeSpan(0, 19, 43, 0, 0), new TimeSpan(0, 18, 14, 0, 0), new Guid("a0000000-0000-0000-0000-000600000013"), new DateTime(2026, 3, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 29, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600140000"), new TimeSpan(0, 11, 51, 0, 0), new TimeSpan(0, 10, 20, 0, 0), new Guid("a0000000-0000-0000-0000-000600000014"), new DateTime(2026, 3, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 31, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600140001"), new TimeSpan(0, 12, 39, 0, 0), new TimeSpan(0, 11, 56, 0, 0), new Guid("a0000000-0000-0000-0000-000600000014"), new DateTime(2026, 3, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 43, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600180000"), new TimeSpan(0, 11, 32, 0, 0), new TimeSpan(0, 9, 40, 0, 0), new Guid("a0000000-0000-0000-0000-000600000018"), new DateTime(2026, 3, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 52, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600180001"), new TimeSpan(0, 14, 23, 0, 0), new TimeSpan(0, 12, 17, 0, 0), new Guid("a0000000-0000-0000-0000-000600000018"), new DateTime(2026, 3, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 6, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600180002"), new TimeSpan(0, 16, 38, 0, 0), new TimeSpan(0, 15, 17, 0, 0), new Guid("a0000000-0000-0000-0000-000600000018"), new DateTime(2026, 3, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 21, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600190000"), new TimeSpan(0, 13, 58, 0, 0), new TimeSpan(0, 11, 21, 0, 0), new Guid("a0000000-0000-0000-0000-000600000019"), new DateTime(2026, 3, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 37, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600190001"), new TimeSpan(0, 16, 8, 0, 0), new TimeSpan(0, 14, 37, 0, 0), new Guid("a0000000-0000-0000-0000-000600000019"), new DateTime(2026, 3, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 31, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600190002"), new TimeSpan(0, 18, 14, 0, 0), new TimeSpan(0, 16, 32, 0, 0), new Guid("a0000000-0000-0000-0000-000600000019"), new DateTime(2026, 3, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 42, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600200000"), new TimeSpan(0, 12, 0, 0, 0), new TimeSpan(0, 11, 15, 0, 0), new Guid("a0000000-0000-0000-0000-000600000020"), new DateTime(2026, 3, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 45, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600210000"), new TimeSpan(0, 11, 4, 0, 0), new TimeSpan(0, 9, 39, 0, 0), new Guid("a0000000-0000-0000-0000-000600000021"), new DateTime(2026, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 25, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600210001"), new TimeSpan(0, 11, 52, 0, 0), new TimeSpan(0, 11, 27, 0, 0), new Guid("a0000000-0000-0000-0000-000600000021"), new DateTime(2026, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 25, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600210002"), new TimeSpan(0, 13, 47, 0, 0), new TimeSpan(0, 12, 30, 0, 0), new Guid("a0000000-0000-0000-0000-000600000021"), new DateTime(2026, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 17, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600210003"), new TimeSpan(0, 16, 56, 0, 0), new TimeSpan(0, 14, 12, 0, 0), new Guid("a0000000-0000-0000-0000-000600000021"), new DateTime(2026, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 44, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600220000"), new TimeSpan(0, 10, 49, 0, 0), new TimeSpan(0, 9, 58, 0, 0), new Guid("a0000000-0000-0000-0000-000600000022"), new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 51, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600220001"), new TimeSpan(0, 13, 8, 0, 0), new TimeSpan(0, 11, 16, 0, 0), new Guid("a0000000-0000-0000-0000-000600000022"), new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 52, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600220002"), new TimeSpan(0, 14, 35, 0, 0), new TimeSpan(0, 13, 29, 0, 0), new Guid("a0000000-0000-0000-0000-000600000022"), new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 6, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600220003"), new TimeSpan(0, 17, 19, 0, 0), new TimeSpan(0, 15, 28, 0, 0), new Guid("a0000000-0000-0000-0000-000600000022"), new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 51, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600220004"), new TimeSpan(0, 18, 51, 0, 0), new TimeSpan(0, 18, 18, 0, 0), new Guid("a0000000-0000-0000-0000-000600000022"), new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 33, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600250000"), new TimeSpan(0, 13, 13, 0, 0), new TimeSpan(0, 10, 16, 0, 0), new Guid("a0000000-0000-0000-0000-000600000025"), new DateTime(2026, 3, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 57, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600250001"), new TimeSpan(0, 14, 58, 0, 0), new TimeSpan(0, 13, 41, 0, 0), new Guid("a0000000-0000-0000-0000-000600000025"), new DateTime(2026, 3, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 17, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600250002"), new TimeSpan(0, 16, 6, 0, 0), new TimeSpan(0, 15, 13, 0, 0), new Guid("a0000000-0000-0000-0000-000600000025"), new DateTime(2026, 3, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 53, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600250003"), new TimeSpan(0, 17, 3, 0, 0), new TimeSpan(0, 16, 33, 0, 0), new Guid("a0000000-0000-0000-0000-000600000025"), new DateTime(2026, 3, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 30, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600270000"), new TimeSpan(0, 10, 21, 0, 0), new TimeSpan(0, 9, 14, 0, 0), new Guid("a0000000-0000-0000-0000-000600000027"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 7, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600270001"), new TimeSpan(0, 12, 43, 0, 0), new TimeSpan(0, 10, 41, 0, 0), new Guid("a0000000-0000-0000-0000-000600000027"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 2, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600270002"), new TimeSpan(0, 16, 31, 0, 0), new TimeSpan(0, 13, 28, 0, 0), new Guid("a0000000-0000-0000-0000-000600000027"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 3, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600280000"), new TimeSpan(0, 13, 50, 0, 0), new TimeSpan(0, 10, 50, 0, 0), new Guid("a0000000-0000-0000-0000-000600000028"), new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 0, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600280001"), new TimeSpan(0, 16, 43, 0, 0), new TimeSpan(0, 14, 8, 0, 0), new Guid("a0000000-0000-0000-0000-000600000028"), new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 35, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600290000"), new TimeSpan(0, 12, 16, 0, 0), new TimeSpan(0, 9, 22, 0, 0), new Guid("a0000000-0000-0000-0000-000600000029"), new DateTime(2026, 3, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 54, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600290001"), new TimeSpan(0, 15, 35, 0, 0), new TimeSpan(0, 12, 24, 0, 0), new Guid("a0000000-0000-0000-0000-000600000029"), new DateTime(2026, 3, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 11, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600290002"), new TimeSpan(0, 16, 42, 0, 0), new TimeSpan(0, 15, 57, 0, 0), new Guid("a0000000-0000-0000-0000-000600000029"), new DateTime(2026, 3, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 45, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600320000"), new TimeSpan(0, 10, 45, 0, 0), new TimeSpan(0, 10, 9, 0, 0), new Guid("a0000000-0000-0000-0000-000600000032"), new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 36, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600320001"), new TimeSpan(0, 13, 4, 0, 0), new TimeSpan(0, 11, 19, 0, 0), new Guid("a0000000-0000-0000-0000-000600000032"), new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 45, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600320002"), new TimeSpan(0, 16, 11, 0, 0), new TimeSpan(0, 13, 35, 0, 0), new Guid("a0000000-0000-0000-0000-000600000032"), new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 36, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600350000"), new TimeSpan(0, 11, 41, 0, 0), new TimeSpan(0, 10, 40, 0, 0), new Guid("a0000000-0000-0000-0000-000600000035"), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 1, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600350001"), new TimeSpan(0, 13, 34, 0, 0), new TimeSpan(0, 12, 14, 0, 0), new Guid("a0000000-0000-0000-0000-000600000035"), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 20, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600350002"), new TimeSpan(0, 15, 12, 0, 0), new TimeSpan(0, 14, 4, 0, 0), new Guid("a0000000-0000-0000-0000-000600000035"), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 8, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600350003"), new TimeSpan(0, 17, 15, 0, 0), new TimeSpan(0, 16, 1, 0, 0), new Guid("a0000000-0000-0000-0000-000600000035"), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 14, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600350004"), new TimeSpan(0, 18, 14, 0, 0), new TimeSpan(0, 17, 46, 0, 0), new Guid("a0000000-0000-0000-0000-000600000035"), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 28, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600360000"), new TimeSpan(0, 13, 38, 0, 0), new TimeSpan(0, 10, 42, 0, 0), new Guid("a0000000-0000-0000-0000-000600000036"), new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 56, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600360001"), new TimeSpan(0, 16, 25, 0, 0), new TimeSpan(0, 13, 50, 0, 0), new Guid("a0000000-0000-0000-0000-000600000036"), new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 35, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600360002"), new TimeSpan(0, 19, 29, 0, 0), new TimeSpan(0, 17, 13, 0, 0), new Guid("a0000000-0000-0000-0000-000600000036"), new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 16, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600390000"), new TimeSpan(0, 10, 30, 0, 0), new TimeSpan(0, 9, 28, 0, 0), new Guid("a0000000-0000-0000-0000-000600000039"), new DateTime(2026, 2, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 2, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600410000"), new TimeSpan(0, 10, 0, 0, 0), new TimeSpan(0, 8, 34, 0, 0), new Guid("a0000000-0000-0000-0000-000600000041"), new DateTime(2026, 2, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 26, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600410001"), new TimeSpan(0, 12, 29, 0, 0), new TimeSpan(0, 10, 50, 0, 0), new Guid("a0000000-0000-0000-0000-000600000041"), new DateTime(2026, 2, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 39, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600410002"), new TimeSpan(0, 14, 41, 0, 0), new TimeSpan(0, 12, 52, 0, 0), new Guid("a0000000-0000-0000-0000-000600000041"), new DateTime(2026, 2, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 49, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600420000"), new TimeSpan(0, 12, 23, 0, 0), new TimeSpan(0, 11, 37, 0, 0), new Guid("a0000000-0000-0000-0000-000600000042"), new DateTime(2026, 2, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 46, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600420001"), new TimeSpan(0, 14, 40, 0, 0), new TimeSpan(0, 12, 47, 0, 0), new Guid("a0000000-0000-0000-0000-000600000042"), new DateTime(2026, 2, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 53, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600430000"), new TimeSpan(0, 12, 8, 0, 0), new TimeSpan(0, 9, 23, 0, 0), new Guid("a0000000-0000-0000-0000-000600000043"), new DateTime(2026, 2, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 45, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600430001"), new TimeSpan(0, 14, 37, 0, 0), new TimeSpan(0, 12, 37, 0, 0), new Guid("a0000000-0000-0000-0000-000600000043"), new DateTime(2026, 2, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 0, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600430002"), new TimeSpan(0, 16, 13, 0, 0), new TimeSpan(0, 15, 30, 0, 0), new Guid("a0000000-0000-0000-0000-000600000043"), new DateTime(2026, 2, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 43, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600430003"), new TimeSpan(0, 16, 56, 0, 0), new TimeSpan(0, 16, 44, 0, 0), new Guid("a0000000-0000-0000-0000-000600000043"), new DateTime(2026, 2, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 12, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600460000"), new TimeSpan(0, 11, 10, 0, 0), new TimeSpan(0, 9, 41, 0, 0), new Guid("a0000000-0000-0000-0000-000600000046"), new DateTime(2026, 2, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 29, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600470000"), new TimeSpan(0, 11, 55, 0, 0), new TimeSpan(0, 9, 10, 0, 0), new Guid("a0000000-0000-0000-0000-000600000047"), new DateTime(2026, 2, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 45, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600470001"), new TimeSpan(0, 13, 54, 0, 0), new TimeSpan(0, 12, 19, 0, 0), new Guid("a0000000-0000-0000-0000-000600000047"), new DateTime(2026, 2, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 35, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600490000"), new TimeSpan(0, 10, 53, 0, 0), new TimeSpan(0, 9, 20, 0, 0), new Guid("a0000000-0000-0000-0000-000600000049"), new DateTime(2026, 2, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 33, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600490001"), new TimeSpan(0, 14, 53, 0, 0), new TimeSpan(0, 11, 44, 0, 0), new Guid("a0000000-0000-0000-0000-000600000049"), new DateTime(2026, 2, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 9, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600490002"), new TimeSpan(0, 17, 15, 0, 0), new TimeSpan(0, 15, 8, 0, 0), new Guid("a0000000-0000-0000-0000-000600000049"), new DateTime(2026, 2, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 7, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600490003"), new TimeSpan(0, 18, 12, 0, 0), new TimeSpan(0, 17, 53, 0, 0), new Guid("a0000000-0000-0000-0000-000600000049"), new DateTime(2026, 2, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 19, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600500000"), new TimeSpan(0, 12, 23, 0, 0), new TimeSpan(0, 10, 48, 0, 0), new Guid("a0000000-0000-0000-0000-000600000050"), new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 35, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600500001"), new TimeSpan(0, 15, 31, 0, 0), new TimeSpan(0, 12, 50, 0, 0), new Guid("a0000000-0000-0000-0000-000600000050"), new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 41, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600530000"), new TimeSpan(0, 13, 23, 0, 0), new TimeSpan(0, 11, 7, 0, 0), new Guid("a0000000-0000-0000-0000-000600000053"), new DateTime(2026, 2, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 16, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600540000"), new TimeSpan(0, 9, 35, 0, 0), new TimeSpan(0, 8, 52, 0, 0), new Guid("a0000000-0000-0000-0000-000600000054"), new DateTime(2026, 2, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 43, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600540001"), new TimeSpan(0, 13, 6, 0, 0), new TimeSpan(0, 9, 54, 0, 0), new Guid("a0000000-0000-0000-0000-000600000054"), new DateTime(2026, 2, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 12, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600540002"), new TimeSpan(0, 14, 19, 0, 0), new TimeSpan(0, 13, 12, 0, 0), new Guid("a0000000-0000-0000-0000-000600000054"), new DateTime(2026, 2, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 7, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600540003"), new TimeSpan(0, 16, 58, 0, 0), new TimeSpan(0, 15, 4, 0, 0), new Guid("a0000000-0000-0000-0000-000600000054"), new DateTime(2026, 2, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 54, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600550000"), new TimeSpan(0, 11, 21, 0, 0), new TimeSpan(0, 8, 50, 0, 0), new Guid("a0000000-0000-0000-0000-000600000055"), new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 31, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600570000"), new TimeSpan(0, 10, 4, 0, 0), new TimeSpan(0, 9, 32, 0, 0), new Guid("a0000000-0000-0000-0000-000600000057"), new DateTime(2026, 2, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 32, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600570001"), new TimeSpan(0, 12, 15, 0, 0), new TimeSpan(0, 11, 1, 0, 0), new Guid("a0000000-0000-0000-0000-000600000057"), new DateTime(2026, 2, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 14, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600570002"), new TimeSpan(0, 14, 3, 0, 0), new TimeSpan(0, 13, 1, 0, 0), new Guid("a0000000-0000-0000-0000-000600000057"), new DateTime(2026, 2, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 2, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000600570003"), new TimeSpan(0, 15, 19, 0, 0), new TimeSpan(0, 14, 53, 0, 0), new Guid("a0000000-0000-0000-0000-000600000057"), new DateTime(2026, 2, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 26, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("99999999-9999-9999-9999-999999999999") },
                    { new Guid("b0000000-0000-0000-0000-000700000000"), new TimeSpan(0, 11, 15, 0, 0), new TimeSpan(0, 9, 32, 0, 0), new Guid("a0000000-0000-0000-0000-000700000000"), new DateTime(2026, 4, 6, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 43, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700000001"), new TimeSpan(0, 12, 25, 0, 0), new TimeSpan(0, 11, 26, 0, 0), new Guid("a0000000-0000-0000-0000-000700000000"), new DateTime(2026, 4, 6, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 59, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700000002"), new TimeSpan(0, 15, 42, 0, 0), new TimeSpan(0, 12, 33, 0, 0), new Guid("a0000000-0000-0000-0000-000700000000"), new DateTime(2026, 4, 6, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 9, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700000003"), new TimeSpan(0, 15, 54, 0, 0), new TimeSpan(0, 15, 49, 0, 0), new Guid("a0000000-0000-0000-0000-000700000000"), new DateTime(2026, 4, 6, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 5, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700010000"), new TimeSpan(0, 11, 2, 0, 0), new TimeSpan(0, 9, 45, 0, 0), new Guid("a0000000-0000-0000-0000-000700000001"), new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 17, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700010001"), new TimeSpan(0, 13, 45, 0, 0), new TimeSpan(0, 11, 46, 0, 0), new Guid("a0000000-0000-0000-0000-000700000001"), new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 59, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700040000"), new TimeSpan(0, 12, 38, 0, 0), new TimeSpan(0, 9, 29, 0, 0), new Guid("a0000000-0000-0000-0000-000700000004"), new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 9, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700040001"), new TimeSpan(0, 15, 9, 0, 0), new TimeSpan(0, 13, 31, 0, 0), new Guid("a0000000-0000-0000-0000-000700000004"), new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 38, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700040002"), new TimeSpan(0, 16, 21, 0, 0), new TimeSpan(0, 16, 7, 0, 0), new Guid("a0000000-0000-0000-0000-000700000004"), new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 14, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700050000"), new TimeSpan(0, 12, 5, 0, 0), new TimeSpan(0, 9, 56, 0, 0), new Guid("a0000000-0000-0000-0000-000700000005"), new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 9, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700060000"), new TimeSpan(0, 12, 36, 0, 0), new TimeSpan(0, 9, 22, 0, 0), new Guid("a0000000-0000-0000-0000-000700000006"), new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 14, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700060001"), new TimeSpan(0, 16, 11, 0, 0), new TimeSpan(0, 13, 34, 0, 0), new Guid("a0000000-0000-0000-0000-000700000006"), new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 37, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700070000"), new TimeSpan(0, 10, 40, 0, 0), new TimeSpan(0, 10, 4, 0, 0), new Guid("a0000000-0000-0000-0000-000700000007"), new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 36, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700080000"), new TimeSpan(0, 10, 3, 0, 0), new TimeSpan(0, 8, 56, 0, 0), new Guid("a0000000-0000-0000-0000-000700000008"), new DateTime(2026, 3, 29, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 7, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700080001"), new TimeSpan(0, 11, 38, 0, 0), new TimeSpan(0, 10, 10, 0, 0), new Guid("a0000000-0000-0000-0000-000700000008"), new DateTime(2026, 3, 29, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 28, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700110000"), new TimeSpan(0, 13, 22, 0, 0), new TimeSpan(0, 11, 5, 0, 0), new Guid("a0000000-0000-0000-0000-000700000011"), new DateTime(2026, 3, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 17, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700110001"), new TimeSpan(0, 15, 30, 0, 0), new TimeSpan(0, 14, 20, 0, 0), new Guid("a0000000-0000-0000-0000-000700000011"), new DateTime(2026, 3, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 10, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700110002"), new TimeSpan(0, 17, 1, 0, 0), new TimeSpan(0, 16, 15, 0, 0), new Guid("a0000000-0000-0000-0000-000700000011"), new DateTime(2026, 3, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 46, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700120000"), new TimeSpan(0, 10, 32, 0, 0), new TimeSpan(0, 9, 58, 0, 0), new Guid("a0000000-0000-0000-0000-000700000012"), new DateTime(2026, 3, 25, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 34, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700120001"), new TimeSpan(0, 12, 14, 0, 0), new TimeSpan(0, 11, 25, 0, 0), new Guid("a0000000-0000-0000-0000-000700000012"), new DateTime(2026, 3, 25, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 49, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700120002"), new TimeSpan(0, 15, 54, 0, 0), new TimeSpan(0, 12, 50, 0, 0), new Guid("a0000000-0000-0000-0000-000700000012"), new DateTime(2026, 3, 25, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 4, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700120003"), new TimeSpan(0, 16, 47, 0, 0), new TimeSpan(0, 16, 18, 0, 0), new Guid("a0000000-0000-0000-0000-000700000012"), new DateTime(2026, 3, 25, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 29, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700130000"), new TimeSpan(0, 12, 30, 0, 0), new TimeSpan(0, 9, 50, 0, 0), new Guid("a0000000-0000-0000-0000-000700000013"), new DateTime(2026, 3, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 40, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700140000"), new TimeSpan(0, 12, 55, 0, 0), new TimeSpan(0, 10, 33, 0, 0), new Guid("a0000000-0000-0000-0000-000700000014"), new DateTime(2026, 3, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 22, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700140001"), new TimeSpan(0, 15, 48, 0, 0), new TimeSpan(0, 13, 2, 0, 0), new Guid("a0000000-0000-0000-0000-000700000014"), new DateTime(2026, 3, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 46, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700140002"), new TimeSpan(0, 16, 38, 0, 0), new TimeSpan(0, 16, 11, 0, 0), new Guid("a0000000-0000-0000-0000-000700000014"), new DateTime(2026, 3, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 27, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700140003"), new TimeSpan(0, 17, 6, 0, 0), new TimeSpan(0, 16, 45, 0, 0), new Guid("a0000000-0000-0000-0000-000700000014"), new DateTime(2026, 3, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 21, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700150000"), new TimeSpan(0, 11, 41, 0, 0), new TimeSpan(0, 10, 57, 0, 0), new Guid("a0000000-0000-0000-0000-000700000015"), new DateTime(2026, 3, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 44, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700150001"), new TimeSpan(0, 12, 56, 0, 0), new TimeSpan(0, 12, 21, 0, 0), new Guid("a0000000-0000-0000-0000-000700000015"), new DateTime(2026, 3, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 35, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700150002"), new TimeSpan(0, 14, 26, 0, 0), new TimeSpan(0, 13, 48, 0, 0), new Guid("a0000000-0000-0000-0000-000700000015"), new DateTime(2026, 3, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 38, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700150003"), new TimeSpan(0, 17, 10, 0, 0), new TimeSpan(0, 14, 43, 0, 0), new Guid("a0000000-0000-0000-0000-000700000015"), new DateTime(2026, 3, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 27, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700200000"), new TimeSpan(0, 10, 54, 0, 0), new TimeSpan(0, 9, 53, 0, 0), new Guid("a0000000-0000-0000-0000-000700000020"), new DateTime(2026, 3, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 1, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700200001"), new TimeSpan(0, 13, 9, 0, 0), new TimeSpan(0, 11, 7, 0, 0), new Guid("a0000000-0000-0000-0000-000700000020"), new DateTime(2026, 3, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 2, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700210000"), new TimeSpan(0, 13, 49, 0, 0), new TimeSpan(0, 10, 32, 0, 0), new Guid("a0000000-0000-0000-0000-000700000021"), new DateTime(2026, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 17, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700210001"), new TimeSpan(0, 14, 44, 0, 0), new TimeSpan(0, 13, 59, 0, 0), new Guid("a0000000-0000-0000-0000-000700000021"), new DateTime(2026, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 45, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700250000"), new TimeSpan(0, 8, 52, 0, 0), new TimeSpan(0, 8, 20, 0, 0), new Guid("a0000000-0000-0000-0000-000700000025"), new DateTime(2026, 3, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 32, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700250001"), new TimeSpan(0, 9, 59, 0, 0), new TimeSpan(0, 8, 57, 0, 0), new Guid("a0000000-0000-0000-0000-000700000025"), new DateTime(2026, 3, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 2, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700250002"), new TimeSpan(0, 11, 0, 0, 0), new TimeSpan(0, 10, 9, 0, 0), new Guid("a0000000-0000-0000-0000-000700000025"), new DateTime(2026, 3, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 51, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700260000"), new TimeSpan(0, 10, 3, 0, 0), new TimeSpan(0, 8, 37, 0, 0), new Guid("a0000000-0000-0000-0000-000700000026"), new DateTime(2026, 3, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 26, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700260001"), new TimeSpan(0, 11, 4, 0, 0), new TimeSpan(0, 10, 17, 0, 0), new Guid("a0000000-0000-0000-0000-000700000026"), new DateTime(2026, 3, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 47, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700260002"), new TimeSpan(0, 11, 47, 0, 0), new TimeSpan(0, 11, 21, 0, 0), new Guid("a0000000-0000-0000-0000-000700000026"), new DateTime(2026, 3, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 26, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700270000"), new TimeSpan(0, 13, 22, 0, 0), new TimeSpan(0, 10, 38, 0, 0), new Guid("a0000000-0000-0000-0000-000700000027"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 44, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700270001"), new TimeSpan(0, 14, 25, 0, 0), new TimeSpan(0, 13, 46, 0, 0), new Guid("a0000000-0000-0000-0000-000700000027"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 39, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700280000"), new TimeSpan(0, 11, 27, 0, 0), new TimeSpan(0, 10, 24, 0, 0), new Guid("a0000000-0000-0000-0000-000700000028"), new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 3, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700280001"), new TimeSpan(0, 13, 11, 0, 0), new TimeSpan(0, 12, 5, 0, 0), new Guid("a0000000-0000-0000-0000-000700000028"), new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 6, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700290000"), new TimeSpan(0, 11, 38, 0, 0), new TimeSpan(0, 11, 8, 0, 0), new Guid("a0000000-0000-0000-0000-000700000029"), new DateTime(2026, 3, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 30, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700290001"), new TimeSpan(0, 12, 49, 0, 0), new TimeSpan(0, 11, 48, 0, 0), new Guid("a0000000-0000-0000-0000-000700000029"), new DateTime(2026, 3, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 1, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700290002"), new TimeSpan(0, 14, 39, 0, 0), new TimeSpan(0, 13, 32, 0, 0), new Guid("a0000000-0000-0000-0000-000700000029"), new DateTime(2026, 3, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 7, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700290003"), new TimeSpan(0, 16, 39, 0, 0), new TimeSpan(0, 15, 3, 0, 0), new Guid("a0000000-0000-0000-0000-000700000029"), new DateTime(2026, 3, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 36, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700290004"), new TimeSpan(0, 19, 8, 0, 0), new TimeSpan(0, 16, 49, 0, 0), new Guid("a0000000-0000-0000-0000-000700000029"), new DateTime(2026, 3, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 19, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700320000"), new TimeSpan(0, 11, 16, 0, 0), new TimeSpan(0, 10, 54, 0, 0), new Guid("a0000000-0000-0000-0000-000700000032"), new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 22, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700320001"), new TimeSpan(0, 14, 37, 0, 0), new TimeSpan(0, 11, 40, 0, 0), new Guid("a0000000-0000-0000-0000-000700000032"), new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 57, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700320002"), new TimeSpan(0, 16, 20, 0, 0), new TimeSpan(0, 14, 43, 0, 0), new Guid("a0000000-0000-0000-0000-000700000032"), new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 37, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700320003"), new TimeSpan(0, 17, 35, 0, 0), new TimeSpan(0, 16, 41, 0, 0), new Guid("a0000000-0000-0000-0000-000700000032"), new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 54, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700330000"), new TimeSpan(0, 13, 48, 0, 0), new TimeSpan(0, 10, 47, 0, 0), new Guid("a0000000-0000-0000-0000-000700000033"), new DateTime(2026, 3, 4, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 1, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700330001"), new TimeSpan(0, 15, 31, 0, 0), new TimeSpan(0, 13, 55, 0, 0), new Guid("a0000000-0000-0000-0000-000700000033"), new DateTime(2026, 3, 4, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 36, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700330002"), new TimeSpan(0, 17, 16, 0, 0), new TimeSpan(0, 16, 16, 0, 0), new Guid("a0000000-0000-0000-0000-000700000033"), new DateTime(2026, 3, 4, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 0, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700340000"), new TimeSpan(0, 11, 25, 0, 0), new TimeSpan(0, 10, 36, 0, 0), new Guid("a0000000-0000-0000-0000-000700000034"), new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 49, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700350000"), new TimeSpan(0, 10, 40, 0, 0), new TimeSpan(0, 9, 35, 0, 0), new Guid("a0000000-0000-0000-0000-000700000035"), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 5, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700350001"), new TimeSpan(0, 11, 29, 0, 0), new TimeSpan(0, 10, 57, 0, 0), new Guid("a0000000-0000-0000-0000-000700000035"), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 32, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700360000"), new TimeSpan(0, 11, 20, 0, 0), new TimeSpan(0, 10, 8, 0, 0), new Guid("a0000000-0000-0000-0000-000700000036"), new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 12, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700360001"), new TimeSpan(0, 13, 18, 0, 0), new TimeSpan(0, 11, 56, 0, 0), new Guid("a0000000-0000-0000-0000-000700000036"), new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 22, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700390000"), new TimeSpan(0, 14, 10, 0, 0), new TimeSpan(0, 11, 25, 0, 0), new Guid("a0000000-0000-0000-0000-000700000039"), new DateTime(2026, 2, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 45, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700390001"), new TimeSpan(0, 17, 23, 0, 0), new TimeSpan(0, 14, 51, 0, 0), new Guid("a0000000-0000-0000-0000-000700000039"), new DateTime(2026, 2, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 32, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700390002"), new TimeSpan(0, 19, 18, 0, 0), new TimeSpan(0, 18, 21, 0, 0), new Guid("a0000000-0000-0000-0000-000700000039"), new DateTime(2026, 2, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 57, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700400000"), new TimeSpan(0, 12, 8, 0, 0), new TimeSpan(0, 10, 18, 0, 0), new Guid("a0000000-0000-0000-0000-000700000040"), new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 50, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700410000"), new TimeSpan(0, 12, 7, 0, 0), new TimeSpan(0, 8, 58, 0, 0), new Guid("a0000000-0000-0000-0000-000700000041"), new DateTime(2026, 2, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 9, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700410001"), new TimeSpan(0, 14, 22, 0, 0), new TimeSpan(0, 12, 48, 0, 0), new Guid("a0000000-0000-0000-0000-000700000041"), new DateTime(2026, 2, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 34, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700410002"), new TimeSpan(0, 16, 14, 0, 0), new TimeSpan(0, 15, 15, 0, 0), new Guid("a0000000-0000-0000-0000-000700000041"), new DateTime(2026, 2, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 59, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700410003"), new TimeSpan(0, 17, 49, 0, 0), new TimeSpan(0, 17, 13, 0, 0), new Guid("a0000000-0000-0000-0000-000700000041"), new DateTime(2026, 2, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 36, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700430000"), new TimeSpan(0, 10, 31, 0, 0), new TimeSpan(0, 9, 20, 0, 0), new Guid("a0000000-0000-0000-0000-000700000043"), new DateTime(2026, 2, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 11, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700430001"), new TimeSpan(0, 14, 4, 0, 0), new TimeSpan(0, 11, 17, 0, 0), new Guid("a0000000-0000-0000-0000-000700000043"), new DateTime(2026, 2, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 47, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700430002"), new TimeSpan(0, 15, 3, 0, 0), new TimeSpan(0, 14, 23, 0, 0), new Guid("a0000000-0000-0000-0000-000700000043"), new DateTime(2026, 2, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 40, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700430003"), new TimeSpan(0, 16, 5, 0, 0), new TimeSpan(0, 15, 22, 0, 0), new Guid("a0000000-0000-0000-0000-000700000043"), new DateTime(2026, 2, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 43, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700430004"), new TimeSpan(0, 18, 2, 0, 0), new TimeSpan(0, 16, 45, 0, 0), new Guid("a0000000-0000-0000-0000-000700000043"), new DateTime(2026, 2, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 17, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700460000"), new TimeSpan(0, 10, 54, 0, 0), new TimeSpan(0, 8, 34, 0, 0), new Guid("a0000000-0000-0000-0000-000700000046"), new DateTime(2026, 2, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 20, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700460001"), new TimeSpan(0, 12, 23, 0, 0), new TimeSpan(0, 11, 32, 0, 0), new Guid("a0000000-0000-0000-0000-000700000046"), new DateTime(2026, 2, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 51, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700460002"), new TimeSpan(0, 13, 31, 0, 0), new TimeSpan(0, 12, 46, 0, 0), new Guid("a0000000-0000-0000-0000-000700000046"), new DateTime(2026, 2, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 45, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700460003"), new TimeSpan(0, 16, 26, 0, 0), new TimeSpan(0, 13, 42, 0, 0), new Guid("a0000000-0000-0000-0000-000700000046"), new DateTime(2026, 2, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 44, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700460004"), new TimeSpan(0, 17, 20, 0, 0), new TimeSpan(0, 17, 0, 0, 0), new Guid("a0000000-0000-0000-0000-000700000046"), new DateTime(2026, 2, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 20, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700470000"), new TimeSpan(0, 11, 59, 0, 0), new TimeSpan(0, 10, 15, 0, 0), new Guid("a0000000-0000-0000-0000-000700000047"), new DateTime(2026, 2, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 44, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700480000"), new TimeSpan(0, 11, 7, 0, 0), new TimeSpan(0, 10, 41, 0, 0), new Guid("a0000000-0000-0000-0000-000700000048"), new DateTime(2026, 2, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 26, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700480001"), new TimeSpan(0, 13, 33, 0, 0), new TimeSpan(0, 11, 43, 0, 0), new Guid("a0000000-0000-0000-0000-000700000048"), new DateTime(2026, 2, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 50, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700480002"), new TimeSpan(0, 16, 43, 0, 0), new TimeSpan(0, 13, 42, 0, 0), new Guid("a0000000-0000-0000-0000-000700000048"), new DateTime(2026, 2, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 1, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700480003"), new TimeSpan(0, 18, 22, 0, 0), new TimeSpan(0, 16, 50, 0, 0), new Guid("a0000000-0000-0000-0000-000700000048"), new DateTime(2026, 2, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 32, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700480004"), new TimeSpan(0, 18, 43, 0, 0), new TimeSpan(0, 18, 41, 0, 0), new Guid("a0000000-0000-0000-0000-000700000048"), new DateTime(2026, 2, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 2, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700490000"), new TimeSpan(0, 10, 36, 0, 0), new TimeSpan(0, 9, 5, 0, 0), new Guid("a0000000-0000-0000-0000-000700000049"), new DateTime(2026, 2, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 31, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700490001"), new TimeSpan(0, 13, 53, 0, 0), new TimeSpan(0, 11, 33, 0, 0), new Guid("a0000000-0000-0000-0000-000700000049"), new DateTime(2026, 2, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 20, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700500000"), new TimeSpan(0, 10, 49, 0, 0), new TimeSpan(0, 9, 42, 0, 0), new Guid("a0000000-0000-0000-0000-000700000050"), new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 7, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700530000"), new TimeSpan(0, 12, 16, 0, 0), new TimeSpan(0, 9, 34, 0, 0), new Guid("a0000000-0000-0000-0000-000700000053"), new DateTime(2026, 2, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 42, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700530001"), new TimeSpan(0, 14, 31, 0, 0), new TimeSpan(0, 13, 7, 0, 0), new Guid("a0000000-0000-0000-0000-000700000053"), new DateTime(2026, 2, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 24, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700530002"), new TimeSpan(0, 18, 30, 0, 0), new TimeSpan(0, 15, 28, 0, 0), new Guid("a0000000-0000-0000-0000-000700000053"), new DateTime(2026, 2, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 2, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700540000"), new TimeSpan(0, 13, 40, 0, 0), new TimeSpan(0, 10, 59, 0, 0), new Guid("a0000000-0000-0000-0000-000700000054"), new DateTime(2026, 2, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 41, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700540001"), new TimeSpan(0, 15, 34, 0, 0), new TimeSpan(0, 13, 52, 0, 0), new Guid("a0000000-0000-0000-0000-000700000054"), new DateTime(2026, 2, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 42, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700540002"), new TimeSpan(0, 17, 52, 0, 0), new TimeSpan(0, 16, 24, 0, 0), new Guid("a0000000-0000-0000-0000-000700000054"), new DateTime(2026, 2, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 28, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700560000"), new TimeSpan(0, 10, 59, 0, 0), new TimeSpan(0, 10, 15, 0, 0), new Guid("a0000000-0000-0000-0000-000700000056"), new DateTime(2026, 2, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 44, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700560001"), new TimeSpan(0, 12, 28, 0, 0), new TimeSpan(0, 11, 36, 0, 0), new Guid("a0000000-0000-0000-0000-000700000056"), new DateTime(2026, 2, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 52, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700560002"), new TimeSpan(0, 14, 6, 0, 0), new TimeSpan(0, 12, 52, 0, 0), new Guid("a0000000-0000-0000-0000-000700000056"), new DateTime(2026, 2, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 14, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700570000"), new TimeSpan(0, 9, 52, 0, 0), new TimeSpan(0, 9, 14, 0, 0), new Guid("a0000000-0000-0000-0000-000700000057"), new DateTime(2026, 2, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 38, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700570001"), new TimeSpan(0, 11, 15, 0, 0), new TimeSpan(0, 10, 22, 0, 0), new Guid("a0000000-0000-0000-0000-000700000057"), new DateTime(2026, 2, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 53, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700600000"), new TimeSpan(0, 12, 12, 0, 0), new TimeSpan(0, 11, 27, 0, 0), new Guid("a0000000-0000-0000-0000-000700000060"), new DateTime(2026, 2, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 45, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000700600001"), new TimeSpan(0, 14, 45, 0, 0), new TimeSpan(0, 12, 37, 0, 0), new Guid("a0000000-0000-0000-0000-000700000060"), new DateTime(2026, 2, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 8, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b0000000-0000-0000-0000-000800000000"), new TimeSpan(0, 13, 7, 0, 0), new TimeSpan(0, 10, 20, 0, 0), new Guid("a0000000-0000-0000-0000-000800000000"), new DateTime(2026, 4, 6, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 47, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800010000"), new TimeSpan(0, 11, 34, 0, 0), new TimeSpan(0, 9, 42, 0, 0), new Guid("a0000000-0000-0000-0000-000800000001"), new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 52, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800040000"), new TimeSpan(0, 10, 51, 0, 0), new TimeSpan(0, 9, 28, 0, 0), new Guid("a0000000-0000-0000-0000-000800000004"), new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 23, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800040001"), new TimeSpan(0, 11, 49, 0, 0), new TimeSpan(0, 11, 20, 0, 0), new Guid("a0000000-0000-0000-0000-000800000004"), new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 29, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800040002"), new TimeSpan(0, 14, 49, 0, 0), new TimeSpan(0, 12, 43, 0, 0), new Guid("a0000000-0000-0000-0000-000800000004"), new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 6, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800040003"), new TimeSpan(0, 16, 49, 0, 0), new TimeSpan(0, 15, 2, 0, 0), new Guid("a0000000-0000-0000-0000-000800000004"), new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 47, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800040004"), new TimeSpan(0, 17, 33, 0, 0), new TimeSpan(0, 17, 25, 0, 0), new Guid("a0000000-0000-0000-0000-000800000004"), new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 8, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800050000"), new TimeSpan(0, 11, 54, 0, 0), new TimeSpan(0, 9, 9, 0, 0), new Guid("a0000000-0000-0000-0000-000800000005"), new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 45, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800050001"), new TimeSpan(0, 13, 58, 0, 0), new TimeSpan(0, 12, 22, 0, 0), new Guid("a0000000-0000-0000-0000-000800000005"), new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 36, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800060000"), new TimeSpan(0, 13, 4, 0, 0), new TimeSpan(0, 10, 56, 0, 0), new Guid("a0000000-0000-0000-0000-000800000006"), new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 8, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800060001"), new TimeSpan(0, 16, 22, 0, 0), new TimeSpan(0, 13, 10, 0, 0), new Guid("a0000000-0000-0000-0000-000800000006"), new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 12, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800070000"), new TimeSpan(0, 11, 26, 0, 0), new TimeSpan(0, 10, 33, 0, 0), new Guid("a0000000-0000-0000-0000-000800000007"), new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 53, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800070001"), new TimeSpan(0, 14, 49, 0, 0), new TimeSpan(0, 12, 25, 0, 0), new Guid("a0000000-0000-0000-0000-000800000007"), new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 24, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800070002"), new TimeSpan(0, 16, 39, 0, 0), new TimeSpan(0, 15, 10, 0, 0), new Guid("a0000000-0000-0000-0000-000800000007"), new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 29, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800070003"), new TimeSpan(0, 19, 2, 0, 0), new TimeSpan(0, 17, 12, 0, 0), new Guid("a0000000-0000-0000-0000-000800000007"), new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 50, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800080000"), new TimeSpan(0, 11, 13, 0, 0), new TimeSpan(0, 8, 11, 0, 0), new Guid("a0000000-0000-0000-0000-000800000008"), new DateTime(2026, 3, 29, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 2, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800110000"), new TimeSpan(0, 9, 49, 0, 0), new TimeSpan(0, 8, 58, 0, 0), new Guid("a0000000-0000-0000-0000-000800000011"), new DateTime(2026, 3, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 51, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800110001"), new TimeSpan(0, 11, 31, 0, 0), new TimeSpan(0, 9, 58, 0, 0), new Guid("a0000000-0000-0000-0000-000800000011"), new DateTime(2026, 3, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 33, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800110002"), new TimeSpan(0, 13, 23, 0, 0), new TimeSpan(0, 12, 23, 0, 0), new Guid("a0000000-0000-0000-0000-000800000011"), new DateTime(2026, 3, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 0, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800110003"), new TimeSpan(0, 15, 37, 0, 0), new TimeSpan(0, 14, 3, 0, 0), new Guid("a0000000-0000-0000-0000-000800000011"), new DateTime(2026, 3, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 34, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800130000"), new TimeSpan(0, 11, 51, 0, 0), new TimeSpan(0, 10, 55, 0, 0), new Guid("a0000000-0000-0000-0000-000800000013"), new DateTime(2026, 3, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 56, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800130001"), new TimeSpan(0, 13, 39, 0, 0), new TimeSpan(0, 12, 36, 0, 0), new Guid("a0000000-0000-0000-0000-000800000013"), new DateTime(2026, 3, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 3, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800140000"), new TimeSpan(0, 10, 55, 0, 0), new TimeSpan(0, 9, 21, 0, 0), new Guid("a0000000-0000-0000-0000-000800000014"), new DateTime(2026, 3, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 34, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800140001"), new TimeSpan(0, 13, 40, 0, 0), new TimeSpan(0, 11, 51, 0, 0), new Guid("a0000000-0000-0000-0000-000800000014"), new DateTime(2026, 3, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 49, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800140002"), new TimeSpan(0, 15, 22, 0, 0), new TimeSpan(0, 14, 13, 0, 0), new Guid("a0000000-0000-0000-0000-000800000014"), new DateTime(2026, 3, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 9, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800150000"), new TimeSpan(0, 13, 10, 0, 0), new TimeSpan(0, 11, 9, 0, 0), new Guid("a0000000-0000-0000-0000-000800000015"), new DateTime(2026, 3, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 1, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800150001"), new TimeSpan(0, 14, 56, 0, 0), new TimeSpan(0, 14, 9, 0, 0), new Guid("a0000000-0000-0000-0000-000800000015"), new DateTime(2026, 3, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 47, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800180000"), new TimeSpan(0, 10, 17, 0, 0), new TimeSpan(0, 8, 48, 0, 0), new Guid("a0000000-0000-0000-0000-000800000018"), new DateTime(2026, 3, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 29, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800180001"), new TimeSpan(0, 12, 12, 0, 0), new TimeSpan(0, 10, 52, 0, 0), new Guid("a0000000-0000-0000-0000-000800000018"), new DateTime(2026, 3, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 20, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800180002"), new TimeSpan(0, 14, 5, 0, 0), new TimeSpan(0, 13, 7, 0, 0), new Guid("a0000000-0000-0000-0000-000800000018"), new DateTime(2026, 3, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 58, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800190000"), new TimeSpan(0, 11, 16, 0, 0), new TimeSpan(0, 9, 29, 0, 0), new Guid("a0000000-0000-0000-0000-000800000019"), new DateTime(2026, 3, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 47, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800190001"), new TimeSpan(0, 14, 44, 0, 0), new TimeSpan(0, 11, 50, 0, 0), new Guid("a0000000-0000-0000-0000-000800000019"), new DateTime(2026, 3, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 54, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800190002"), new TimeSpan(0, 15, 42, 0, 0), new TimeSpan(0, 15, 7, 0, 0), new Guid("a0000000-0000-0000-0000-000800000019"), new DateTime(2026, 3, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 35, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800190003"), new TimeSpan(0, 17, 7, 0, 0), new TimeSpan(0, 16, 3, 0, 0), new Guid("a0000000-0000-0000-0000-000800000019"), new DateTime(2026, 3, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 4, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800200000"), new TimeSpan(0, 12, 44, 0, 0), new TimeSpan(0, 10, 38, 0, 0), new Guid("a0000000-0000-0000-0000-000800000020"), new DateTime(2026, 3, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 6, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800200001"), new TimeSpan(0, 15, 57, 0, 0), new TimeSpan(0, 13, 27, 0, 0), new Guid("a0000000-0000-0000-0000-000800000020"), new DateTime(2026, 3, 17, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 30, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800210000"), new TimeSpan(0, 11, 30, 0, 0), new TimeSpan(0, 9, 37, 0, 0), new Guid("a0000000-0000-0000-0000-000800000021"), new DateTime(2026, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 53, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800220000"), new TimeSpan(0, 12, 32, 0, 0), new TimeSpan(0, 9, 36, 0, 0), new Guid("a0000000-0000-0000-0000-000800000022"), new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 56, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800220001"), new TimeSpan(0, 15, 45, 0, 0), new TimeSpan(0, 13, 13, 0, 0), new Guid("a0000000-0000-0000-0000-000800000022"), new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 32, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800220002"), new TimeSpan(0, 17, 39, 0, 0), new TimeSpan(0, 16, 31, 0, 0), new Guid("a0000000-0000-0000-0000-000800000022"), new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 8, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800250000"), new TimeSpan(0, 9, 41, 0, 0), new TimeSpan(0, 9, 2, 0, 0), new Guid("a0000000-0000-0000-0000-000800000025"), new DateTime(2026, 3, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 39, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800250001"), new TimeSpan(0, 12, 53, 0, 0), new TimeSpan(0, 9, 46, 0, 0), new Guid("a0000000-0000-0000-0000-000800000025"), new DateTime(2026, 3, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 7, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800250002"), new TimeSpan(0, 14, 8, 0, 0), new TimeSpan(0, 12, 59, 0, 0), new Guid("a0000000-0000-0000-0000-000800000025"), new DateTime(2026, 3, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 9, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800250003"), new TimeSpan(0, 15, 42, 0, 0), new TimeSpan(0, 14, 39, 0, 0), new Guid("a0000000-0000-0000-0000-000800000025"), new DateTime(2026, 3, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 3, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800250004"), new TimeSpan(0, 16, 51, 0, 0), new TimeSpan(0, 15, 57, 0, 0), new Guid("a0000000-0000-0000-0000-000800000025"), new DateTime(2026, 3, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 54, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800260000"), new TimeSpan(0, 12, 40, 0, 0), new TimeSpan(0, 11, 23, 0, 0), new Guid("a0000000-0000-0000-0000-000800000026"), new DateTime(2026, 3, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 17, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800260001"), new TimeSpan(0, 16, 41, 0, 0), new TimeSpan(0, 13, 35, 0, 0), new Guid("a0000000-0000-0000-0000-000800000026"), new DateTime(2026, 3, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 6, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800270000"), new TimeSpan(0, 12, 41, 0, 0), new TimeSpan(0, 9, 28, 0, 0), new Guid("a0000000-0000-0000-0000-000800000027"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 13, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800270001"), new TimeSpan(0, 13, 40, 0, 0), new TimeSpan(0, 13, 11, 0, 0), new Guid("a0000000-0000-0000-0000-000800000027"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 29, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800270002"), new TimeSpan(0, 17, 39, 0, 0), new TimeSpan(0, 14, 27, 0, 0), new Guid("a0000000-0000-0000-0000-000800000027"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 12, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800270003"), new TimeSpan(0, 18, 16, 0, 0), new TimeSpan(0, 17, 56, 0, 0), new Guid("a0000000-0000-0000-0000-000800000027"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 20, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800280000"), new TimeSpan(0, 11, 39, 0, 0), new TimeSpan(0, 9, 46, 0, 0), new Guid("a0000000-0000-0000-0000-000800000028"), new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 53, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800280001"), new TimeSpan(0, 15, 31, 0, 0), new TimeSpan(0, 12, 19, 0, 0), new Guid("a0000000-0000-0000-0000-000800000028"), new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 12, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800280002"), new TimeSpan(0, 17, 46, 0, 0), new TimeSpan(0, 16, 28, 0, 0), new Guid("a0000000-0000-0000-0000-000800000028"), new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 18, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800290000"), new TimeSpan(0, 13, 30, 0, 0), new TimeSpan(0, 10, 36, 0, 0), new Guid("a0000000-0000-0000-0000-000800000029"), new DateTime(2026, 3, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 54, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800290001"), new TimeSpan(0, 15, 30, 0, 0), new TimeSpan(0, 14, 26, 0, 0), new Guid("a0000000-0000-0000-0000-000800000029"), new DateTime(2026, 3, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 4, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800330000"), new TimeSpan(0, 10, 42, 0, 0), new TimeSpan(0, 10, 13, 0, 0), new Guid("a0000000-0000-0000-0000-000800000033"), new DateTime(2026, 3, 4, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 29, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800330001"), new TimeSpan(0, 11, 12, 0, 0), new TimeSpan(0, 10, 51, 0, 0), new Guid("a0000000-0000-0000-0000-000800000033"), new DateTime(2026, 3, 4, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 21, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800330002"), new TimeSpan(0, 13, 21, 0, 0), new TimeSpan(0, 11, 40, 0, 0), new Guid("a0000000-0000-0000-0000-000800000033"), new DateTime(2026, 3, 4, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 41, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800330003"), new TimeSpan(0, 16, 46, 0, 0), new TimeSpan(0, 13, 29, 0, 0), new Guid("a0000000-0000-0000-0000-000800000033"), new DateTime(2026, 3, 4, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 17, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800330004"), new TimeSpan(0, 19, 7, 0, 0), new TimeSpan(0, 17, 34, 0, 0), new Guid("a0000000-0000-0000-0000-000800000033"), new DateTime(2026, 3, 4, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 33, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800340000"), new TimeSpan(0, 12, 32, 0, 0), new TimeSpan(0, 10, 47, 0, 0), new Guid("a0000000-0000-0000-0000-000800000034"), new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 45, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800340001"), new TimeSpan(0, 15, 5, 0, 0), new TimeSpan(0, 13, 3, 0, 0), new Guid("a0000000-0000-0000-0000-000800000034"), new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 2, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800340002"), new TimeSpan(0, 16, 59, 0, 0), new TimeSpan(0, 15, 28, 0, 0), new Guid("a0000000-0000-0000-0000-000800000034"), new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 31, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800360000"), new TimeSpan(0, 12, 28, 0, 0), new TimeSpan(0, 10, 28, 0, 0), new Guid("a0000000-0000-0000-0000-000800000036"), new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 0, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800360001"), new TimeSpan(0, 13, 37, 0, 0), new TimeSpan(0, 13, 10, 0, 0), new Guid("a0000000-0000-0000-0000-000800000036"), new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 27, 0, 0), null, null, "Completed", "Fix Logic Bug", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800360002"), new TimeSpan(0, 15, 20, 0, 0), new TimeSpan(0, 14, 22, 0, 0), new Guid("a0000000-0000-0000-0000-000800000036"), new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 58, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800360003"), new TimeSpan(0, 16, 31, 0, 0), new TimeSpan(0, 15, 37, 0, 0), new Guid("a0000000-0000-0000-0000-000800000036"), new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 54, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800360004"), new TimeSpan(0, 19, 24, 0, 0), new TimeSpan(0, 16, 47, 0, 0), new Guid("a0000000-0000-0000-0000-000800000036"), new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 37, 0, 0), null, null, "Completed", "Design API Endpoints", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800390000"), new TimeSpan(0, 10, 10, 0, 0), new TimeSpan(0, 8, 25, 0, 0), new Guid("a0000000-0000-0000-0000-000800000039"), new DateTime(2026, 2, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 45, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800390001"), new TimeSpan(0, 11, 52, 0, 0), new TimeSpan(0, 10, 58, 0, 0), new Guid("a0000000-0000-0000-0000-000800000039"), new DateTime(2026, 2, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 54, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800390002"), new TimeSpan(0, 13, 52, 0, 0), new TimeSpan(0, 12, 24, 0, 0), new Guid("a0000000-0000-0000-0000-000800000039"), new DateTime(2026, 2, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 28, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800390003"), new TimeSpan(0, 15, 50, 0, 0), new TimeSpan(0, 14, 26, 0, 0), new Guid("a0000000-0000-0000-0000-000800000039"), new DateTime(2026, 2, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 24, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800390004"), new TimeSpan(0, 17, 33, 0, 0), new TimeSpan(0, 16, 29, 0, 0), new Guid("a0000000-0000-0000-0000-000800000039"), new DateTime(2026, 2, 26, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 4, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800400000"), new TimeSpan(0, 13, 24, 0, 0), new TimeSpan(0, 11, 0, 0, 0), new Guid("a0000000-0000-0000-0000-000800000040"), new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 24, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800400001"), new TimeSpan(0, 17, 30, 0, 0), new TimeSpan(0, 14, 13, 0, 0), new Guid("a0000000-0000-0000-0000-000800000040"), new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 17, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800400002"), new TimeSpan(0, 18, 35, 0, 0), new TimeSpan(0, 17, 49, 0, 0), new Guid("a0000000-0000-0000-0000-000800000040"), new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 46, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800410000"), new TimeSpan(0, 12, 50, 0, 0), new TimeSpan(0, 9, 46, 0, 0), new Guid("a0000000-0000-0000-0000-000800000041"), new DateTime(2026, 2, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 4, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800410001"), new TimeSpan(0, 14, 36, 0, 0), new TimeSpan(0, 13, 44, 0, 0), new Guid("a0000000-0000-0000-0000-000800000041"), new DateTime(2026, 2, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 52, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800410002"), new TimeSpan(0, 17, 13, 0, 0), new TimeSpan(0, 14, 51, 0, 0), new Guid("a0000000-0000-0000-0000-000800000041"), new DateTime(2026, 2, 24, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 22, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800420000"), new TimeSpan(0, 11, 57, 0, 0), new TimeSpan(0, 10, 39, 0, 0), new Guid("a0000000-0000-0000-0000-000800000042"), new DateTime(2026, 2, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 18, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800420001"), new TimeSpan(0, 14, 21, 0, 0), new TimeSpan(0, 12, 39, 0, 0), new Guid("a0000000-0000-0000-0000-000800000042"), new DateTime(2026, 2, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 42, 0, 0), null, null, "Completed", "Client Requirements Discussion", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800420002"), new TimeSpan(0, 15, 18, 0, 0), new TimeSpan(0, 14, 41, 0, 0), new Guid("a0000000-0000-0000-0000-000800000042"), new DateTime(2026, 2, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 37, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800420003"), new TimeSpan(0, 17, 38, 0, 0), new TimeSpan(0, 16, 2, 0, 0), new Guid("a0000000-0000-0000-0000-000800000042"), new DateTime(2026, 2, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 36, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800420004"), new TimeSpan(0, 18, 16, 0, 0), new TimeSpan(0, 17, 56, 0, 0), new Guid("a0000000-0000-0000-0000-000800000042"), new DateTime(2026, 2, 23, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 20, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800430000"), new TimeSpan(0, 11, 42, 0, 0), new TimeSpan(0, 10, 44, 0, 0), new Guid("a0000000-0000-0000-0000-000800000043"), new DateTime(2026, 2, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 58, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800430001"), new TimeSpan(0, 15, 17, 0, 0), new TimeSpan(0, 11, 58, 0, 0), new Guid("a0000000-0000-0000-0000-000800000043"), new DateTime(2026, 2, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 19, 0, 0), null, null, "Completed", "Build Dashboard UI", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800430002"), new TimeSpan(0, 16, 37, 0, 0), new TimeSpan(0, 15, 55, 0, 0), new Guid("a0000000-0000-0000-0000-000800000043"), new DateTime(2026, 2, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 42, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800430003"), new TimeSpan(0, 18, 15, 0, 0), new TimeSpan(0, 17, 15, 0, 0), new Guid("a0000000-0000-0000-0000-000800000043"), new DateTime(2026, 2, 22, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 0, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800460000"), new TimeSpan(0, 9, 37, 0, 0), new TimeSpan(0, 9, 5, 0, 0), new Guid("a0000000-0000-0000-0000-000800000046"), new DateTime(2026, 2, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 32, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800460001"), new TimeSpan(0, 10, 52, 0, 0), new TimeSpan(0, 10, 7, 0, 0), new Guid("a0000000-0000-0000-0000-000800000046"), new DateTime(2026, 2, 19, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 45, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800470000"), new TimeSpan(0, 10, 6, 0, 0), new TimeSpan(0, 9, 35, 0, 0), new Guid("a0000000-0000-0000-0000-000800000047"), new DateTime(2026, 2, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 31, 0, 0), null, null, "Completed", "Database Migration", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800470001"), new TimeSpan(0, 12, 1, 0, 0), new TimeSpan(0, 10, 25, 0, 0), new Guid("a0000000-0000-0000-0000-000800000047"), new DateTime(2026, 2, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 36, 0, 0), null, null, "Completed", "Implement Dark Mode", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800470002"), new TimeSpan(0, 13, 26, 0, 0), new TimeSpan(0, 12, 18, 0, 0), new Guid("a0000000-0000-0000-0000-000800000047"), new DateTime(2026, 2, 18, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 8, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800490000"), new TimeSpan(0, 12, 43, 0, 0), new TimeSpan(0, 10, 57, 0, 0), new Guid("a0000000-0000-0000-0000-000800000049"), new DateTime(2026, 2, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 46, 0, 0), null, null, "Completed", "Optimize CSS/JS", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800490001"), new TimeSpan(0, 14, 56, 0, 0), new TimeSpan(0, 12, 57, 0, 0), new Guid("a0000000-0000-0000-0000-000800000049"), new DateTime(2026, 2, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 59, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800490002"), new TimeSpan(0, 16, 41, 0, 0), new TimeSpan(0, 15, 44, 0, 0), new Guid("a0000000-0000-0000-0000-000800000049"), new DateTime(2026, 2, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 57, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800490003"), new TimeSpan(0, 19, 47, 0, 0), new TimeSpan(0, 17, 27, 0, 0), new Guid("a0000000-0000-0000-0000-000800000049"), new DateTime(2026, 2, 16, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 20, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800530000"), new TimeSpan(0, 11, 54, 0, 0), new TimeSpan(0, 9, 52, 0, 0), new Guid("a0000000-0000-0000-0000-000800000053"), new DateTime(2026, 2, 12, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 2, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800540000"), new TimeSpan(0, 10, 55, 0, 0), new TimeSpan(0, 9, 56, 0, 0), new Guid("a0000000-0000-0000-0000-000800000054"), new DateTime(2026, 2, 11, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 59, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800550000"), new TimeSpan(0, 13, 23, 0, 0), new TimeSpan(0, 11, 14, 0, 0), new Guid("a0000000-0000-0000-0000-000800000055"), new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 9, 0, 0), null, null, "Completed", "Deployment Prep", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800550001"), new TimeSpan(0, 16, 49, 0, 0), new TimeSpan(0, 13, 32, 0, 0), new Guid("a0000000-0000-0000-0000-000800000055"), new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 17, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800550002"), new TimeSpan(0, 20, 3, 0, 0), new TimeSpan(0, 17, 21, 0, 0), new Guid("a0000000-0000-0000-0000-000800000055"), new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 42, 0, 0), null, null, "Completed", "Fix Responsive Issues", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800560000"), new TimeSpan(0, 11, 57, 0, 0), new TimeSpan(0, 9, 18, 0, 0), new Guid("a0000000-0000-0000-0000-000800000056"), new DateTime(2026, 2, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 39, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800560001"), new TimeSpan(0, 14, 27, 0, 0), new TimeSpan(0, 12, 55, 0, 0), new Guid("a0000000-0000-0000-0000-000800000056"), new DateTime(2026, 2, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 32, 0, 0), null, null, "Completed", "Code Review", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800560002"), new TimeSpan(0, 15, 55, 0, 0), new TimeSpan(0, 15, 20, 0, 0), new Guid("a0000000-0000-0000-0000-000800000056"), new DateTime(2026, 2, 9, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 35, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800570000"), new TimeSpan(0, 12, 32, 0, 0), new TimeSpan(0, 10, 26, 0, 0), new Guid("a0000000-0000-0000-0000-000800000057"), new DateTime(2026, 2, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 6, 0, 0), null, null, "Completed", "Daily Standup Meeting", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800570001"), new TimeSpan(0, 15, 9, 0, 0), new TimeSpan(0, 12, 59, 0, 0), new Guid("a0000000-0000-0000-0000-000800000057"), new DateTime(2026, 2, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 10, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800570002"), new TimeSpan(0, 16, 48, 0, 0), new TimeSpan(0, 15, 18, 0, 0), new Guid("a0000000-0000-0000-0000-000800000057"), new DateTime(2026, 2, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 30, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800570003"), new TimeSpan(0, 19, 19, 0, 0), new TimeSpan(0, 17, 39, 0, 0), new Guid("a0000000-0000-0000-0000-000800000057"), new DateTime(2026, 2, 8, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 1, 40, 0, 0), null, null, "Completed", "Write Unit Tests", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800600000"), new TimeSpan(0, 11, 49, 0, 0), new TimeSpan(0, 11, 28, 0, 0), new Guid("a0000000-0000-0000-0000-000800000060"), new DateTime(2026, 2, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 0, 21, 0, 0), null, null, "Completed", "Documentation", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800600001"), new TimeSpan(0, 15, 50, 0, 0), new TimeSpan(0, 12, 43, 0, 0), new Guid("a0000000-0000-0000-0000-000800000060"), new DateTime(2026, 2, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 3, 7, 0, 0), null, null, "Completed", "Create React Components", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b0000000-0000-0000-0000-000800600002"), new TimeSpan(0, 18, 44, 0, 0), new TimeSpan(0, 16, 25, 0, 0), new Guid("a0000000-0000-0000-0000-000800000060"), new DateTime(2026, 2, 5, 0, 0, 0, 0, DateTimeKind.Utc), new TimeSpan(0, 2, 19, 0, 0), null, null, "Completed", "Integrate Third-party Service", "Completed as planned.", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100000000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100000001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100000002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100000003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100000004"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100040000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100040001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100050000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100050001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100050002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100050003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100060000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100060001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100060002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100070000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100070001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100070002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100070003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100080000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100080001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100080002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100110000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100110001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100110002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100110003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100120000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100120001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100130000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100130001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100130002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100140000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100140001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100140002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100150000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100150001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100180000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100180001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100190000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100190001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100190002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100190003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100200000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100200001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100200002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100200003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100210000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100210001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100210002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100220000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100220001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100220002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100220003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100250000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100260000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100260001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100260002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100270000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100270001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100270002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100280000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100280001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100290000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100290001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100320000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100330000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100330001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100340000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100350000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100350001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100350002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100350003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100390000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100390001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100390002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100400000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100400001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100410000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100410001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100410002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100410003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100420000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100420001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100430000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100430001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100460000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100470000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100470001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100470002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100470003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100470004"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100480000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100480001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100480002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100490000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100490001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100500000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100500001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100500002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100530000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100530001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100530002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100530003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100540000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100540001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100540002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100540003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100550000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100550001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100550002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100560000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100560001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100560002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100560003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100570000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100570001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100570002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100570003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100600000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100600001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100600002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100600003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200000000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200000001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200000002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200010000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200010001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200010002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200040000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200040001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200040002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200050000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200050001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200050002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200050003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200060000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200060001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200060002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200070000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200070001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200070002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200080000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200080001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200080002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200080003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200110000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200110001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200110002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200120000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200120001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200130000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200130001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200140000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200140001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200140002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200140003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200150000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200150001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200180000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200180001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200190000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200190001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200190002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200190003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200210000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200210001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200210002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200210003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200220000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200220001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200220002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200250000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200250001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200250002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200270000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200270001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200280000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200280001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200320000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200320001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200320002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200320003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200320004"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200330000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200330001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200330002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200330003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200330004"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200340000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200340001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200340002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200340003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200350000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200350001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200350002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200350003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200350004"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200360000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200360001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200360002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200390000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200390001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200400000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200410000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200420000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200420001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200420002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200430000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200430001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200430002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200460000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200460001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200460002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200470000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200470001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200480000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200480001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200480002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200490000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200500000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200500001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200530000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200530001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200530002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200530003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200540000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200540001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200540002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200540003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200550000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200550001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200560000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200570000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200570001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200570002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200570003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200600000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200600001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200600002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300000000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300000001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300000002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300010000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300010001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300010002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300040000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300040001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300050000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300060000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300060001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300060002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300060003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300070000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300070001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300070002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300070003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300080000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300080001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300080002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300110000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300110001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300110002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300110003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300120000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300120001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300120002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300120003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300130000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300130001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300130002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300140000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300140001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300140002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300150000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300150001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300180000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300180001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300180002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300190000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300210000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300210001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300210002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300210003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300220000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300220001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300250000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300250001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300260000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300260001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300270000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300280000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300280001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300280002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300290000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300320000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300320001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300330000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300330001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300340000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300340001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300340002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300350000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300350001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300350002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300350003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300350004"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300360000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300360001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300360002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300400000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300400001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300400002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300430000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300430001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300430002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300460000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300460001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300460002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300460003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300460004"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300470000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300470001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300470002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300480000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300490000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300490001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300490002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300490003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300500000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300500001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300500002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300530000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300530001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300530002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300540000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300540001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300550000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300550001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300570000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300570001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300570002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300600000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300600001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400000000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400000001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400000002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400010000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400010001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400010002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400010003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400040000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400050000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400050001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400060000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400060001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400060002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400070000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400070001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400070002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400070003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400110000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400120000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400130000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400130001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400130002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400130003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400140000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400140001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400140002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400140003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400150000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400150001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400150002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400180000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400180001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400180002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400190000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400190001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400190002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400190003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400200000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400200001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400200002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400200003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400210000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400210001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400210002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400210003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400210004"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400220000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400220001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400220002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400260000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400260001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400260002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400260003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400260004"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400270000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400270001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400270002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400280000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400280001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400280002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400290000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400320000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400320001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400320002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400330000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400330001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400330002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400330003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400340000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400340001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400360000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400390000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400400000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400410000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400410001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400410002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400420000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400430000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400460000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400460001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400460002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400460003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400470000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400470001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400470002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400480000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400490000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400490001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400500000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400500001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400500002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400500003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400540000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400540001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400540002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400540003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400550000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400550001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400600000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400600001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400600002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500000000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500000001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500000002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500010000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500010001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500010002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500040000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500040001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500050000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500050001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500050002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500050003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500060000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500070000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500080000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500080001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500110000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500120000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500120001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500120002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500130000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500140000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500180000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500180001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500180002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500180003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500190000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500190001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500190002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500200000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500200001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500200002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500200003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500210000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500210001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500210002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500210003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500210004"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500220000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500220001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500220002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500250000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500250001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500260000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500260001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500260002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500260003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500260004"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500270000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500270001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500270002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500270003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500280000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500280001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500280002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500280003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500290000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500290001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500320000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500330000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500330001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500330002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500330003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500340000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500350000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500350001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500350002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500350003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500390000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500390001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500400000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500400001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500410000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500410001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500410002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500410003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500410004"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500430000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500460000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500460001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500470000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500470001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500480000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500480001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500480002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500490000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500490001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500500000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500500001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500500002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500530000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500530001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500530002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500540000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500550000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500550001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500550002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500570000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500570001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500570002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500600000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500600001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500600002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500600003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600010000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600010001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600010002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600040000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600040001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600060000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600070000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600070001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600070002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600080000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600110000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600110001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600110002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600110003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600120000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600120001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600130000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600130001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600130002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600130003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600140000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600140001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600180000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600180001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600180002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600190000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600190001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600190002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600200000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600210000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600210001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600210002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600210003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600220000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600220001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600220002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600220003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600220004"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600250000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600250001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600250002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600250003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600270000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600270001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600270002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600280000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600280001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600290000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600290001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600290002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600320000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600320001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600320002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600350000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600350001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600350002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600350003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600350004"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600360000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600360001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600360002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600390000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600410000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600410001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600410002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600420000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600420001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600430000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600430001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600430002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600430003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600460000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600470000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600470001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600490000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600490001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600490002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600490003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600500000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600500001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600530000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600540000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600540001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600540002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600540003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600550000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600570000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600570001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600570002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600570003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700000000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700000001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700000002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700000003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700010000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700010001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700040000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700040001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700040002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700050000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700060000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700060001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700070000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700080000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700080001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700110000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700110001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700110002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700120000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700120001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700120002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700120003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700130000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700140000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700140001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700140002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700140003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700150000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700150001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700150002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700150003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700200000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700200001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700210000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700210001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700250000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700250001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700250002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700260000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700260001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700260002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700270000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700270001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700280000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700280001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700290000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700290001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700290002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700290003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700290004"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700320000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700320001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700320002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700320003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700330000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700330001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700330002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700340000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700350000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700350001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700360000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700360001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700390000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700390001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700390002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700400000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700410000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700410001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700410002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700410003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700430000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700430001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700430002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700430003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700430004"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700460000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700460001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700460002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700460003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700460004"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700470000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700480000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700480001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700480002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700480003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700480004"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700490000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700490001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700500000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700530000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700530001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700530002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700540000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700540001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700540002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700560000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700560001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700560002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700570000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700570001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700600000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700600001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800000000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800010000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800040000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800040001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800040002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800040003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800040004"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800050000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800050001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800060000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800060001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800070000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800070001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800070002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800070003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800080000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800110000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800110001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800110002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800110003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800130000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800130001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800140000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800140001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800140002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800150000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800150001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800180000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800180001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800180002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800190000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800190001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800190002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800190003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800200000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800200001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800210000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800220000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800220001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800220002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800250000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800250001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800250002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800250003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800250004"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800260000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800260001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800270000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800270001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800270002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800270003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800280000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800280001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800280002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800290000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800290001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800330000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800330001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800330002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800330003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800330004"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800340000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800340001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800340002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800360000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800360001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800360002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800360003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800360004"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800390000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800390001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800390002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800390003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800390004"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800400000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800400001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800400002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800410000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800410001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800410002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800420000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800420001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800420002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800420003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800420004"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800430000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800430001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800430002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800430003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800460000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800460001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800470000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800470001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800470002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800490000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800490001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800490002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800490003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800530000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800540000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800550000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800550001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800550002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800560000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800560001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800560002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800570000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800570001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800570002"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800570003"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800600000"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800600001"));

            migrationBuilder.DeleteData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800600002"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000000"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000004"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000005"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000006"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000007"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000008"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000011"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000012"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000013"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000014"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000015"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000018"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000019"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000020"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000021"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000022"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000025"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000026"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000027"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000028"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000029"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000032"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000033"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000034"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000035"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000039"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000040"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000041"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000042"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000043"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000046"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000047"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000048"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000049"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000050"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000053"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000054"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000055"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000056"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000057"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000100000060"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000000"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000001"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000004"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000005"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000006"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000007"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000008"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000011"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000012"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000013"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000014"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000015"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000018"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000019"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000021"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000022"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000025"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000027"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000028"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000032"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000033"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000034"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000035"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000036"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000039"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000040"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000041"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000042"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000043"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000046"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000047"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000048"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000049"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000050"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000053"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000054"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000055"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000056"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000057"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000200000060"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000000"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000001"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000004"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000005"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000006"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000007"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000008"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000011"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000012"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000013"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000014"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000015"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000018"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000019"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000021"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000022"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000025"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000026"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000027"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000028"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000029"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000032"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000033"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000034"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000035"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000036"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000040"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000043"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000046"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000047"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000048"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000049"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000050"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000053"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000054"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000055"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000057"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000300000060"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000000"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000001"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000004"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000005"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000006"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000007"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000011"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000012"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000013"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000014"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000015"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000018"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000019"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000020"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000021"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000022"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000026"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000027"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000028"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000029"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000032"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000033"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000034"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000036"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000039"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000040"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000041"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000042"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000043"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000046"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000047"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000048"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000049"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000050"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000054"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000055"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000400000060"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000000"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000001"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000004"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000005"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000006"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000007"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000008"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000011"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000012"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000013"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000014"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000018"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000019"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000020"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000021"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000022"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000025"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000026"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000027"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000028"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000029"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000032"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000033"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000034"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000035"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000039"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000040"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000041"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000043"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000046"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000047"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000048"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000049"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000050"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000053"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000054"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000055"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000057"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000500000060"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000001"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000004"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000006"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000007"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000008"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000011"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000012"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000013"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000014"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000018"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000019"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000020"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000021"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000022"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000025"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000027"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000028"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000029"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000032"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000035"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000036"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000039"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000041"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000042"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000043"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000046"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000047"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000049"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000050"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000053"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000054"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000055"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000600000057"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000000"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000001"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000004"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000005"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000006"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000007"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000008"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000011"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000012"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000013"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000014"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000015"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000020"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000021"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000025"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000026"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000027"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000028"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000029"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000032"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000033"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000034"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000035"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000036"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000039"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000040"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000041"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000043"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000046"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000047"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000048"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000049"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000050"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000053"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000054"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000056"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000057"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000700000060"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000000"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000001"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000004"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000005"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000006"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000007"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000008"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000011"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000013"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000014"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000015"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000018"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000019"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000020"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000021"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000022"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000025"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000026"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000027"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000028"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000029"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000033"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000034"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000036"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000039"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000040"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000041"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000042"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000043"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000046"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000047"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000049"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000053"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000054"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000055"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000056"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000057"));

            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000800000060"));
        }
    }
}
