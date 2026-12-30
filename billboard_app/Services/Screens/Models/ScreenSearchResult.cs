using billboard_app.Data.Entities;

namespace billboard_app.Services.Screens.Models;

public class ScreenSearchResult
{
    public List<Screen> Items { get; set; } = new();

    public int TotalCount { get; set; }

    public int ActiveCount { get; set; }

    public int InactiveCount =>
        TotalCount - ActiveCount;

    public int EnabledCount { get; set; }

    public int SuspendedCount =>
        TotalCount - EnabledCount;

    public int NeverConnectedCount { get; set; }

    public int FilteredCount { get; set; }

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 10;

    public int TotalPages =>
        Math.Max(
            1,
            (int)Math.Ceiling(
                FilteredCount /
                (double)Math.Max(1, PageSize)));

    public bool HasPreviousPage =>
        PageNumber > 1;

    public bool HasNextPage =>
        PageNumber < TotalPages;

    public int FirstItemNumber =>
        FilteredCount == 0
            ? 0
            : (PageNumber - 1) * PageSize + 1;

    public int LastItemNumber =>
        FilteredCount == 0
            ? 0
            : (PageNumber - 1) * PageSize + Items.Count;
}