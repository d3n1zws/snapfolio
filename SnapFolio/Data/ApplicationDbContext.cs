using Microsoft.EntityFrameworkCore;

namespace SnapFolio.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Models.Project> Projects => Set<Models.Project>();
    public DbSet<Models.Image> Images => Set<Models.Image>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        modelBuilder.Entity<Models.Project>().HasData(SeedData.Projects);
        modelBuilder.Entity<Models.Image>().HasData(SeedData.Images);
        base.OnModelCreating(modelBuilder);
    }
}
