namespace billboard_app.Services.Dashboard;

public class DashboardStatistics
{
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
}