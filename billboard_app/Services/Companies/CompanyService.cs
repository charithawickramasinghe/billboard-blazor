using billboard_app.Data;
using billboard_app.Data.Entities;
using billboard_app.Security;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using billboard_app.Services.Companies.Models;
using System.ComponentModel.DataAnnotations;

namespace billboard_app.Services.Companies;

public class CompanyService : ICompanyService
{
    private readonly IDbContextFactory<ApplicationDbContext>
        _contextFactory;

    private readonly AuthenticationStateProvider
        _authenticationStateProvider;

    public CompanyService(
        IDbContextFactory<ApplicationDbContext> contextFactory,
        AuthenticationStateProvider authenticationStateProvider)
    {
        _contextFactory = contextFactory;
        _authenticationStateProvider = authenticationStateProvider;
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

    public async Task<List<Company>> GetAllAsync()
    {
        await EnsurePlatformAdminAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        return await context.Companies
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync();
    }

    public async Task<Company?> GetByIdAsync(Guid id)
    {
        await EnsurePlatformAdminAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        return await context.Companies
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Guid> CreateAsync(CreateCompanyRequest request)
    {
        await EnsurePlatformAdminAsync();

        ArgumentNullException.ThrowIfNull(request);

        Validator.ValidateObject(
            request,
            new ValidationContext(request),
            validateAllProperties: true);

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var company = new Company
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            LegalName = request.LegalName?.Trim(),
            OrganizationNumber =
                request.OrganizationNumber?.Trim(),
            ContactName = request.ContactName?.Trim(),
            Email = request.Email?.Trim(),
            PhoneNumber = request.PhoneNumber?.Trim(),
            Address = request.Address?.Trim(),
            City = request.City?.Trim(),
            PostalCode = request.PostalCode?.Trim(),
            CountryCode =
                request.CountryCode?.Trim().ToUpperInvariant(),
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        context.Companies.Add(company);

        await context.SaveChangesAsync();

        return company.Id;
    }
    
    
    public async Task<bool> UpdateAsync(
        Guid id,
        UpdateCompanyRequest request)
    {
        await EnsurePlatformAdminAsync();

        ArgumentNullException.ThrowIfNull(request);

        Validator.ValidateObject(
            request,
            new ValidationContext(request),
            validateAllProperties: true);

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var company = await context.Companies
            .FirstOrDefaultAsync(x => x.Id == id);

        if (company == null)
        {
            return false;
        }

        company.Name = request.Name.Trim();
        company.LegalName = request.LegalName?.Trim();

        company.OrganizationNumber =
            request.OrganizationNumber?.Trim();

        company.ContactName = request.ContactName?.Trim();
        company.Email = request.Email?.Trim();
        company.PhoneNumber = request.PhoneNumber?.Trim();
        company.Address = request.Address?.Trim();
        company.City = request.City?.Trim();
        company.PostalCode = request.PostalCode?.Trim();

        company.CountryCode =
            request.CountryCode?.Trim().ToUpperInvariant();

        company.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();

        return true;
    }
    
    public async Task<bool> SetActiveStatusAsync(Guid id, bool isActive)
    {
        await EnsurePlatformAdminAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var company = await context.Companies
            .FirstOrDefaultAsync(x => x.Id == id);

        if (company == null)
        {
            return false;
        }

        if (company.IsActive == isActive)
        {
            return true;
        }

        company.IsActive = isActive;
        company.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();

        return true;
    }

}
