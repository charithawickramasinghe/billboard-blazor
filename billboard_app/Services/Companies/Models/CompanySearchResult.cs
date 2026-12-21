using billboard_app.Data.Entities;

namespace billboard_app.Services.Companies.Models;

public class CompanySearchResult
{
    public List<Company> Items { get; set; } = new();

    public int TotalCount { get; set; }

    public int ActiveCount { get; set; }

    public int InactiveCount { get; set; }

    public int FilteredCount { get; set; }

    public int PageNumber { get; set; }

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