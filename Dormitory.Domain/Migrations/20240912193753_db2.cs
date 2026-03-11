using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Dormitory.Domain.Migrations
{
    /// <inheritdoc />
    public partial class db2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
                    { "903d86ce-b678-43fb-b169-fb639fc93b87", null, "Admin", "ADMIN" },
                    { "b3eb5a70-def9-4717-90d0-5b8d1f9a57bf", null, "User", "USER" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
                    { "3216adeb-fe92-4fa4-b2f7-c0eacc4d84ff", null, "User", "USER" },
                    { "b032833e-9038-4b42-bf20-4eba036756a9", null, "Admin", "ADMIN" }
                });
        }
    }
}
