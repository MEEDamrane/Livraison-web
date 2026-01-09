using Microsoft.AspNetCore.Identity;

namespace glovo_AM.Models.Users
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
    }
}
