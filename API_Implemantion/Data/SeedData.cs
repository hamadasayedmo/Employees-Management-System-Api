using API_Implemantion.Models;
using Microsoft.AspNetCore.Identity;

namespace API_Implemantion.Data
{
    public class SeedData
    {
        public static async Task Initialize(UserManager<UserAccount> userManager)
        {
            var adminEmail = "admin@ex.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                var admin = new UserAccount
                {
                    FullName = "Administrator",
                    UserName = adminEmail,
                    Email = adminEmail,
                    Role = "Admin" 
                };

                var result = await userManager.CreateAsync(admin, "Admin@123"); 
                if (!result.Succeeded)
                {
                    throw new Exception("Failed to create default admin: " +
                                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
        }
    }
}

