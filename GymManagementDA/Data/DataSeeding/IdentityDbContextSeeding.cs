using GymManagementDA.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDA.Data.DataSeeding
{
    public class IdentityDbContextSeeding
    {
        public static bool SeedData(RoleManager<IdentityRole>roleManager,UserManager<ApplicationUser> userManager)
        {
            try
            {
                var hasUser=userManager.Users.Any();
                var hasRole=roleManager.Roles.Any();
                if (hasUser && hasRole) return false;
                if(!hasRole)
                {
                    var roles = new List<IdentityRole>
                    {
                        new () { Name = "SuperAdmin"},
                        new () { Name = "Admin"}    
                        
                    };
                    foreach(var role in roles)
                    {
                        if (!roleManager.RoleExistsAsync(role.Name!).Result)
                        {
                            roleManager.CreateAsync(role).Wait();

                        }
                    }
                }
                if (!hasUser)
                {
                    var MainAdmin = new ApplicationUser()
                    {
                        FisrtName = "Yousef",
                        LastName = "Hisham",
                        UserName = "YousefJoe",
                        Email = "yousef@gmail.com",
                        PhoneNumber = "01012345678"


                    };
                    userManager.CreateAsync(MainAdmin, "P@ssw0rd").Wait();
                    userManager.AddToRoleAsync(MainAdmin, "SuperAdmin").Wait();

                    var Admin = new ApplicationUser()
                    {
                        FisrtName = "Ahmed",
                        LastName = "Hisham",
                        UserName = "AhmedJoe",
                        Email = "Ahmed@gmail.com",
                        PhoneNumber = "01000239865"


                    };
                    userManager.CreateAsync(Admin, "P@ssw0rd2").Wait();
                    userManager.AddToRoleAsync(Admin, "Admin").Wait();
                }

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while seeding identity data.", ex);
            }
        }

    }
}
