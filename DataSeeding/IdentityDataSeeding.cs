using Microsoft.AspNetCore.Identity;
using MVC02.Entities.Identity;

namespace MVC02.DataSeeding
{
    public class IdentityDataSeeding
    {
        public static async Task IdentitySeedAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager) 
        {
            //Add Roles
            //If Roles Table is Empty => Seed
            if (!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }
            if (!userManager.Users.Any())
            {
                var superAdmin = new ApplicationUser()
                {
                    FirstName = "Gym",
                    LastName = "Admin",
                    UserName = "GymAdmin",
                    Email = "admin@gym.com",
                    PhoneNumber = "01141255327"
                };
                var result = await userManager.CreateAsync(superAdmin, "P@ssw0rd");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");
                var admin = new ApplicationUser()
                {
                    FirstName = "Front",
                    LastName = "Desk",
                    UserName = "FrontDesk",
                    Email = "FrontDesk@gym.com",
                    PhoneNumber = "01155962203"
                };
                result = await userManager.CreateAsync(admin, "P@ssw0rd");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");

                var user = new ApplicationUser()
                {
                    FirstName = "Yossef",
                    LastName = "Hassan",
                    UserName = "Yossef Hassan",
                    Email = "yossefhassan381@gmail.com",
                    PhoneNumber = "01141255327"
                };

                result = await userManager.CreateAsync(user, "P@ssw0rd");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(user, "Admin");

            }
        }
    }
}
