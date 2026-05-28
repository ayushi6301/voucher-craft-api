using Microsoft.AspNetCore.Identity;

namespace VoucherAPI.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}