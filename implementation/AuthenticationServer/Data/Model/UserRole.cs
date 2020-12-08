using Microsoft.AspNetCore.Identity;

namespace AuthenticationService.Data.Model
{
    public class UserRole : IdentityRole
    {
        public const string Admin = "Admin";
    }
}