
using billboard_app.Data.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace billboard_app.Data;

public class ApplicationDbContext
    : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Company> Companies => Set<Company>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Application user configuration
        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(x => x.FirstName)
                .HasMaxLength(100);

            entity.Property(x => x.LastName)
                .HasMaxLength(100);
        });

        // Restaurant configuration
        builder.Entity<Company>(entity =>
        {
            entity.ToTable("Company");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(x => x.LegalName)
                .HasMaxLength(200);

            entity.Property(x => x.OrganizationNumber)
                .HasMaxLength(50);

            entity.Property(x => x.ContactName)
                .HasMaxLength(150);

            entity.Property(x => x.Email)
                .HasMaxLength(256);

            entity.Property(x => x.PhoneNumber)
                .HasMaxLength(50);

            entity.Property(x => x.Address)
                .HasMaxLength(300);

            entity.Property(x => x.City)
                .HasMaxLength(100);

            entity.Property(x => x.PostalCode)
                .HasMaxLength(20);

            entity.Property(x => x.CountryCode)
                .HasMaxLength(2);

            entity.Property(x => x.IsActive)
                .HasDefaultValue(true);

            entity.Property(x => x.CreatedAt)
                .IsRequired();

            entity.HasIndex(x => x.Name);
        });
    }
}
