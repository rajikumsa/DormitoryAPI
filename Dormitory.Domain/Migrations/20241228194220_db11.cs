using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Dormitory.Domain.Migrations
{
    /// <inheritdoc />
    public partial class db11 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "44af22f5-a967-49a6-a9bd-12ccd93399b5");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "b07040dc-68d2-4455-b201-a257fe190ce3");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "2d7af7c0-90d2-4f8e-b459-9e6789f6ffcf", null, "Admin", "ADMIN" },
                    { "61b1b24d-a61d-47d3-ba8d-ac576969458f", null, "User", "USER" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2d7af7c0-90d2-4f8e-b459-9e6789f6ffcf");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "61b1b24d-a61d-47d3-ba8d-ac576969458f");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "44af22f5-a967-49a6-a9bd-12ccd93399b5", null, "User", "USER" },
                    { "b07040dc-68d2-4455-b201-a257fe190ce3", null, "Admin", "ADMIN" }
                });
        }
    }
}
