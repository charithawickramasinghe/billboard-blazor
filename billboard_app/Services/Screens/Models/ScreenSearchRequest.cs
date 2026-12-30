using billboard_app.Data.Enums;

namespace billboard_app.Services.Screens.Models;

public class ScreenSearchRequest
{
    public string? SearchTerm { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsEnabled { get; set; }

    public ScreenOrientation? Orientation { get; set; }

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 10;
}