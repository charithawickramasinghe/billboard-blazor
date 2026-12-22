namespace billboard_app.Data.Entities;

public class Company
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public string? LegalName { get; set; }

    public string? OrganizationNumber { get; set; }

    public string? ContactName { get; set; }

    public string? Email { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? PostalCode { get; set; }

    public string? CountryCode { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
    
    // Navigation property
    public ICollection<Outlet> Outlets { get; set; } = new List<Outlet>();
    public ICollection<Screen> Screens { get; set; } = new List<Screen>();
}
