using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;
using Management.Data.Model;
using Microsoft.AspNetCore.Identity;

namespace Management.Data.Model
{
    public class User : IdentityUser
    {
        public DateTime ObjectCreatedDateTime { get; set; } = DateTime.Now;
        public DateTime ObjectChangedDateTime { get; set; } = DateTime.Now;

        public string ObjectCreatedUserID { get; set; } = null!; 
        public string ObjectChangedUserID { get; set; } = null!; 
        
        public HashSet<Product> Products { get; set; } = new();

        [NotMapped] public List<string> Roles { get; set; } = new();
        public override string ToString() => $"{UserName} ({Id})";

        protected bool Equals(User other)
        {
            return this.UserName == other.UserName;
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