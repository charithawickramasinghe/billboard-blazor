namespace billboard_app.Services.Dashboard;

public interface IDashboardService
{
    Task<DashboardStatistics> GetStatisticsAsync();
}