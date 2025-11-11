using Microsoft.AspNetCore.Identity;
using College_Management.DTOs;
namespace College_Management.Services
{
    public interface IAuthService
    {
        Task<IdentityResult> RegisterUserAsync(RegisterDto model);
        Task<string?> LoginUserAsync(LoginDto model);
    }
}
