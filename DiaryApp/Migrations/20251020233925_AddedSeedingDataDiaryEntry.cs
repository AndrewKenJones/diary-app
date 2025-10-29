using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DiaryApp.Migrations
{
    /// <inheritdoc />
    public partial class AddedSeedingDataDiaryEntry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "DiaryEntries",
                columns: new[] { "Id", "Content", "Created", "Title" },
                values: new object[,]
                {
                    { 1, "Went for coffee with Laura", new DateTime(2025, 10, 21, 0, 39, 25, 409, DateTimeKind.Local).AddTicks(214), "Coffee date" },
                    { 2, "Went shopping with Laura", new DateTime(2025, 10, 21, 0, 39, 25, 409, DateTimeKind.Local).AddTicks(390), "Shopping trip" },
                    { 3, "Went swimming with Laura", new DateTime(2025, 10, 21, 0, 39, 25, 409, DateTimeKind.Local).AddTicks(394), "Swimming" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "DiaryEntries",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "DiaryEntries",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "DiaryEntries",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
