using Microsoft.AspNetCore.Identity;

namespace ApplyingTriggers.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}
