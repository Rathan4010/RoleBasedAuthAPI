using College_Management.Repositories;
using College_Management.Models;
using Microsoft.AspNetCore.Identity;

namespace College_Management.Repositories
{
    public class AuthRepository: IAuthRepository
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        public AuthRepository(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;

        }
        public async Task<IdentityResult> RegisterUserAsync(ApplicationUser user, string password, string role)
        {
            var result=await _userManager.CreateAsync(user,password);
            if (result.Succeeded) 
            {
                if (!await _roleManager.RoleExistsAsync(role))
                    await _roleManager.CreateAsync(new IdentityRole(role));
                await _userManager.AddToRoleAsync(user, role);
            }
            return result;
        }

        public async Task<ApplicationUser> GetUserByEmailAsync(String email)
        {
            return await _userManager.FindByEmailAsync(email);
        }


        public async Task<bool> CheckPasswordAsync(ApplicationUser user, string password)
        {
            return await _userManager.CheckPasswordAsync(user, password);
        }
        public async Task<IList<string>> GetUserRolesAsync(ApplicationUser user)
        {
            return await _userManager.GetRolesAsync(user);
        }

    }
}
