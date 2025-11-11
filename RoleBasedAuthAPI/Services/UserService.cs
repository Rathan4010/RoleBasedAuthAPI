using College_Management.Models;
using College_Management.Repositories;

namespace College_Management.Services
{
    public class UserService : IUserService
    {

        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<List<ApplicationUser>> GetStudentsAsync()
        {
            return await _userRepository.GetUsersByRoleAsync("Student");
        }

        public async Task<List<ApplicationUser>> GetTeachersAsync()
        {
            return await _userRepository.GetUsersByRoleAsync("Teacher");
        }

        public async Task<ApplicationUser?> GetMyProfileAsync(string email)
        {
            return await _userRepository.GetUserByEmailAsync(email);
        }
    }
}
