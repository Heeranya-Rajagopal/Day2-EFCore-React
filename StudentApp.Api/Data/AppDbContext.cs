using Microsoft.EntityFrameworkCore;
using StudentApp.Api.Models;

namespace StudentApp.Api.Data;

/// <summary>
/// The DbContext is the central EF Core class: it holds the DbSets (tables) and
/// describes the schema. Code First: the database is generated from THIS code,
/// using migrations (Add-Migration / Update-Database).
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Student> Students => Set<Student>();

    // Fluent API: entity relationships, constraints, indexes and seed data.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users", table =>
                table.HasCheckConstraint("CK_Users_Designation", "[Designation] IN ('Teacher', 'Student')"));

            entity.HasKey(u => u.Id);
            entity.Property(u => u.Name).IsRequired().HasMaxLength(100);
            entity.Property(u => u.DateOfBirth).HasColumnType("date");
            entity.Property(u => u.Designation).IsRequired().HasMaxLength(20);
            entity.Property(u => u.Email).IsRequired().HasMaxLength(150);
            entity.Property(u => u.PasswordHash).IsRequired().HasMaxLength(200);

            // One account per email address
            entity.HasIndex(u => u.Email).IsUnique();

            entity.HasData(SeedData.Users);
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.ToTable("Students", table =>
                table.HasCheckConstraint("CK_Students_Marks", "[Marks] >= 0 AND [Marks] <= 100"));

            entity.HasKey(s => s.Id);
            entity.Property(s => s.Name).IsRequired().HasMaxLength(100);
            entity.Property(s => s.Course).IsRequired().HasMaxLength(100);

            entity.HasData(SeedData.Students);
        });
    }
}
