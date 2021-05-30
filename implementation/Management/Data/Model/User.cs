using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Identity;

namespace Management.Data.Model
{
    /// <summary>
    /// The <c>User</c> class.
    /// Describes the user entity and extends the ASP.NET Core IdentityUser entity
    /// </summary>
    public class User : IdentityUser
    {
        /// <value>Gets and Sets the FirstName</value>
        public string FirstName { get; set; } = null!;
        /// <value>Gets and Sets the LastName</value>
        public string LastName { get; set; } = null!;
        /// <value>Gets and Sets the Gender</value>
        public string? Gender { get; set; } = null!;
        /// <value>Gets and Sets the Birthday</value>
        public string? Birthday { get; set; } = null!;
        /// <value>Gets and Sets the List of assigned Products</value>
        public HashSet<Product> Products { get; set; } = new();
        /// <value>Gets and Sets the time of the creation of the user</value>
        public DateTime CreateObjectDateTime { get; set; } = DateTime.Now;
        /// <value>Gets and Sets the time of the last update of the user</value>
        public DateTime UpdateObjectDateTime { get; set; } = DateTime.Now;
        /// <value>Gets and sets the user, that created the user</value>
        public User? CreateObjectUser { get; set; } = null!;
        public string? CreateObjectUserForeignKey { get; set; } = null!;
        /// <value>Gets and sets the user, that updated the user the last time</value>
        public User? UpdateObjectUser { get; set; } = null!;
        public string? UpdateObjectUserForeignKey { get; set; } = null!;
        /// <value>Gets and sets the WindowsIdentity</value>
        public string? WindowsIdentity { get; set; }
        public override string ToString() => $"{UserName} ({Id})";

        private bool Equals(User other)
        {
            return this.UserName == other.UserName;
        }
        
        /// <summary>
        /// Checks if the user <paramref name="obj"/> is equal, by reference or <paramref name="obj"/> has the same type and the same UserName
        /// </summary>
        /// <param name="obj">to check if equal</param>
        /// <returns>True if the objects have the same reference or they have the same type and the userName is equal</returns>
        public override bool Equals(object? obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((User) obj);
        }

        /// <summary>
        /// Calculates a hash code with the UserName attribute
        /// </summary>
        /// <returns>A hash code</returns>
        public override int GetHashCode()
        {
            return RuntimeHelpers.GetHashCode(this.UserName);
        }
    }
}