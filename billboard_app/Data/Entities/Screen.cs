using billboard_app.Data.Enums;

namespace billboard_app.Data.Entities;

public class Screen
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CompanyId { get; set; }

    public Guid OutletId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? Location { get; set; }

    public ScreenOrientation Orientation { get; set; }
        = ScreenOrientation.Landscape;

    public int? ResolutionWidth { get; set; }

    public int? ResolutionHeight { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime? LastSeenAt { get; set; }

    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // Navigation properties

    public Company Company { get; set; } = null!;

    public Outlet Outlet { get; set; } = null!;
}