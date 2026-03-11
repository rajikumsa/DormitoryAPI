using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Dormitory.Domain.Migrations
{
    /// <inheritdoc />
    public partial class db4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "77d2c480-8140-4029-9ef2-829bc563a189");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "cdcb8a35-5cc7-4634-896d-2993071fbada");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "efd6121b-65db-4875-b31d-ea7caadd4819", null, "Admin", "ADMIN" },
                    { "f04d62e5-446c-494e-9654-6b8e2e2170d7", null, "User", "USER" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "efd6121b-65db-4875-b31d-ea7caadd4819");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "f04d62e5-446c-494e-9654-6b8e2e2170d7");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "77d2c480-8140-4029-9ef2-829bc563a189", null, "User", "USER" },
                    { "cdcb8a35-5cc7-4634-896d-2993071fbada", null, "Admin", "ADMIN" }
                });
        }
    }
}
