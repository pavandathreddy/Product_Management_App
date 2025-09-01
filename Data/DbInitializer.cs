using Microsoft.AspNetCore.Identity;

public static class DbInitializer
{
    public static async Task Initialize(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

        string[] roles = new[] { "Admin", "Manager" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // Create Admin user
        var adminEmail = "admin@example.com";
        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin == null)
        {
            admin = new IdentityUser { UserName = "admin", Email = adminEmail, EmailConfirmed = true };
            var result = await userManager.CreateAsync(admin, "Admin@123"); // meets policy
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, "Admin");
        }

        // Create Manager user
        var managerEmail = "manager1@example.com";
        var manager = await userManager.FindByEmailAsync(managerEmail);
        if (manager == null)
        {
            manager = new IdentityUser { UserName = "manager1", Email = managerEmail, EmailConfirmed = true };
            var result = await userManager.CreateAsync(manager, "Manager@123");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(manager, "Manager");
        }
    }
}
