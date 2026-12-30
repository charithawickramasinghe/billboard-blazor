using billboard_app.Data.Entities;
using billboard_app.Services.Screens.Models;

namespace billboard_app.Services.Screens;

public interface IScreenService
{
    Task<List<Screen>> GetByOutletIdAsync(
        Guid companyId,
        Guid outletId);

    Task<Screen?> GetByIdAsync(
        Guid companyId,
        Guid outletId,
        Guid screenId);

    Task<Guid> CreateAsync(
        Guid companyId,
        Guid outletId,
        CreateScreenRequest request);

    Task<bool> UpdateAsync(
        Guid companyId,
        Guid outletId,
        Guid screenId,
        UpdateScreenRequest request);

    Task<bool> SetActiveStatusAsync(
        Guid companyId,
        Guid outletId,
        Guid screenId,
        bool isActive);
    
    Task<ScreenSearchResult> SearchAsync(
        Guid companyId,
        Guid outletId,
        ScreenSearchRequest request);
}