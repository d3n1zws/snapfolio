using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SnapFolio.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedPortfolioData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Projects",
                columns: new[] { "Id", "Category", "Date", "Description", "MainImageURL", "MyProperty", "ProjectType", "Title" },
                values: new object[,]
                {
                    { new Guid("a2b3c4d5-e6f7-4890-ab12-cd34ef567890"), "Web Design", new DateOnly(2024, 2, 20), "A web design project inspired by natural materials and craftsmanship.", "/assets/img/portfolio/portfolio-2.webp", 0, 1, "Woodcraft Design" },
                    { new Guid("b3c4d5e6-f789-4012-bcde-345678901234"), "Automotive", new DateOnly(2024, 3, 10), "An automotive photography project celebrating timeless design.", "/assets/img/portfolio/portfolio-portrait-2.webp", 0, 2, "Classic Beauty" },
                    { new Guid("c4d5e6f7-8901-4234-cdef-456789012345"), "Nature", new DateOnly(2024, 4, 5), "A nature project exploring organic forms and peaceful landscapes.", "/assets/img/portfolio/portfolio-portrait-4.webp", 0, 3, "Natural Growth" },
                    { new Guid("d8f1c6b1-0b3d-4c7e-9f4b-1a2e3d4c5b61"), "Photography", new DateOnly(2024, 1, 15), "A photography project focused on preserving meaningful moments.", "/assets/img/portfolio/portfolio-portrait-1.webp", 0, 0, "Capturing Moments" },
                    { new Guid("e5f6a7b8-9012-4345-def0-567890123456"), "Photography", new DateOnly(2024, 5, 12), "A photography project documenting everyday life in the city.", "/assets/img/portfolio/portfolio-5.webp", 0, 0, "Urban Stories" },
                    { new Guid("f6a7b8c9-0123-4456-ef01-678901234567"), "Web Design", new DateOnly(2024, 6, 18), "A modern digital design project focused on a clear user experience.", "/assets/img/portfolio/portfolio-6.webp", 0, 1, "Digital Experience" }
                });

            migrationBuilder.InsertData(
                table: "Images",
                columns: new[] { "Id", "ImageURL", "ProjectId" },
                values: new object[,]
                {
                    { new Guid("11111111-2222-4333-8444-555555555555"), "/assets/img/portfolio/portfolio-portrait-1.webp", new Guid("d8f1c6b1-0b3d-4c7e-9f4b-1a2e3d4c5b61") },
                    { new Guid("22222222-3333-4444-8555-666666666666"), "/assets/img/portfolio/portfolio-2.webp", new Guid("a2b3c4d5-e6f7-4890-ab12-cd34ef567890") },
                    { new Guid("33333333-4444-4555-8666-777777777777"), "/assets/img/portfolio/portfolio-portrait-2.webp", new Guid("b3c4d5e6-f789-4012-bcde-345678901234") },
                    { new Guid("44444444-5555-4666-8777-888888888888"), "/assets/img/portfolio/portfolio-portrait-4.webp", new Guid("c4d5e6f7-8901-4234-cdef-456789012345") },
                    { new Guid("55555555-6666-4777-8888-999999999999"), "/assets/img/portfolio/portfolio-5.webp", new Guid("e5f6a7b8-9012-4345-def0-567890123456") },
                    { new Guid("66666666-7777-4888-9999-aaaaaaaaaaaa"), "/assets/img/portfolio/portfolio-6.webp", new Guid("f6a7b8c9-0123-4456-ef01-678901234567") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("11111111-2222-4333-8444-555555555555"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("22222222-3333-4444-8555-666666666666"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("33333333-4444-4555-8666-777777777777"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("44444444-5555-4666-8777-888888888888"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("55555555-6666-4777-8888-999999999999"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("66666666-7777-4888-9999-aaaaaaaaaaaa"));

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: new Guid("a2b3c4d5-e6f7-4890-ab12-cd34ef567890"));

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: new Guid("b3c4d5e6-f789-4012-bcde-345678901234"));

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: new Guid("c4d5e6f7-8901-4234-cdef-456789012345"));

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: new Guid("d8f1c6b1-0b3d-4c7e-9f4b-1a2e3d4c5b61"));

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: new Guid("e5f6a7b8-9012-4345-def0-567890123456"));

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: new Guid("f6a7b8c9-0123-4456-ef01-678901234567"));
        }
    }
}
