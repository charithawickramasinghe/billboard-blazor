namespace billboard_app.Services.Dashboard;

public class DashboardStatistics
{
    // Company Statistics

    public int TotalCompanies { get; set; }

    public int ActiveCompanies { get; set; }

    public int InactiveCompanies =>
        TotalCompanies - ActiveCompanies;

    public double ActivationRate =>
        TotalCompanies == 0
            ? 0
            : Math.Round(
                ActiveCompanies * 100.0 / TotalCompanies,
                1);

    // Outlet Statistics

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
                ActiveOutlets * 100.0 / TotalOutlets,
                1);

    public double OutletEnabledRate =>
        TotalOutlets == 0
            ? 0
            : Math.Round(
                EnabledOutlets * 100.0 / TotalOutlets,
                1);
}