using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Dormitory.Domain.Migrations
{
    /// <inheritdoc />
    public partial class db10 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2eef6665-f45f-4272-b4ad-304c545e6659");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "32d01ab0-4a8a-46f6-b4ae-d874c34ef097");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "c31ad291-07ae-485e-a2f1-22e1fa3a7279", null, "User", "USER" },
                    { "fbf67009-52b9-4fd6-84c7-eb88460a6d9f", null, "Admin", "ADMIN" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
                    { "2eef6665-f45f-4272-b4ad-304c545e6659", null, "User", "USER" },
                    { "32d01ab0-4a8a-46f6-b4ae-d874c34ef097", null, "Admin", "ADMIN" }
                });
        }
    }
}
