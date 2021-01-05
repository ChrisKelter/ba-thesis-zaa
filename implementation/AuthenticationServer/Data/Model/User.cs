using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AuthenticationService.Data.Model;
using Microsoft.AspNetCore.Identity;

namespace AuthenticationService.Data.Model
{
    public class User : IdentityUser
    {
        public DateTime CreateDate { get; set; } = DateTime.Now;
        public DateTime UpdateDate { get; set; } = DateTime.Now;

        public HashSet<Product> Products { get; set; } = new();
        public override string ToString() => $"{UserName} ({Id})";

        protected bool Equals(User other)
        {
            return this.UserName.Equals(other.UserName);
        }

        public override bool Equals(object? obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((User) obj);
        }

        public override int GetHashCode()
        {
            return RuntimeHelpers.GetHashCode(this.UserName);
        }
    }
}