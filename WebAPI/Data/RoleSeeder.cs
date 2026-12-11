using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;

namespace WebAPI.Data;

public static class RoleSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
    {
        using var scope = services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

        string[] roles = { "Admin", "Manager", "Customer" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var email = config["Admin:Email"]!;
        if (await userManager.FindByEmailAsync(email) is null)
        {
            var admin = new AppUser { UserName = email, Email = email, FullName = "Admin" };
            var result = await userManager.CreateAsync(admin, config["Admin:Password"]!);
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, "Admin");
        }
    }
}