using Microsoft.EntityFrameworkCore;
using AgentDemo.Api.Models;

namespace AgentDemo.Api.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<IncentivePeriod> IncentivePeriods { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<IncentivePeriod>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd();

            entity.Property(e => e.StartDate)
                .IsRequired();

            entity.Property(e => e.EndDate)
                .IsRequired();

            entity.Property(e => e.LastModifiedDate)
                .HasColumnType("timestamptz")
                .HasDefaultValueSql("NOW()");

            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false);

            // Add index for soft delete queries
            entity.HasIndex(e => e.IsDeleted);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd();

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(255);

            // Add unique constraint on Email
            entity.HasIndex(e => e.Email)
                .IsUnique();
        });
    }
}