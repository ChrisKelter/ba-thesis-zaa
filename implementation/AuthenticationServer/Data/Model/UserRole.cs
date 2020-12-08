using System;
using Microsoft.AspNetCore.Identity;

namespace AuthenticationService.Data.Model
{
    public class UserRole : IdentityRole
    {
        public static readonly UserRole Admin = new UserRole {Name = "Admin"};
    }
}