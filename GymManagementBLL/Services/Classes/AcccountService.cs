using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.AccountViewModels;
using GymManagementDA.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Classes
{
    public class AcccountService : IAccountService
    {
        public AcccountService(UserManager<ApplicationUser> userManager)
        {
            UserManager = userManager;
        }

        private readonly UserManager<ApplicationUser> UserManager;

        public ApplicationUser? ValidateUser(LoginViewModel loginViewModel)
        {
            var user = UserManager.FindByEmailAsync(loginViewModel.Email).Result;
            if (user is null) return null;
            var IsPassword = UserManager.CheckPasswordAsync(user,loginViewModel.Password).Result;

            return IsPassword ? user : null;

           
        }
    }
}
