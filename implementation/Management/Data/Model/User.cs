using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Identity;

namespace Management.Data.Model
{
    public class User : IdentityUser
    {
        public DateTime CreateObjectDateTime { get; set; } = DateTime.Now;
        public DateTime UpdateObjectDateTime { get; set; } = DateTime.Now;

        public HashSet<Product> Products { get; set; } = new();

        public string? WindowsIdentity { get; set; }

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