using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SnapFolio.Models;

namespace SnapFolio.Configurations;

public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("Projects");

        builder.HasKey(project => project.Id);
        builder.Property(project => project.Id)
            .ValueGeneratedNever();

        builder.Property(project => project.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(project => project.Description)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(project => project.Category)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(project => project.MainImageURL)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(project => project.Date)
            .HasColumnType("date");

        builder.Property(project => project.ProjectType)
            .HasConversion<int>();

        builder.Property(project => project.MyProperty)
            .IsRequired();
    }
}
