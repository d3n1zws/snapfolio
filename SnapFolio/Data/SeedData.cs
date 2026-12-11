using SnapFolio.Models;
using SnapFolio.Models.Enums;

namespace SnapFolio.Data;

public static class SeedData
{
    public static readonly Project[] Projects =
    [
        new()
        {
            Id = Guid.Parse("d8f1c6b1-0b3d-4c7e-9f4b-1a2e3d4c5b61"),
            Title = "Capturing Moments",
            Description = "A photography project focused on preserving meaningful moments.",
            Category = "Photography",
            MainImageURL = "/assets/img/portfolio/portfolio-portrait-1.webp",
            Date = new DateOnly(2024, 1, 15),
            ProjectType = ProjectType.Photography,
            MyProperty = 0
        },
        new()
        {
            Id = Guid.Parse("a2b3c4d5-e6f7-4890-ab12-cd34ef567890"),
            Title = "Woodcraft Design",
            Description = "A web design project inspired by natural materials and craftsmanship.",
            Category = "Web Design",
            MainImageURL = "/assets/img/portfolio/portfolio-2.webp",
            Date = new DateOnly(2024, 2, 20),
            ProjectType = ProjectType.Design,
            MyProperty = 0
        },
        new()
        {
            Id = Guid.Parse("b3c4d5e6-f789-4012-bcde-345678901234"),
            Title = "Classic Beauty",
            Description = "An automotive photography project celebrating timeless design.",
            Category = "Automotive",
            MainImageURL = "/assets/img/portfolio/portfolio-portrait-2.webp",
            Date = new DateOnly(2024, 3, 10),
            ProjectType = ProjectType.Automotive,
            MyProperty = 0
        },
        new()
        {
            Id = Guid.Parse("c4d5e6f7-8901-4234-cdef-456789012345"),
            Title = "Natural Growth",
            Description = "A nature project exploring organic forms and peaceful landscapes.",
            Category = "Nature",
            MainImageURL = "/assets/img/portfolio/portfolio-portrait-4.webp",
            Date = new DateOnly(2024, 4, 5),
            ProjectType = ProjectType.Nature,
            MyProperty = 0
        },
        new()
        {
            Id = Guid.Parse("e5f6a7b8-9012-4345-def0-567890123456"),
            Title = "Urban Stories",
            Description = "A photography project documenting everyday life in the city.",
            Category = "Photography",
            MainImageURL = "/assets/img/portfolio/portfolio-5.webp",
            Date = new DateOnly(2024, 5, 12),
            ProjectType = ProjectType.Photography,
            MyProperty = 0
        },
        new()
        {
            Id = Guid.Parse("f6a7b8c9-0123-4456-ef01-678901234567"),
            Title = "Digital Experience",
            Description = "A modern digital design project focused on a clear user experience.",
            Category = "Web Design",
            MainImageURL = "/assets/img/portfolio/portfolio-6.webp",
            Date = new DateOnly(2024, 6, 18),
            ProjectType = ProjectType.Design,
            MyProperty = 0
        }
    ];

    public static readonly Image[] Images =
    [
        new()
        {
            Id = Guid.Parse("11111111-2222-4333-8444-555555555555"),
            ImageURL = "/assets/img/portfolio/portfolio-portrait-1.webp",
            ProjectId = Projects[0].Id
        },
        new()
        {
            Id = Guid.Parse("22222222-3333-4444-8555-666666666666"),
            ImageURL = "/assets/img/portfolio/portfolio-2.webp",
            ProjectId = Projects[1].Id
        },
        new()
        {
            Id = Guid.Parse("33333333-4444-4555-8666-777777777777"),
            ImageURL = "/assets/img/portfolio/portfolio-portrait-2.webp",
            ProjectId = Projects[2].Id
        },
        new()
        {
            Id = Guid.Parse("44444444-5555-4666-8777-888888888888"),
            ImageURL = "/assets/img/portfolio/portfolio-portrait-4.webp",
            ProjectId = Projects[3].Id
        },
        new()
        {
            Id = Guid.Parse("55555555-6666-4777-8888-999999999999"),
            ImageURL = "/assets/img/portfolio/portfolio-5.webp",
            ProjectId = Projects[4].Id
        },
        new()
        {
            Id = Guid.Parse("66666666-7777-4888-9999-aaaaaaaaaaaa"),
            ImageURL = "/assets/img/portfolio/portfolio-6.webp",
            ProjectId = Projects[5].Id
        },
        new()
        {
            Id = Guid.Parse("77777777-8888-4999-aaaa-bbbbbbbbbbbb"),
            ImageURL = "/assets/img/portfolio/portfolio-1.webp",
            ProjectId = Projects[0].Id
        },
        new()
        {
            Id = Guid.Parse("88888888-9999-4aaa-bbbb-cccccccccccc"),
            ImageURL = "/assets/img/portfolio/portfolio-7.webp",
            ProjectId = Projects[4].Id
        },
        new()
        {
            Id = Guid.Parse("99999999-aaaa-4bbb-cccc-dddddddddddd"),
            ImageURL = "/assets/img/portfolio/portfolio-10.webp",
            ProjectId = Projects[5].Id
        }
    ];
}
