using College_Management.Models;
using Microsoft.AspNetCore.Identity;

namespace College_Management.Repositories
{
    public interface IAuthRepository
    {
        Task<IdentityResult> RegisterUserAsync(ApplicationUser user,String password,String role);
        Task<ApplicationUser?> GetUserByEmailAsync(string email);
        Task<bool> CheckPasswordAsync(ApplicationUser user, string password);
        Task<IList<string>> GetUserRolesAsync(ApplicationUser user);  // ✅ add this



    }
}
