
using System.Data;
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
        IDbContextFactory<ApplicationDbContext>
            contextFactory,
        AuthenticationStateProvider
            authenticationStateProvider)
    {
        _contextFactory = contextFactory;

        _authenticationStateProvider =
            authenticationStateProvider;
    }

    public async Task<DashboardStatistics>
        GetStatisticsAsync()
    {
        await EnsurePlatformAdminAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        await using var transaction =
            await context.Database.BeginTransactionAsync(
                IsolationLevel.RepeatableRead);


        // Company statistics

        var companyStatistics = await context.Companies
            .AsNoTracking()
            .GroupBy(x => 1)
            .Select(g => new
            {
                TotalCompanies = g.Count(),

                ActiveCompanies = g.Count(x =>
                    x.IsActive)
            })
            .FirstOrDefaultAsync();


        // Outlet statistics and allocation

        var outletStatistics = await context.Outlets
            .AsNoTracking()
            .Select(x => new
            {
                x.IsActive,

                IsEnabled =
                    x.IsActive &&
                    x.Company.IsActive,

                x.MaxScreens,

                RegisteredScreens =
                    x.Screens.Count()
            })
            .GroupBy(x => 1)
            .Select(g => new
            {
                TotalOutlets = g.Count(),

                ActiveOutlets = g.Count(x =>
                    x.IsActive),

                EnabledOutlets = g.Count(x =>
                    x.IsEnabled),

                AllocatedScreenCapacity = g.Sum(x =>
                    (long)x.MaxScreens),

                EnabledScreenCapacity = g.Sum(x =>
                    x.IsEnabled
                        ? (long)x.MaxScreens
                        : 0L),

                AvailableScreenSlots = g.Sum(x =>
                    x.MaxScreens > x.RegisteredScreens
                        ? (long)x.MaxScreens -
                          x.RegisteredScreens
                        : 0L),

                EnabledAvailableScreenSlots = g.Sum(x =>
                    x.IsEnabled &&
                    x.MaxScreens > x.RegisteredScreens
                        ? (long)x.MaxScreens -
                          x.RegisteredScreens
                        : 0L),

                OverallocatedOutlets = g.Count(x =>
                    x.RegisteredScreens > x.MaxScreens)
            })
            .FirstOrDefaultAsync();


        // Screen statistics

        var screenStatistics = await context.Screens
            .AsNoTracking()
            .GroupBy(x => 1)
            .Select(g => new
            {
                TotalScreens = g.Count(),

                ActiveScreens = g.Count(x =>
                    x.IsActive),

                EnabledScreens = g.Count(x =>
                    x.IsActive &&
                    x.Outlet.IsActive &&
                    x.Company.IsActive),

                NeverConnectedScreens = g.Count(x =>
                    x.LastSeenAt == null),

                RegisteredScreensInEnabledOutlets =
                    g.Count(x =>
                        x.Outlet.IsActive &&
                        x.Company.IsActive)
            })
            .FirstOrDefaultAsync();


        var statistics = new DashboardStatistics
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
                outletStatistics?.AllocatedScreenCapacity
                ?? 0,

            EnabledScreenCapacity =
                outletStatistics?.EnabledScreenCapacity
                ?? 0,

            AvailableScreenSlots =
                outletStatistics?.AvailableScreenSlots
                ?? 0,

            EnabledAvailableScreenSlots =
                outletStatistics?.EnabledAvailableScreenSlots
                ?? 0,

            OverallocatedOutlets =
                outletStatistics?.OverallocatedOutlets
                ?? 0,

            TotalScreens =
                screenStatistics?.TotalScreens ?? 0,

            ActiveScreens =
                screenStatistics?.ActiveScreens ?? 0,

            EnabledScreens =
                screenStatistics?.EnabledScreens ?? 0,

            NeverConnectedScreens =
                screenStatistics?.NeverConnectedScreens
                ?? 0,

            RegisteredScreensInEnabledOutlets =
                screenStatistics?
                    .RegisteredScreensInEnabledOutlets
                ?? 0
        };

        await transaction.CommitAsync();

        return statistics;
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
}
