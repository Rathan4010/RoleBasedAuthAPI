using College_Management.Models;

namespace College_Management.Services
{
    public interface IUserService
    {
        Task<List<ApplicationUser>> GetStudentsAsync();
        Task<List<ApplicationUser>> GetTeachersAsync();
        Task<ApplicationUser?> GetMyProfileAsync(string email);
    }
}
