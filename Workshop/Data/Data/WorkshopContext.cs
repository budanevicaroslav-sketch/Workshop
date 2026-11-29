using Microsoft.EntityFrameworkCore;
using Workshop.Models;

namespace Workshop.Data;

public class WorkshopContext : DbContext
{
    public WorkshopContext(DbContextOptions<WorkshopContext> options)
        : base(options) { }

    public DbSet<WorkshopProject> WorkshopProjects => Set<WorkshopProject>();
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<Master> Masters => Set<Master>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<WorkshopProject>().Property(x => x.MaterialCost).HasConversion<double>();
        b.Entity<WorkshopProject>().Property(x => x.SalePrice).HasConversion<double>();

        b.Entity<WorkshopProject>()
            .HasIndex(x => new { x.ProductName, x.StartedOn })
            .IsUnique();

        b.Entity<WorkshopProject>()
            .HasOne(x => x.ProductCategory)
            .WithMany()
            .HasForeignKey(x => x.ProductCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Entity<WorkshopProject>()
            .HasOne(x => x.Master)
            .WithMany()
            .HasForeignKey(x => x.MasterId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}