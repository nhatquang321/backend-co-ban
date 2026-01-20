using Microsoft.EntityFrameworkCore;
using ThuchanhBackend.Domain.Entities;

namespace ThuchanhBackend.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options)
    {
    }

    public DbSet<Class> Classes { get; set; }
    public DbSet<Student> Students { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Class entity
        modelBuilder.Entity<Class>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
        });

        // Configure Student entity
        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            entity.Property(e => e.DateOfBirth).IsRequired();
            
            entity.HasOne(e => e.Class)
                .WithMany(c => c.Students)
                .HasForeignKey(e => e.ClassId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Seed data
        modelBuilder.Entity<Class>().HasData(
            new Class { Id = 1, Name = "SE1801", Description = "Software Engineering Class" },
            new Class { Id = 2, Name = "AI1801", Description = "Artificial Intelligence Class" }
        );

        modelBuilder.Entity<Student>().HasData(
            new Student 
            { 
                Id = 1, 
                FullName = "Nguyen Van A", 
                Email = "nguyenvana@example.com", 
                DateOfBirth = new DateTime(2000, 1, 15),
                ClassId = 1 
            },
            new Student 
            { 
                Id = 2, 
                FullName = "Tran Thi B", 
                Email = "tranthib@example.com", 
                DateOfBirth = new DateTime(2001, 3, 20),
                ClassId = 1 
            }
        );
    }
}