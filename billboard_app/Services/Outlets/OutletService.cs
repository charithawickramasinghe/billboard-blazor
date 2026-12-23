
using System.ComponentModel.DataAnnotations;
using billboard_app.Data;
using billboard_app.Data.Entities;
using billboard_app.Security;
using billboard_app.Services.Outlets.Models;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Data;
using billboard_app.Data.Concurrency;
using billboard_app.Services.Common;

namespace billboard_app.Services.Outlets;

public class OutletService : IOutletService
{
    private readonly IDbContextFactory<ApplicationDbContext>
        _contextFactory;

    private readonly AuthenticationStateProvider
        _authenticationStateProvider;

    public OutletService(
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

    public async Task<List<Outlet>> GetByCompanyIdAsync(
        Guid companyId)
    {
        await EnsurePlatformAdminAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        return await context.Outlets
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId)
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<Outlet?> GetByIdAsync(
        Guid companyId,
        Guid outletId)
    {
        await EnsurePlatformAdminAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        return await context.Outlets
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.CompanyId == companyId &&
                x.Id == outletId);
    }

    public async Task<Guid> CreateAsync(
        Guid companyId,
        CreateOutletRequest request)
    {
        await EnsurePlatformAdminAsync();

        ArgumentNullException.ThrowIfNull(request);

        ValidateRequest(request);

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var company = await context.Companies
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == companyId);

        if (company == null)
        {
            throw new InvalidOperationException(
                "Company does not exist.");
        }

        if (!company.IsActive)
        {
            throw new InvalidOperationException(
                "Cannot create an outlet for an inactive company.");
        }

        var outlet = new Outlet
        {
            Id = Guid.NewGuid(),
            CompanyId = companyId,
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        ApplyDetails(outlet, request);

        context.Outlets.Add(outlet);

        await context.SaveChangesAsync();

        return outlet.Id;
    }

    
    public async Task<bool> UpdateAsync(
        Guid companyId,
        Guid outletId,
        UpdateOutletRequest request)
    {
        await EnsurePlatformAdminAsync();

        ArgumentNullException.ThrowIfNull(request);

        ValidateRequest(request);

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        // Start database transaction.

        await using var transaction =
            await context.Database.BeginTransactionAsync(
                IsolationLevel.ReadCommitted);

        // Acquire the same outlet lock used
        // during screen registration.

        var outlet =
            await DatabaseLockHelper.LockOutletAsync(
                context,
                companyId,
                outletId);

        if (outlet == null)
        {
            return false;
        }

        // Count all registered screens.

        var registeredScreenCount =
            await context.Screens.CountAsync(x =>
                x.CompanyId == companyId &&
                x.OutletId == outletId);

        // Prevent allocation below registered count.

        if (request.MaxScreens < registeredScreenCount)
        {
            throw new BusinessRuleException(
                $"Maximum screen allocation cannot be " +
                $"reduced to {request.MaxScreens}. " +
                $"This outlet currently has " +
                $"{registeredScreenCount} registered " +
                $"screen(s).");
        }

        // Apply the requested changes.

        ApplyDetails(outlet, request);

        outlet.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();

        // Commit transaction and release the lock.

        await transaction.CommitAsync();

        return true;
    }


    public async Task<bool> SetActiveStatusAsync(
        Guid companyId,
        Guid outletId,
        bool isActive)
    {
        await EnsurePlatformAdminAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var outlet = await context.Outlets
            .Include(x => x.Company)
            .FirstOrDefaultAsync(x =>
                x.CompanyId == companyId &&
                x.Id == outletId);

        if (outlet == null)
        {
            return false;
        }

        if (isActive && !outlet.Company.IsActive)
        {
            throw new InvalidOperationException(
                "Cannot activate an outlet " +
                "belonging to an inactive company.");
        }

        if (outlet.IsActive == isActive)
        {
            return true;
        }

        outlet.IsActive = isActive;

        outlet.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();

        return true;
    }

