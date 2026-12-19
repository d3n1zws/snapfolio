using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SnapFolio.Domain.Models;


namespace SnapFolio.Infrastructure.Configurations;

public class ImageConfiguration : IEntityTypeConfiguration<Image>
{
    public void Configure(EntityTypeBuilder<Image> builder)
    {
        builder.ToTable("Images");

        builder.HasKey(image => image.Id);
        builder.Property(image => image.Id)
            .ValueGeneratedNever();

        builder.Property(image => image.ImageURL)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(image => image.ProjectId)
            .IsRequired();

        builder.HasOne(image => image.Project)
            .WithMany(project => project.Images)
            .HasForeignKey(image => image.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
