using billboard_app.Data.Entities;

namespace billboard_app.Services.Outlets.Models;

public class OutletSearchResult
{
    public List<Outlet> Items { get; set; } = new();

    public int TotalCount { get; set; }

    public int ActiveCount { get; set; }

    public int InactiveCount { get; set; }

    public long AllocatedScreenCapacity { get; set; }

    public int FilteredCount { get; set; }

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 10;

    public int TotalPages =>
        Math.Max(
            1,
            (int)Math.Ceiling(
                FilteredCount / (double)PageSize));

    public bool HasPreviousPage =>
        PageNumber > 1;

    public bool HasNextPage =>
        PageNumber < TotalPages;
}