    private static void ValidateRequest(OutletDetailsRequest request)
    {
        request.Name =
            request.Name?.Trim() ?? string.Empty;

        request.ContactName =
            NormalizeOptional(request.ContactName);

        request.Email =
            NormalizeOptional(request.Email);

        request.PhoneNumber =
            NormalizeOptional(request.PhoneNumber);

        request.Address =
            NormalizeOptional(request.Address);

        request.City =
            NormalizeOptional(request.City);

        request.PostalCode =
            NormalizeOptional(request.PostalCode);

        request.CountryCode =
            NormalizeOptional(request.CountryCode)
                ?.ToUpperInvariant();

        request.TimeZone =
            request.TimeZone?.Trim() ?? string.Empty;

        Validator.ValidateObject(
            request,
            new ValidationContext(request),
            validateAllProperties: true);

        if (!TimeZoneInfo.TryFindSystemTimeZoneById(
                request.TimeZone,
                out var timeZone) ||
            timeZone == null ||
            (!timeZone.HasIanaId &&
             request.TimeZone != "UTC"))
        {
            throw new ValidationException(
                "Enter a valid IANA timezone.");
        }
    }

    private static void ApplyDetails(
        Outlet outlet,
        OutletDetailsRequest request)
    {
        outlet.Name = request.Name;
        outlet.ContactName = request.ContactName;
        outlet.Email = request.Email;
        outlet.PhoneNumber = request.PhoneNumber;
        outlet.Address = request.Address;
        outlet.City = request.City;
        outlet.PostalCode = request.PostalCode;
        outlet.CountryCode = request.CountryCode;
        outlet.TimeZone = request.TimeZone;
        outlet.MaxScreens = request.MaxScreens;
    }

    private static string? NormalizeOptional(
        string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
    
    
public async Task<OutletSearchResult> SearchAsync(
    Guid companyId,
    OutletSearchRequest request)
{
    await EnsurePlatformAdminAsync();

    ArgumentNullException.ThrowIfNull(request);

    var pageSize = Math.Clamp(
        request.PageSize,
        1,
        100);

    var pageNumber = Math.Max(
        request.PageNumber,
        1);

    await using var context =
        await _contextFactory.CreateDbContextAsync();

    // Restrict all queries to the selected company.

    var companyQuery = context.Outlets
        .AsNoTracking()
        .Where(x => x.CompanyId == companyId);

    // Company-wide statistics.

    var statistics = await companyQuery
        .GroupBy(x => x.CompanyId)
        .Select(group => new
        {
            TotalCount = group.Count(),

            ActiveCount = group.Count(
                x => x.IsActive),

            InactiveCount = group.Count(
                x => !x.IsActive),

            AllocatedScreenCapacity = group.Sum(
                x => (long)x.MaxScreens)
        })
        .FirstOrDefaultAsync();

    // Apply filters.

    var query = companyQuery;

    if (request.IsActive.HasValue)
    {
        query = query.Where(x =>
            x.IsActive == request.IsActive.Value);
    }

    // Apply case-insensitive search.

    if (!string.IsNullOrWhiteSpace(request.SearchTerm))
    {
        var searchTerm = request.SearchTerm.Trim();

        var escapedSearchTerm = searchTerm
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_");

        var pattern = $"%{escapedSearchTerm}%";

        query = query.Where(x =>

            EF.Functions.ILike(
                x.Name, pattern, "\\") ||

            (x.City != null &&
             EF.Functions.ILike(
                 x.City, pattern, "\\")) ||

            (x.Email != null &&
             EF.Functions.ILike(
                 x.Email, pattern, "\\")) ||

            (x.Address != null &&
             EF.Functions.ILike(
                 x.Address, pattern, "\\")) ||

            (x.ContactName != null &&
             EF.Functions.ILike(
                 x.ContactName, pattern, "\\"))
        );
    }

    // Count matching outlets.

    var filteredCount = await query.CountAsync();

    var totalPages = Math.Max(
        1,
        (int)Math.Ceiling(
            filteredCount / (double)pageSize));

    pageNumber = Math.Min(
        pageNumber,
        totalPages);

    // Retrieve only the requested page.

    var items = await query
        .OrderBy(x => x.Name)
        .ThenBy(x => x.Id)
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    return new OutletSearchResult
    {
        Items = items,

        TotalCount =
            statistics?.TotalCount ?? 0,

        ActiveCount =
            statistics?.ActiveCount ?? 0,

        InactiveCount =
            statistics?.InactiveCount ?? 0,

        AllocatedScreenCapacity =
            statistics?.AllocatedScreenCapacity ?? 0,

        FilteredCount = filteredCount,

        PageNumber = pageNumber,

        PageSize = pageSize
    };
}

}
