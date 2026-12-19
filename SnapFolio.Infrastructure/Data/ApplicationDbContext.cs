using Microsoft.EntityFrameworkCore;
using SnapFolio.Domain.Models;

namespace SnapFolio.Infrastructure.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<Image> Images => Set<Image>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);

        modelBuilder.Entity<Project>().HasData(SeedData.Projects);
        modelBuilder.Entity<Image>().HasData(SeedData.Images);

        base.OnModelCreating(modelBuilder);
    }
}