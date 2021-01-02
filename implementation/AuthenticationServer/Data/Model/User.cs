using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace AuthenticationService.Data.Model
{
    public class User : IdentityUser
    {
        public DateTime CreateDate { get; set; } = DateTime.Now;
        public DateTime UpdateDate { get; set; } = DateTime.Now;

        public HashSet<Product> Products { get; set; } = new();
        public override string ToString() => $"{UserName} ({Id})";
    }
}