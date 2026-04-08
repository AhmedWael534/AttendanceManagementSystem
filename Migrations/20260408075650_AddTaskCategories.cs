using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AttendanceManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddTaskCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "TodoTasks",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SubCategory",
                table: "TodoTasks",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100000000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100000001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100000002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100000003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100000004"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100040000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100040001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100050000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100050001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100050002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100050003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100060000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100060001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100060002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100070000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100070001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100070002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100070003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100080000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100080001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100080002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100110000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100110001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100110002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100110003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100120000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100120001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100130000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100130001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100130002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100140000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100140001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100140002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100150000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100150001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100180000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100180001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100190000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100190001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100190002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100190003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100200000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100200001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100200002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100200003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100210000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100210001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100210002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100220000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100220001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100220002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100220003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100250000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100260000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100260001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100260002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100270000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100270001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100270002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100280000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100280001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100290000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100290001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100320000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100330000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100330001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100340000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100350000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100350001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100350002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100350003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100390000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100390001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100390002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100400000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100400001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100410000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100410001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100410002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100410003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100420000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100420001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100430000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100430001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100460000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100470000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100470001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100470002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100470003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100470004"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100480000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100480001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100480002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100490000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100490001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100500000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100500001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100500002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100530000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100530001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100530002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100530003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100540000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100540001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100540002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100540003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100550000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100550001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100550002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100560000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100560001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100560002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100560003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100570000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100570001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100570002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100570003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100600000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100600001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100600002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000100600003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200000000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200000001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200000002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200010000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200010001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200010002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200040000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200040001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200040002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200050000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200050001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200050002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200050003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200060000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200060001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200060002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200070000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200070001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200070002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200080000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200080001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200080002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200080003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200110000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200110001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200110002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200120000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200120001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200130000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200130001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200140000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200140001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200140002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200140003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200150000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200150001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200180000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200180001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200190000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200190001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200190002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200190003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200210000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200210001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200210002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200210003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200220000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200220001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200220002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200250000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200250001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200250002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200270000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200270001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200280000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200280001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200320000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200320001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200320002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200320003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200320004"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200330000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200330001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200330002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200330003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200330004"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200340000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200340001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200340002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200340003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200350000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200350001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200350002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200350003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200350004"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200360000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200360001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200360002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200390000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200390001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200400000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200410000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200420000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200420001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200420002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200430000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200430001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200430002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200460000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200460001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200460002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200470000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200470001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200480000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200480001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200480002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200490000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200500000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200500001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200530000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200530001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200530002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200530003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200540000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200540001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200540002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200540003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200550000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200550001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200560000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200570000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200570001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200570002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200570003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200600000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200600001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000200600002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300000000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300000001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300000002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300010000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300010001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300010002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300040000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300040001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300050000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300060000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300060001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300060002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300060003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300070000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300070001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300070002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300070003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300080000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300080001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300080002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300110000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300110001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300110002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300110003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300120000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300120001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300120002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300120003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300130000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300130001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300130002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300140000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300140001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300140002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300150000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300150001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300180000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300180001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300180002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300190000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300210000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300210001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300210002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300210003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300220000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300220001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300250000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300250001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300260000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300260001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300270000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300280000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300280001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300280002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300290000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300320000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300320001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300330000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300330001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300340000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300340001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300340002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300350000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300350001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300350002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300350003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300350004"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300360000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300360001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300360002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300400000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300400001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300400002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300430000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300430001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300430002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300460000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300460001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300460002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300460003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300460004"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300470000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300470001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300470002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300480000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300490000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300490001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300490002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300490003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300500000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300500001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300500002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300530000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300530001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300530002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300540000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300540001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300550000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300550001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300570000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300570001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300570002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300600000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000300600001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400000000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400000001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400000002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400010000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400010001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400010002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400010003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400040000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400050000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400050001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400060000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400060001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400060002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400070000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400070001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400070002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400070003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400110000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400120000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400130000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400130001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400130002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400130003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400140000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400140001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400140002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400140003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400150000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400150001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400150002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400180000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400180001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400180002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400190000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400190001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400190002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400190003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400200000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400200001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400200002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400200003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400210000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400210001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400210002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400210003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400210004"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400220000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400220001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400220002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400260000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400260001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400260002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400260003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400260004"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400270000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400270001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400270002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400280000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400280001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400280002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400290000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400320000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400320001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400320002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400330000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400330001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400330002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400330003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400340000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400340001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400360000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400390000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400400000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400410000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400410001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400410002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400420000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400430000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400460000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400460001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400460002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400460003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400470000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400470001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400470002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400480000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400490000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400490001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400500000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400500001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400500002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400500003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400540000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400540001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400540002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400540003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400550000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400550001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400600000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400600001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000400600002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500000000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500000001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500000002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500010000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500010001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500010002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500040000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500040001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500050000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500050001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500050002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500050003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500060000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500070000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500080000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500080001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500110000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500120000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500120001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500120002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500130000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500140000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500180000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500180001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500180002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500180003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500190000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500190001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500190002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500200000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500200001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500200002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500200003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500210000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500210001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500210002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500210003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500210004"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500220000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500220001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500220002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500250000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500250001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500260000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500260001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500260002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500260003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500260004"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500270000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500270001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500270002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500270003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500280000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500280001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500280002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500280003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500290000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500290001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500320000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500330000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500330001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500330002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500330003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500340000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500350000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500350001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500350002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500350003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500390000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500390001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500400000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500400001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500410000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500410001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500410002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500410003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500410004"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500430000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500460000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500460001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500470000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500470001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500480000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500480001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500480002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500490000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500490001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500500000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500500001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500500002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500530000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500530001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500530002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500540000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500550000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500550001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500550002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500570000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500570001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500570002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500600000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500600001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500600002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000500600003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600010000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600010001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600010002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600040000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600040001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600060000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600070000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600070001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600070002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600080000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600110000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600110001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600110002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600110003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600120000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600120001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600130000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600130001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600130002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600130003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600140000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600140001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600180000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600180001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600180002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600190000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600190001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600190002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600200000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600210000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600210001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600210002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600210003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600220000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600220001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600220002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600220003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600220004"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600250000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600250001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600250002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600250003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600270000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600270001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600270002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600280000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600280001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600290000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600290001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600290002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600320000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600320001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600320002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600350000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600350001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600350002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600350003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600350004"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600360000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600360001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600360002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600390000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600410000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600410001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600410002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600420000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600420001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600430000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600430001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600430002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600430003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600460000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600470000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600470001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600490000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600490001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600490002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600490003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600500000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600500001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600530000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600540000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600540001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600540002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600540003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600550000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600570000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600570001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600570002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000600570003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700000000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700000001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700000002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700000003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700010000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700010001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700040000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700040001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700040002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700050000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700060000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700060001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700070000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700080000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700080001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700110000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700110001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700110002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700120000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700120001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700120002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700120003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700130000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700140000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700140001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700140002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700140003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700150000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700150001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700150002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700150003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700200000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700200001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700210000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700210001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700250000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700250001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700250002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700260000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700260001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700260002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700270000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700270001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700280000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700280001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700290000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700290001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700290002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700290003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700290004"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700320000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700320001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700320002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700320003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700330000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700330001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700330002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700340000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700350000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700350001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700360000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700360001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700390000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700390001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700390002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700400000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700410000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700410001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700410002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700410003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700430000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700430001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700430002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700430003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700430004"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700460000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700460001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700460002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700460003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700460004"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700470000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700480000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700480001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700480002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700480003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700480004"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700490000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700490001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700500000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700530000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700530001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700530002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700540000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700540001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700540002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700560000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700560001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700560002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700570000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700570001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700600000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000700600001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800000000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800010000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800040000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800040001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800040002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800040003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800040004"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800050000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800050001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800060000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800060001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800070000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800070001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800070002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800070003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800080000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800110000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800110001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800110002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800110003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800130000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800130001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800140000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800140001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800140002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800150000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800150001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800180000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800180001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800180002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800190000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800190001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800190002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800190003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800200000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800200001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800210000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800220000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800220001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800220002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800250000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800250001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800250002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800250003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800250004"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800260000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800260001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800270000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800270001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800270002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800270003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800280000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800280001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800280002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800290000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800290001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800330000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800330001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800330002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800330003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800330004"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800340000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800340001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800340002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800360000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800360001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800360002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800360003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800360004"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800390000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800390001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800390002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800390003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800390004"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800400000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800400001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800400002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800410000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800410001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800410002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800420000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800420001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800420002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800420003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800420004"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800430000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800430001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800430002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800430003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800460000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800460001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800470000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800470001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800470002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800490000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800490001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800490002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800490003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800530000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800540000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800550000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800550001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800550002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800560000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800560001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800560002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800570000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800570001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800570002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800570003"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800600000"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800600001"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TodoTasks",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000800600002"),
                columns: new[] { "Category", "SubCategory" },
                values: new object[] { null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "TodoTasks");

            migrationBuilder.DropColumn(
                name: "SubCategory",
                table: "TodoTasks");
        }
    }
}
