using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Management.Data.Model
{
    public class Product
    {
        [Key] public string ID { get; set; } = Guid.NewGuid().ToString();

        public string ClientID { get; set; } = null!;
        public HashSet<User> Users { get; set; } = new();
        public string Name { get; set; } = null!;
        public List<Uri> RedirectUris { get; set; } = null!;
        
        public DateTime CreateObjectDateTime { get; set; } = DateTime.Now;
        public DateTime UpdateObjectDateTime { get; set; } = DateTime.Now;

        public User? CreateObjectUser { get; set; } = null!;
        public string? CreateObjectUserForeignKey { get; set; } = null!;

        public User? UpdateObjectUser { get; set; } = null!;
        public string? UpdateObjectUserForeignKey { get; set; } = null!;
        
        protected bool Equals(Product other)
        {
            return this.ID == other.ID;
        }

        public override bool Equals(object? obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((Product) obj);
        }
        public override int GetHashCode()
        {
            return RuntimeHelpers.GetHashCode(ID);
        }
    }
}