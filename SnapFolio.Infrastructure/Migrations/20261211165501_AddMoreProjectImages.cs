using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SnapFolio.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMoreProjectImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Images",
                columns: new[] { "Id", "ImageURL", "ProjectId" },
                values: new object[,]
                {
                    { new Guid("77777777-8888-4999-aaaa-bbbbbbbbbbbb"), "/assets/img/portfolio/portfolio-1.webp", new Guid("d8f1c6b1-0b3d-4c7e-9f4b-1a2e3d4c5b61") },
                    { new Guid("88888888-9999-4aaa-bbbb-cccccccccccc"), "/assets/img/portfolio/portfolio-7.webp", new Guid("e5f6a7b8-9012-4345-def0-567890123456") },
                    { new Guid("99999999-aaaa-4bbb-cccc-dddddddddddd"), "/assets/img/portfolio/portfolio-10.webp", new Guid("f6a7b8c9-0123-4456-ef01-678901234567") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("77777777-8888-4999-aaaa-bbbbbbbbbbbb"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("88888888-9999-4aaa-bbbb-cccccccccccc"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("99999999-aaaa-4bbb-cccc-dddddddddddd"));
        }
    }
}
