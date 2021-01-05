using System.Collections.Generic;
using System.Linq;
using AuthenticationService.Data.Model;

namespace AuthenticationService.Controllers.DTO
{
    public class UserDTO
    {
        public string Id { get; set; }
        public string Username { get; set; }

        public string Email { get; set; }
        public IList<ProductDTO> Products { get; set; }
        public IList<string> Roles { get; set; }

        public UserDTO(User u, IList<string>? roles)
        {
            Id = u.Id;
            Username = u.UserName;
            Products = u.Products.Select(p => new ProductDTO(p)).ToList();
            Email = u.Email;
            Roles = roles ?? new List<string>();
        }
    }
}