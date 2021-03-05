using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Identity;

namespace Management.Data.Model
{
    public class User : IdentityUser
    {
        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;
        public string? Gender { get; set; } = null!;
        public string? Birthday { get; set; } = null!;
        public HashSet<Product> Products { get; set; } = new();

        public DateTime CreateObjectDateTime { get; set; } = DateTime.Now;
        public DateTime UpdateObjectDateTime { get; set; } = DateTime.Now;

        public User? CreateObjectUser { get; set; } = null!;
        public string? CreateObjectUserForeignKey { get; set; } = null!;

        public User? UpdateObjectUser { get; set; } = null!;
        public string? UpdateObjectUserForeignKey { get; set; } = null!;

        public string? WindowsIdentity { get; set; }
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