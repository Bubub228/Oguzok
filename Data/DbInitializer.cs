using Microsoft.AspNetCore.Identity;
using OguzokShop.Models;

namespace OguzokShop.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAdminUser(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // 1. Создаем роль Admin, если её нет
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            // 2. Данные вашего главного админа
            string adminEmail = "admin@oguzokshop.com";
            string adminPass = "Admin123!";

            // 3. Проверяем, существует ли такой пользователь
            var user = await userManager.FindByEmailAsync(adminEmail);

            if (user == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = "MainAdmin",
                    Email = adminEmail,
                    EmailConfirmed = true,
                    Balance = 1000000 
                };

                var result = await userManager.CreateAsync(admin, adminPass);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
            }
        }
    }
}