using Microsoft.AspNetCore.Identity;
namespace ProductStoreMVC.Data.Seed;

public static class IdentitySeeder
{
    public static async Task SeedAdminUserAsync(
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        if(!await roleManager.RoleExistsAsync("Admin"))
        {
         await roleManager.CreateAsync(new IdentityRole("Admin"));   
        }
        if(await roleManager.RoleExistsAsync("User"))
        {
            await roleManager.CreateAsync(new IdentityRole("User"));
        }
        string adminEmail = "admin@store.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if(adminUser == null)
        {
            var newAdmin = new IdentityUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true

            };

            await userManager.CreateAsync(newAdmin, "Admin123!");
            await userManager.AddToRoleAsync(newAdmin, "Admin");
        }
    }
}