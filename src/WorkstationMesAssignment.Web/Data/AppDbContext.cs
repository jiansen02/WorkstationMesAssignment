using Microsoft.EntityFrameworkCore;
using WorkstationMesAssignment.Web.Models;

namespace WorkstationMesAssignment.Web.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Workstation> Workstations => Set<Workstation>();
    public DbSet<Package> Packages => Set<Package>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Workstation>(entity =>
        {
            entity.HasKey(workstation => workstation.Id);
            entity.Property(workstation => workstation.Name)
                .HasMaxLength(20)
                .IsRequired();
            entity.HasIndex(workstation => workstation.Name).IsUnique();
        });

        modelBuilder.Entity<Package>(entity =>
        {
            entity.HasKey(package => package.Id);
            entity.Property(package => package.PackageIcn)
                .HasMaxLength(20)
                .IsRequired();
            entity.Property(package => package.ProductionRunId)
                .HasMaxLength(30)
                .IsRequired();
            entity.Property(package => package.QueueCode)
                .HasMaxLength(20)
                .IsRequired();
            entity.Property(package => package.LayerCode)
                .HasMaxLength(5)
                .IsRequired();
            entity.Property(package => package.Status)
                .HasMaxLength(10)
                .IsRequired();

            entity.HasOne(package => package.Workstation)
                .WithMany(workstation => workstation.Packages)
                .HasForeignKey(package => package.WorkstationId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}

