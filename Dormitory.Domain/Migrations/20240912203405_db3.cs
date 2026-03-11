using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Dormitory.Domain.Migrations
{
    /// <inheritdoc />
    public partial class db3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "903d86ce-b678-43fb-b169-fb639fc93b87");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "b3eb5a70-def9-4717-90d0-5b8d1f9a57bf");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "77d2c480-8140-4029-9ef2-829bc563a189", null, "User", "USER" },
                    { "cdcb8a35-5cc7-4634-896d-2993071fbada", null, "Admin", "ADMIN" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
                    { "903d86ce-b678-43fb-b169-fb639fc93b87", null, "Admin", "ADMIN" },
                    { "b3eb5a70-def9-4717-90d0-5b8d1f9a57bf", null, "User", "USER" }
                });
        }
    }
}
