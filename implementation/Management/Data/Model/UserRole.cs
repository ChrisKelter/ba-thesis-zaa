using Microsoft.AspNetCore.Identity;

namespace Management.Data.Model
{
    public class UserRole : IdentityRole
    {
        public const string Admin = "Admin";
    }
}