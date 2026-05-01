using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ForecourtEPOS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSiteGroupsAndSites : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "SiteGroups",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "North");

            migrationBuilder.InsertData(
                table: "SiteGroups",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 2, "South" },
                    { 3, "East" },
                    { 4, "West" }
                });

            migrationBuilder.UpdateData(
                table: "Sites",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Manchester Central");

            migrationBuilder.UpdateData(
                table: "Sites",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Leeds Headingley");

            migrationBuilder.InsertData(
                table: "Sites",
                columns: new[] { "Id", "Address", "Name", "SiteGroupId" },
                values: new object[,]
                {
                    { 3, "10 Broad Street, Birmingham", "Birmingham Broad Street", 2 },
                    { 4, "5 Ocean Way, Southampton", "Southampton Docks", 2 },
                    { 5, "30 Canary Wharf, London", "London Canary Wharf", 3 },
                    { 6, "14 Castle Meadow, Norwich", "Norwich City", 3 },
                    { 7, "8 Harbourside, Bristol", "Bristol Harbourside", 4 },
                    { 8, "22 Bay Road, Cardiff", "Cardiff Bay", 4 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Sites",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Sites",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Sites",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Sites",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Sites",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Sites",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "SiteGroups",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "SiteGroups",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "SiteGroups",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.UpdateData(
                table: "SiteGroups",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "North Region");

            migrationBuilder.UpdateData(
                table: "Sites",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Site Alpha");

            migrationBuilder.UpdateData(
                table: "Sites",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Site Beta");
        }
    }
}
