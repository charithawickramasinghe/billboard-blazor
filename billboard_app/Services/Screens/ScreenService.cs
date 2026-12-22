
using System.ComponentModel.DataAnnotations;
using billboard_app.Data;
using billboard_app.Data.Entities;
using billboard_app.Security;
using billboard_app.Services.Screens.Models;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;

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

    public async Task<Guid> CreateAsync(
        Guid companyId,
        Guid outletId,
        CreateScreenRequest request)
    {
        await EnsurePlatformAdminAsync();

        ArgumentNullException.ThrowIfNull(request);

        ValidateRequest(request);

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var outlet = await context.Outlets
            .AsNoTracking()
            .Include(x => x.Company)
            .FirstOrDefaultAsync(x =>
                x.CompanyId == companyId &&
                x.Id == outletId);

        if (outlet == null)
        {
            throw new InvalidOperationException(
                "Outlet does not exist for this company.");
        }

        if (!outlet.Company.IsActive)
        {
            throw new InvalidOperationException(
                "Cannot register a screen " +
                "for an inactive company.");
        }

        if (!outlet.IsActive)
        {
            throw new InvalidOperationException(
                "Cannot register a screen " +
                "for an inactive outlet.");
        }

        // Preliminary allocation validation.
        // Transactional protection will be added in Step 15C.

        var registeredScreenCount =
            await context.Screens.CountAsync(x =>
                x.CompanyId == companyId &&
                x.OutletId == outletId);

        if (registeredScreenCount >= outlet.MaxScreens)
        {
            throw new InvalidOperationException(
                "Maximum screen allocation reached " +
                "for this outlet.");
        }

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

        var screen = await context.Screens
            .FirstOrDefaultAsync(x =>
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

        screen.ResolutionWidth =
            request.ResolutionWidth;

        screen.ResolutionHeight =
            request.ResolutionHeight;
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
