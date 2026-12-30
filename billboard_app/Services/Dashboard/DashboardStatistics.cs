
namespace billboard_app.Services.Dashboard;

public class DashboardStatistics
{
    // Company statistics

    public int TotalCompanies { get; set; }

    public int ActiveCompanies { get; set; }

    public int InactiveCompanies =>
        TotalCompanies - ActiveCompanies;

    public double ActivationRate =>
        TotalCompanies == 0
            ? 0
            : Math.Round(
                ActiveCompanies * 100.0 /
                TotalCompanies, 1);


    // Outlet statistics

    public int TotalOutlets { get; set; }

    public int ActiveOutlets { get; set; }

    public int InactiveOutlets =>
        TotalOutlets - ActiveOutlets;

    public int EnabledOutlets { get; set; }

    public int SuspendedOutlets =>
        TotalOutlets - EnabledOutlets;

    public long AllocatedScreenCapacity { get; set; }

    public long EnabledScreenCapacity { get; set; }

    public double OutletActivationRate =>
        TotalOutlets == 0
            ? 0
            : Math.Round(
                ActiveOutlets * 100.0 /
                TotalOutlets, 1);

    public double OutletEnabledRate =>
        TotalOutlets == 0
            ? 0
            : Math.Round(
                EnabledOutlets * 100.0 /
                TotalOutlets, 1);


    // Screen statistics

    public int TotalScreens { get; set; }

    public int ActiveScreens { get; set; }

    public int InactiveScreens =>
        TotalScreens - ActiveScreens;

    public int EnabledScreens { get; set; }

    public int SuspendedScreens =>
        TotalScreens - EnabledScreens;

    public int NeverConnectedScreens { get; set; }

    public int PreviouslyConnectedScreens =>
        TotalScreens - NeverConnectedScreens;

    public int RegisteredScreensInEnabledOutlets
        { get; set; }


    // Screen allocation statistics

    public long AvailableScreenSlots { get; set; }

    public long EnabledAvailableScreenSlots { get; set; }

    public int OverallocatedOutlets { get; set; }

    public double ScreenAllocationUsage =>
        AllocatedScreenCapacity == 0
            ? 0
            : Math.Round(
                TotalScreens * 100.0 /
                AllocatedScreenCapacity, 1);

    public double EnabledScreenAllocationUsage =>
        EnabledScreenCapacity == 0
            ? 0
            : Math.Round(
                RegisteredScreensInEnabledOutlets *
                100.0 / EnabledScreenCapacity, 1);

    public double ScreenActivationRate =>
        TotalScreens == 0
            ? 0
            : Math.Round(
                ActiveScreens * 100.0 /
                TotalScreens, 1);

    public double ScreenEnabledRate =>
        TotalScreens == 0
            ? 0
            : Math.Round(
                EnabledScreens * 100.0 /
                TotalScreens, 1);
}
