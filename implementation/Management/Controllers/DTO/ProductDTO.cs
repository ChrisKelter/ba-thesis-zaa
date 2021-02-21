using System.Collections.Generic;
using System.Linq;
using Management.Data.Model;

namespace Management.Controllers.DTO
{
    public class ProductDTO
    {
        public string? ID { get; set; }

        public string? ClientID { get; set; }
        public string Name { get; set; } = null!;
        public List<string> RedirectUris { get; set; } = new();
        
        public ProductDTO() { }

        public ProductDTO(Product product)
        {
            ID = product.ID;
            ClientID = product.ClientID;
            Name = product.Name;
            RedirectUris = product.RedirectUris.Select(u => u.ToString()).ToList();
        }
    }
}