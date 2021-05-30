using Microsoft.AspNetCore.Identity;

namespace Management.Data.Model
{
    /// <summary>
    /// The <c>UserRole</c> class.
    /// Extends the ASP.NET IdentityRole class. Can be used for assigned roles to the users.
    /// </summary>
    public class UserRole : IdentityRole
    {
        public const string Admin = "Admin";
    }
}