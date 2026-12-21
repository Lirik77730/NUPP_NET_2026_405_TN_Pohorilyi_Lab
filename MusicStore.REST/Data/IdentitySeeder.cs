using Microsoft.AspNetCore.Identity;
using MusicStore.Infrastructure.Models;
using MusicStore.REST.Models;

namespace MusicStore.REST.Data;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using IServiceScope scope = serviceProvider.CreateScope();
        RoleManager<IdentityRole> roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        UserManager<ApplicationUser> userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (string role in AppRoles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        await EnsureUserAsync(
            userManager,
            email: "admin@musicstore.ua",
            password: "Admin123!",
            fullName: "Адміністратор MusicStore",
            preferredInstrument: "Guitar",
            role: AppRoles.Admin);

        await EnsureUserAsync(
            userManager,
            email: "manager@musicstore.ua",
            password: "Manager123!",
            fullName: "Менеджер Каталогу",
            preferredInstrument: "Synthesizer",
            role: AppRoles.Manager);

        await EnsureUserAsync(
            userManager,
            email: "customer@musicstore.ua",
            password: "Customer123!",
            fullName: "Іван Погорілий",
            preferredInstrument: "Guitar",
            role: AppRoles.Customer);
    }

    private static async Task EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string password,
        string fullName,
        string preferredInstrument,
        string role)
    {
        ApplicationUser? user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FullName = fullName,
                PreferredInstrumentType = preferredInstrument,
                RegisteredAt = DateTime.UtcNow
            };

            IdentityResult createResult = await userManager.CreateAsync(user, password);
            if (!createResult.Succeeded)
            {
                return;
            }
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            await userManager.AddToRoleAsync(user, role);
        }
    }
}
