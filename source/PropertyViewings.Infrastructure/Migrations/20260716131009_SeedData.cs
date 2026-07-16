using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PropertyViewings.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Properties",
                columns: new[] { "Id", "Address", "Name" },
                values: new object[,]
                {
                    { 3, "7 Docklands Way, Bristol, BS1 4RB", "Harbour View" },
                    { 4, "31 Maple Street, Birmingham, B1 1BB", "Maple House" },
                    { 5, "5 Stables Yard, Edinburgh, EH1 1YZ", "The Coach House" },
                    { 6, "12 Mill Lane, Leeds, LS1 5DL", "Riverside Loft" },
                    { 7, "9 Blossom Road, Oxford, OX1 2AB", "Orchard Cottage" },
                    { 8, "3 Cobblestone Court, Bath, BA1 1LZ", "The Mews" },
                    { 9, "88 Manor Drive, Nottingham, NG1 6HF", "Highfield Manor" },
                    { 10, "1 Estate Road, York, YO1 9WX", "The Gatehouse" }
                });

            migrationBuilder.InsertData(
                table: "Viewings",
                columns: new[] { "Id", "CreatedDate", "EndTime", "PropertyId", "StartTime", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 5, 20, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 6, 2, 9, 30, 0, 0, DateTimeKind.Utc), 1, new DateTime(2025, 6, 2, 9, 0, 0, 0, DateTimeKind.Utc), "user-001" },
                    { 2, new DateTime(2025, 5, 21, 9, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 6, 2, 11, 30, 0, 0, DateTimeKind.Utc), 1, new DateTime(2025, 6, 2, 11, 0, 0, 0, DateTimeKind.Utc), "user-002" },
                    { 3, new DateTime(2025, 5, 22, 11, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 6, 3, 10, 30, 0, 0, DateTimeKind.Utc), 2, new DateTime(2025, 6, 3, 10, 0, 0, 0, DateTimeKind.Utc), "user-003" },
                    { 4, new DateTime(2025, 5, 22, 14, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 6, 3, 15, 0, 0, 0, DateTimeKind.Utc), 2, new DateTime(2025, 6, 3, 14, 30, 0, 0, DateTimeKind.Utc), "user-004" },
                    { 5, new DateTime(2025, 5, 23, 8, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 6, 4, 13, 30, 0, 0, DateTimeKind.Utc), 3, new DateTime(2025, 6, 4, 13, 0, 0, 0, DateTimeKind.Utc), "user-005" },
                    { 6, new DateTime(2025, 5, 24, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 6, 5, 16, 0, 0, 0, DateTimeKind.Utc), 4, new DateTime(2025, 6, 5, 15, 30, 0, 0, DateTimeKind.Utc), "user-006" },
                    { 7, new DateTime(2025, 5, 25, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 6, 6, 10, 0, 0, 0, DateTimeKind.Utc), 5, new DateTime(2025, 6, 6, 9, 30, 0, 0, DateTimeKind.Utc), "user-007" },
                    { 8, new DateTime(2025, 5, 26, 16, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 6, 9, 12, 30, 0, 0, DateTimeKind.Utc), 6, new DateTime(2025, 6, 9, 12, 0, 0, 0, DateTimeKind.Utc), "user-008" },
                    { 9, new DateTime(2025, 5, 27, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 6, 10, 16, 30, 0, 0, DateTimeKind.Utc), 8, new DateTime(2025, 6, 10, 16, 0, 0, 0, DateTimeKind.Utc), "user-009" },
                    { 10, new DateTime(2025, 5, 28, 9, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 6, 11, 20, 0, 0, 0, DateTimeKind.Utc), 10, new DateTime(2025, 6, 11, 19, 30, 0, 0, DateTimeKind.Utc), "user-010" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Properties",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Properties",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Viewings",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Viewings",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Viewings",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Viewings",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Viewings",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Viewings",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Viewings",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Viewings",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Viewings",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Viewings",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Properties",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Properties",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Properties",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Properties",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Properties",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Properties",
                keyColumn: "Id",
                keyValue: 10);
        }
    }
}
