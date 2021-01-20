using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Management.Data.Model
{
    public class Product
    {
        public DateTime ObjectCreatedDateTime { get; set; } = DateTime.Now;
        public DateTime ObjectChangedDateTime { get; set; } = DateTime.Now;

        public string ObjectCreatedUserID { get; set; } = null!; 
        public string ObjectChangedUserID { get; set; } = null!; 
        
        [Key] public string Id { get; set; } = Guid.NewGuid().ToString();
        public HashSet<User> Users { get; set; } = new();
        public string Name { get; set; } = null!;
        public List<Uri> RedirectUris { get; set; } = null!;
        
        protected bool Equals(Product other)
        {
            return this.Id == other.Id;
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
            return RuntimeHelpers.GetHashCode(Id);
        }
    }
}