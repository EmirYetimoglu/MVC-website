using Microsoft.EntityFrameworkCore;
using MvcWebsite.Models;

namespace MvcWebsite.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Volunteer> Volunteers => Set<Volunteer>();
    public DbSet<Car> Cars => Set<Car>();
    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
    public DbSet<JobApplication> JobApplications => Set<JobApplication>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Car>().Property(c => c.Price).HasPrecision(18, 2);
        modelBuilder.Entity<InventoryItem>().Property(i => i.Price).HasPrecision(18, 2);
        modelBuilder.Entity<JobApplication>().Property(j => j.DesiredSalary).HasPrecision(18, 2);

        if (Database.IsSqlite())
        {
            // SQLite has no decimal type. Store money as REAL so it can be sorted and compared in SQL.
            modelBuilder.Entity<Car>().Property(c => c.Price).HasConversion<double?>();
            modelBuilder.Entity<InventoryItem>().Property(i => i.Price).HasConversion<double>();
            modelBuilder.Entity<JobApplication>().Property(j => j.DesiredSalary).HasConversion<double?>();
        }
    }
}
