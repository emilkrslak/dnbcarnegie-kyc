using KYC.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYC.Database;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.HasIndex(c => c.Ssn)
                .IsUnique();

            entity.Property(c => c.Ssn)
                .IsRequired()
                .HasMaxLength(20);
            entity.Property(c => c.FirstName)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(c => c.LastName)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(c => c.Address)
                .IsRequired()
                .HasMaxLength(200);
        });
    }
}
