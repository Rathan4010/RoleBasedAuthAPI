using College_Management.Models;

namespace College_Management.Repositories
{
    public interface IUserRepository
    {
        Task<List<ApplicationUser>> GetUsersByRoleAsync(string role);
        Task<ApplicationUser?> GetUserByEmailAsync(string email);
    }
}
