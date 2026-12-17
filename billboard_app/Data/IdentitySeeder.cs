
using billboard_app.Security;
using Microsoft.AspNetCore.Identity;

namespace billboard_app.Data;

public static class IdentitySeeder
{
    public static async Task SeedRolesAsync(
        IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        foreach (var role in ApplicationRoles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(
                    new IdentityRole(role));

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Failed to create role: {role}");
                }
            }
        }
    }

    public static async Task SeedPlatformAdminAsync(
        IServiceProvider services,
        IConfiguration configuration)
    {
        using var scope = services.CreateScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        var email = configuration["PlatformAdmin:Email"];
        var password = configuration["PlatformAdmin:Password"];

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Platform Admin credentials are missing.");
        }

        var user = await userManager.FindByEmailAsync(email);

        if (user != null)
        {
            if (await userManager.IsInRoleAsync(
                    user, ApplicationRoles.PlatformAdmin))
            {
                return;
            }

            throw new InvalidOperationException(
                "The admin email already belongs to an existing user.");
        }

        user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FirstName = "Platform",
            LastName = "Admin",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var result = await userManager.CreateAsync(user, password);

        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join(", ",
                    result.Errors.Select(e => e.Description)));
        }

        var roleResult = await userManager.AddToRoleAsync(
            user, ApplicationRoles.PlatformAdmin);

        if (!roleResult.Succeeded)
        {
            throw new InvalidOperationException(
                "Failed to assign PlatformAdmin role.");
        }
    }
}
