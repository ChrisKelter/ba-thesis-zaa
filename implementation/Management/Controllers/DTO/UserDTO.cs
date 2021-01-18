using System;
using System.Collections.Generic;
using System.Linq;
using Management.Data.Model;

namespace Management.Controllers.DTO
{
    public class UserDTO
    {
        public string? Id { get; set; } = null!;
        public string Username { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string? Password { get; set; } = null!;
        public IList<Product> Products { get; set; } = new List<Product>();
        public IList<string> Roles { get; set; } = new List<string>();

        public UserDTO(User u)
        {
            Id = u.Id;
            Username = u.UserName;
            Products = u.Products.ToList();
            Email = u.Email;
            Roles = u.Roles;
        }
        
        public UserDTO() {}

        protected bool Equals(UserDTO other)
        {
            return Id == other.Id && Username == other.Username;
        }

        public override bool Equals(object? obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((UserDTO) obj);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Username);
        }
    }
}