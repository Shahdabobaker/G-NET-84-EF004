using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace G_NET_84_EF004.Migrations
{
    /// <inheritdoc />
    public partial class SeedBranchesAndManagers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Managers",
                columns: new[] { "Id", "Email", "FullName", "HireDate", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "omar.hassan@nationalbank.com", "Omar Hassan", new DateTime(2018, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "01011111111" },
                    { 2, "sara.mahmoud@nationalbank.com", "Sara Mahmoud", new DateTime(2020, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "01022222222" },
                    { 3, "khaled.ibrahim@nationalbank.com", "Khaled Ibrahim", new DateTime(2021, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "01033333333" }
                });

            migrationBuilder.InsertData(
                table: "Branches",
                columns: new[] { "Code", "Address", "ManagerId", "Name", "PhoneNumber" },
                values: new object[,]
                {
                    { "ALX-01", "45 Corniche Road, Alexandria", 2, "Alexandria Branch", "0345550002" },
                    { "CAI-01", "12 Tahrir Square, Cairo", 1, "Cairo Main Branch", "0225550001" },
                    { "GIZ-01", "8 Pyramids Street, Giza", 3, "Giza Branch", "0235550003" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "ALX-01");

            migrationBuilder.DeleteData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "CAI-01");

            migrationBuilder.DeleteData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "GIZ-01");

            migrationBuilder.DeleteData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
