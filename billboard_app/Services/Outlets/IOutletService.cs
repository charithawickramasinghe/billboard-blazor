using billboard_app.Data.Entities;
using billboard_app.Services.Outlets.Models;

namespace billboard_app.Services.Outlets;

public interface IOutletService
{
    Task<List<Outlet>> GetByCompanyIdAsync(
        Guid companyId);

    Task<Outlet?> GetByIdAsync(
        Guid companyId,
        Guid outletId);

    Task<Guid> CreateAsync(
        Guid companyId,
        CreateOutletRequest request);

    Task<bool> UpdateAsync(
        Guid companyId,
        Guid outletId,
        UpdateOutletRequest request);

    Task<bool> SetActiveStatusAsync(
        Guid companyId,
        Guid outletId,
        bool isActive);

    Task<OutletSearchResult> SearchAsync(
        Guid companyId,
        OutletSearchRequest request);
}