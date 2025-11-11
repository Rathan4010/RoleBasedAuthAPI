using College_Management.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace College_Management.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Principal")]
    public class PrincipalController : ControllerBase
    {
        private readonly IUserService _userService;

        public PrincipalController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("teachers")]
        public async Task<IActionResult> GetAllTeachers()
        {
            var teachers = await _userService.GetTeachersAsync();
            return Ok(teachers);
        }

        [HttpGet("students")]
        public async Task<IActionResult> GetAllStudents()
        {
            var students = await _userService.GetStudentsAsync();
            return Ok(students);
        }
    }
}
