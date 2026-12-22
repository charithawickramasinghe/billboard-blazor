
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
    public DbSet<Outlet> Outlets => Set<Outlet>();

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
        
        
        builder.Entity<Outlet>(entity =>
        {
            entity.ToTable("outlets", table =>
            {
                table.HasCheckConstraint(
                    "CK_outlets_max_screens",
                    "\"MaxScreens\" >= 0");
            });

            entity.HasKey(x => x.Id);

            entity.Property(x => x.CompanyId)
                .IsRequired();

            entity.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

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

            entity.Property(x => x.TimeZone)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(x => x.MaxScreens)
                .IsRequired();

            entity.Property(x => x.IsActive)
                .HasDefaultValue(true)
                .HasSentinel(true);

            entity.Property(x => x.CreatedAt)
                .IsRequired();

            // Company -> Outlets relationship
            entity.HasOne(x => x.Company)
                .WithMany(x => x.Outlets)
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Database indexes
            entity.HasIndex(x => x.CompanyId);

            entity.HasIndex(x => new
            {
                x.CompanyId,
                x.Name
            });
        });

    }
}
