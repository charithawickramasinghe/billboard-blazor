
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

        // Company Statistics

        var companyStatistics = await context.Companies
            .AsNoTracking()
            .GroupBy(x => 1)
            .Select(group => new
            {
                TotalCompanies = group.Count(),

                ActiveCompanies = group.Count(
                    x => x.IsActive)
            })
            .FirstOrDefaultAsync();

        // Outlet Statistics

        var outletStatistics = await context.Outlets
            .AsNoTracking()
            .GroupBy(x => 1)
            .Select(group => new
            {
                TotalOutlets = group.Count(),

                ActiveOutlets = group.Count(
                    x => x.IsActive),

                EnabledOutlets = group.Count(
                    x => x.IsActive &&
                         x.Company.IsActive),

                AllocatedScreenCapacity = group.Sum(
                    x => (long)x.MaxScreens),

                EnabledScreenCapacity = group.Sum(
                    x => x.IsActive && x.Company.IsActive
                        ? (long)x.MaxScreens
                        : 0L)
            })
            .FirstOrDefaultAsync();

        return new DashboardStatistics
        {
            TotalCompanies =
                companyStatistics?.TotalCompanies ?? 0,

            ActiveCompanies =
                companyStatistics?.ActiveCompanies ?? 0,

            TotalOutlets =
                outletStatistics?.TotalOutlets ?? 0,

            ActiveOutlets =
                outletStatistics?.ActiveOutlets ?? 0,

            EnabledOutlets =
                outletStatistics?.EnabledOutlets ?? 0,

            AllocatedScreenCapacity =
                outletStatistics?.AllocatedScreenCapacity ?? 0,

            EnabledScreenCapacity =
                outletStatistics?.EnabledScreenCapacity ?? 0
        };
    }
}
