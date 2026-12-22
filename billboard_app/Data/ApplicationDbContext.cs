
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
    public DbSet<Screen> Screens => Set<Screen>();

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
            entity.HasAlternateKey(x => new
            {
                x.CompanyId,
                x.Id
            });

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
        
        
builder.Entity<Screen>(entity =>
{
    entity.ToTable("screens", table =>
    {
        table.HasCheckConstraint(
            "CK_screens_orientation",
            "\"Orientation\" IN (0, 1)");

        table.HasCheckConstraint(
            "CK_screens_resolution",
            """
            (
                "ResolutionWidth" IS NULL
                AND "ResolutionHeight" IS NULL
            )
            OR
            (
                "ResolutionWidth" IS NOT NULL
                AND "ResolutionHeight" IS NOT NULL
                AND "ResolutionWidth" > 0
                AND "ResolutionHeight" > 0
            )
            """);
    });

    entity.HasKey(x => x.Id);

    entity.Property(x => x.CompanyId)
        .IsRequired();

    entity.Property(x => x.OutletId)
        .IsRequired();

    entity.Property(x => x.Name)
        .IsRequired()
        .HasMaxLength(200);

    entity.Property(x => x.Description)
        .HasMaxLength(1000);

    entity.Property(x => x.Location)
        .HasMaxLength(300);

    entity.Property(x => x.Orientation)
        .HasConversion<int>()
        .IsRequired();

    entity.Property(x => x.IsActive)
        .HasDefaultValue(true)
        .HasSentinel(true);

    entity.Property(x => x.CreatedAt)
        .IsRequired();

    // Company relationship

    entity.HasOne(x => x.Company)
        .WithMany(x => x.Screens)
        .HasForeignKey(x => x.CompanyId)
        .OnDelete(DeleteBehavior.Restrict);

    // Tenant-safe outlet relationship

    entity.HasOne(x => x.Outlet)
        .WithMany(x => x.Screens)
        .HasForeignKey(x => new
        {
            x.CompanyId,
            x.OutletId
        })
        .HasPrincipalKey(x => new
        {
            x.CompanyId,
            x.Id
        })
        .OnDelete(DeleteBehavior.Restrict);

    // Indexes

    entity.HasIndex(x => x.CompanyId);

    entity.HasIndex(x => x.OutletId);

    entity.HasIndex(x => new
    {
        x.CompanyId,
        x.OutletId,
        x.Name
    });
});


    }
}
