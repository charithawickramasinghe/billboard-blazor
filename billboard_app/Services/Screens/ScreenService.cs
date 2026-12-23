
using System.ComponentModel.DataAnnotations;
using billboard_app.Data;
using billboard_app.Data.Entities;
using billboard_app.Security;
using billboard_app.Services.Screens.Models;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Data;
using billboard_app.Data.Concurrency;
using billboard_app.Services.Common;

namespace billboard_app.Services.Screens;

public class ScreenService : IScreenService
{
    private readonly IDbContextFactory<ApplicationDbContext>
        _contextFactory;

    private readonly AuthenticationStateProvider
        _authenticationStateProvider;

    public ScreenService(
        IDbContextFactory<ApplicationDbContext> contextFactory,
        AuthenticationStateProvider authenticationStateProvider)
    {
        _contextFactory = contextFactory;

        _authenticationStateProvider =
            authenticationStateProvider;
    }

    // Authorization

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

    // Retrieve all screens belonging to an outlet

    public async Task<List<Screen>> GetByOutletIdAsync(
        Guid companyId,
        Guid outletId)
    {
        await EnsurePlatformAdminAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        return await context.Screens
            .AsNoTracking()
            .Where(x =>
                x.CompanyId == companyId &&
                x.OutletId == outletId)
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
            .ToListAsync();
    }

    // Retrieve an individual screen

    public async Task<Screen?> GetByIdAsync(
        Guid companyId,
        Guid outletId,
        Guid screenId)
    {
        await EnsurePlatformAdminAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        return await context.Screens
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.CompanyId == companyId &&
                x.OutletId == outletId &&
                x.Id == screenId);
    }

    // Register a screen

    
public async Task<Guid> CreateAsync(Guid companyId, Guid outletId, CreateScreenRequest request) {
    await EnsurePlatformAdminAsync();

    ArgumentNullException.ThrowIfNull(request);

    ValidateRequest(request);

    await using var context =
        await _contextFactory.CreateDbContextAsync();

    // Start database transaction.

    await using var transaction =
        await context.Database.BeginTransactionAsync(
            IsolationLevel.ReadCommitted);

    // Lock the parent company first.

    var company =
        await DatabaseLockHelper.LockCompanyForReadAsync(
            context,
            companyId);

    if (company == null)
    {
        throw new BusinessRuleException(
            "Company does not exist.");
    }

    if (!company.IsActive)
    {
        throw new BusinessRuleException(
            "Cannot register a screen " +
            "for an inactive company.");
    }

    // Acquire exclusive lock on the outlet.

    var outlet =
        await DatabaseLockHelper.LockOutletAsync(
            context,
            companyId,
            outletId);

    if (outlet == null)
    {
        throw new BusinessRuleException(
            "Outlet does not exist for this company.");
    }

    if (!outlet.IsActive)
    {
        throw new BusinessRuleException(
            "Cannot register a screen " +
            "for an inactive outlet.");
    }

    // Count screens AFTER acquiring the outlet lock.

    var registeredScreenCount =
        await context.Screens.CountAsync(x =>
            x.CompanyId == companyId &&
            x.OutletId == outletId);

    if (registeredScreenCount >= outlet.MaxScreens)
    {
        throw new BusinessRuleException(
            $"Maximum screen allocation reached. " +
            $"This outlet allows {outlet.MaxScreens} " +
            $"screen(s) and already has " +
            $"{registeredScreenCount} registered.");
    }

    // Create the screen.

    var screen = new Screen
    {
        Id = Guid.NewGuid(),

        CompanyId = outlet.CompanyId,

        OutletId = outlet.Id,

        IsActive = request.IsActive,

        CreatedAt = DateTime.UtcNow
    };

    ApplyDetails(screen, request);

    context.Screens.Add(screen);

    await context.SaveChangesAsync();

    // Commit transaction and release locks.

    await transaction.CommitAsync();

    return screen.Id;
}


    // Update an existing screen

    
    public async Task<bool> UpdateAsync(
        Guid companyId,
        Guid outletId,
        Guid screenId,
        UpdateScreenRequest request)
    {
        await EnsurePlatformAdminAsync();

        ArgumentNullException.ThrowIfNull(request);

        ValidateRequest(request);

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var screen =
            await context.Screens.FirstOrDefaultAsync(x =>
                x.CompanyId == companyId &&
                x.OutletId == outletId &&
                x.Id == screenId);

        if (screen == null)
        {
            return false;
        }

        ApplyDetails(screen, request);

        screen.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();

        return true;
    }


    // Activate or deactivate a screen

    public async Task<bool> SetActiveStatusAsync(
        Guid companyId,
        Guid outletId,
        Guid screenId,
        bool isActive)
    {
        await EnsurePlatformAdminAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var screen = await context.Screens
            .Include(x => x.Company)
            .Include(x => x.Outlet)
            .FirstOrDefaultAsync(x =>
                x.CompanyId == companyId &&
                x.OutletId == outletId &&
                x.Id == screenId);

        if (screen == null)
        {
            return false;
        }

        if (isActive && !screen.Company.IsActive)
        {
            throw new InvalidOperationException(
                "Cannot activate a screen belonging " +
                "to an inactive company.");
        }

        if (isActive && !screen.Outlet.IsActive)
        {
            throw new InvalidOperationException(
                "Cannot activate a screen belonging " +
                "to an inactive outlet.");
        }

        if (screen.IsActive == isActive)
        {
            return true;
        }

        screen.IsActive = isActive;

        screen.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();

        return true;
    }

    // Request validation

    private static void ValidateRequest(
        ScreenDetailsRequest request)
    {
        request.Name =
            request.Name?.Trim() ?? string.Empty;

        request.Description =
            NormalizeOptional(request.Description);

        request.Location =
            NormalizeOptional(request.Location);

        Validator.ValidateObject(
            request,
            new ValidationContext(request),
            validateAllProperties: true);
    }

    // Copy editable properties

    private static void ApplyDetails(
        Screen screen,
        ScreenDetailsRequest request)
    {
        screen.Name = request.Name;

        screen.Description = request.Description;

        screen.Location = request.Location;

        screen.Orientation = request.Orientation;

        screen.ResolutionWidth = request.ResolutionWidth;

        screen.ResolutionHeight = request.ResolutionHeight;
    }

    // Normalize optional text fields

    private static string? NormalizeOptional(
        string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}
