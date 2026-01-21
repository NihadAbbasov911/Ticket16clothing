using Microsoft.AspNetCore.Identity;

namespace _16Clothing.Models
{
    public class AppUser:IdentityUser
    {
        public string FullName { get; set; }
    }
}
