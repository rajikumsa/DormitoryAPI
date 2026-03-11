using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Dormitory.Domain.Migrations
{
    /// <inheritdoc />
    public partial class db1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "c31ad291-07ae-485e-a2f1-22e1fa3a7279");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "fbf67009-52b9-4fd6-84c7-eb88460a6d9f");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "3216adeb-fe92-4fa4-b2f7-c0eacc4d84ff", null, "User", "USER" },
                    { "b032833e-9038-4b42-bf20-4eba036756a9", null, "Admin", "ADMIN" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3216adeb-fe92-4fa4-b2f7-c0eacc4d84ff");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "b032833e-9038-4b42-bf20-4eba036756a9");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "c31ad291-07ae-485e-a2f1-22e1fa3a7279", null, "User", "USER" },
                    { "fbf67009-52b9-4fd6-84c7-eb88460a6d9f", null, "Admin", "ADMIN" }
                });
        }
    }
}
