using Microsoft.AspNetCore.Identity;

namespace Day3Api.Infrastructure;

public static class RoleSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
    {
        using var scope = services.CreateScope();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        foreach (var role in new[] { "Admin", "User" })
            if (!await roles.RoleExistsAsync(role))
                Check(await roles.CreateAsync(new IdentityRole(role)));
        var email = config["SeedAdmin:Email"];
        var password = config["SeedAdmin:Password"];
        if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(password)) return;
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("Set both SeedAdmin settings or neither.");
        var admin = await users.FindByEmailAsync(email);
        if (admin is not null)
        {
            if (!await users.IsInRoleAsync(admin, "Admin"))
                throw new InvalidOperationException("Configured admin email belongs to an existing non-admin user.");
            return;
        }
        admin = new IdentityUser { UserName = email, Email = email };
        Check(await users.CreateAsync(admin, password));
        Check(await users.AddToRoleAsync(admin, "Admin"));
    }
    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
    }
}
