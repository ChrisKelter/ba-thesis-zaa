using System.Collections.Generic;
using System.Linq;
using AuthenticationService.Data.Model;

namespace AuthenticationService.Controllers.DTO
{
    public class User
    {
        public string Id { get; set; }
        public string Username { get; set; }

        public string Email { get; set; }
        public IList<Product> Products { get; set; }
        public IList<string> Roles { get; set; }

        public User(Data.Model.User u, IList<string>? roles)
        {
            Id = u.Id;
            Username = u.UserName;
            Products = u.Products.Select(p => new Product(p)).ToList();
            Email = u.Email;
            Roles = roles ?? new List<string>();
        }
    }
}