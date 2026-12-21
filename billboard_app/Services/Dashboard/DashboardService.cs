using billboard_app.Data;
using billboard_app.Security;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;

namespace billboard_app.Services.Dashboard;

public class DashboardService : IDashboardService
{
    private readonly IDbContextFactory<ApplicationDbContext>
        _contextFactory;

    private readonly AuthenticationStateProvider
        _authenticationStateProvider;

    public DashboardService(
        IDbContextFactory<ApplicationDbContext> contextFactory,
        AuthenticationStateProvider authenticationStateProvider)
    {
        _contextFactory = contextFactory;
        _authenticationStateProvider =
            authenticationStateProvider;
    }

    private async Task EnsurePlatformAdminAsync()
    {
        var authenticationState =
            await _authenticationStateProvider
                .GetAuthenticationStateAsync();

        var user = authenticationState.User;

        if (user.Identity?.IsAuthenticated != true ||
            !user.IsInRole(ApplicationRoles.PlatformAdmin))
        {
            throw new UnauthorizedAccessException(
                "Platform Admin access is required.");
        }
    }

    public async Task<DashboardStatistics> GetStatisticsAsync()
    {
        await EnsurePlatformAdminAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var counts = await context.Companies
            .AsNoTracking()
            .GroupBy(x => x.IsActive)
            .Select(group => new
            {
                IsActive = group.Key,
                Count = group.Count()
            })
            .ToListAsync();

        return new DashboardStatistics
        {
            TotalCompanies = counts.Sum(x => x.Count),

            ActiveCompanies = counts
                .Where(x => x.IsActive)
                .Sum(x => x.Count)
        };
    }
}