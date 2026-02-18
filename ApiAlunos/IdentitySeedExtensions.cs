using ApiAlunos.Models.Entities;
using Microsoft.AspNetCore.Identity;

namespace ApiAlunos
{
    public static class IdentitySeedExtensions
    {
        public static async Task<WebApplication> SeedIdentityAsync(this WebApplication app) {
            using var scope = app.Services.CreateScope();

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            string[] roles = { "Admin", "User", "AuthAdmin" };

            foreach (var role in roles) {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            var adminEmail = "admin@email.com";

            if (await userManager.FindByEmailAsync(adminEmail) == null) {
                var adminUser = new ApplicationUser

                {
                    UserName = "admin",
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                await userManager.CreateAsync(adminUser, "Admin@123");

                await userManager.AddToRoleAsync(adminUser, "Admin");
                await userManager.AddToRoleAsync(adminUser, "AuthAdmin");
            }

            return app;
        }
    }

}
