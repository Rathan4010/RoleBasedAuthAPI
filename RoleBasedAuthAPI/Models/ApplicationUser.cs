using Microsoft.AspNetCore.Identity;

namespace College_Management.Models
{
    public class ApplicationUser:IdentityUser
    {
        public string? FullName { get; set; }

    }
}
