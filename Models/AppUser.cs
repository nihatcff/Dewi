using Microsoft.AspNetCore.Identity;

namespace Dewi.Models
{
    public class AppUser : IdentityUser
    {
        public string Fullname { get; set; } = string.Empty;
    }
}
