using Microsoft.AspNetCore.Identity;

namespace Rezi.Api;

// Creates the "Admin" role and the admin account at startup. Email and password come from
// configuration (user-secrets in development), never from the repository.
public static class AdminSeeder
{
    public const string Role = "Admin";

    public static async Task SeedAsync(IServiceProvider services, IConfiguration config, ILogger logger)
    {
        var email = config["Admin:Email"];
        var password = config["Admin:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("Admin:Email or Admin:Password is not set, so no admin account was created.");
            return;
        }

        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        if (!await roles.RoleExistsAsync(Role))
            await roles.CreateAsync(new IdentityRole(Role));

        var users = services.GetRequiredService<UserManager<IdentityUser>>();
        var admin = await users.FindByEmailAsync(email);
        if (admin is null)
        {
            admin = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var created = await users.CreateAsync(admin, password);
            if (!created.Succeeded)
                throw new InvalidOperationException("Admin account: " + string.Join(" ", created.Errors.Select(e => e.Description)));
        }

        if (!await users.IsInRoleAsync(admin, Role))
            await users.AddToRoleAsync(admin, Role);
    }
}
