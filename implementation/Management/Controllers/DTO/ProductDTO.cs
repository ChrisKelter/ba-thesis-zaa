using System.Collections.Generic;
using System.Linq;
using Management.Data.Model;

namespace Management.Controllers.DTO
{
    public class ProductDTO
    {
        public string ID { get; set; } = null!;

        public string ClientID { get; set; } = null!;
        public string Name { get; set; } = null!;
        public List<string> RedirectUris { get; set; } = new();
        
        public ProductDTO() { }

        public ProductDTO(Product product)
        {
            ID = product.ID;
            // TODO add client id
            Name = product.Name;
            RedirectUris = product.RedirectUris.Select(u => u.ToString()).ToList();
        }
    }
}