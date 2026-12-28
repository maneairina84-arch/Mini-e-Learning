using Microsoft.AspNetCore.Identity;
using MiniELearning.Models;

namespace MiniELearning.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        string[] roles = ["Admin", "Instructor", "Student"];

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        await CreateUserAsync(userManager, "admin@minielearning.ro", "Admin123!", "Admin");
        await CreateUserAsync(userManager, "instructor@minielearning.ro", "Instructor123!", "Instructor", "Student");
        await CreateUserAsync(userManager, "student@minielearning.ro", "Student123!", "Student");
    }
    
    private static async Task CreateUserAsync(
        UserManager<ApplicationUser> userManager, string email, string password, params string[] roles)
    {
        var user = await  userManager.FindByEmailAsync(email);

        if (user == null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };
    
            var result = await userManager.CreateAsync(user, password);
    
            if (!result.Succeeded)
                throw new InvalidOperationException(
                    string.Join("; ", result.Errors.Select(e => e.Description)));
        }

        foreach (var role in roles)
        {
             if (!await userManager.IsInRoleAsync(user, role))
                 await userManager.AddToRoleAsync(user, role);
        }
       
    }
}

