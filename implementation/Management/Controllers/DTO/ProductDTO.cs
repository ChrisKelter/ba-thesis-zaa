using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Management.Data.Model;
using Newtonsoft.Json;

namespace Management.Controllers.DTO
{
    public class ProductDTO
    {
        public string? ID { get; set; }

        public string? ClientID { get; set; }
        public string Name { get; set; } = null!;
        public ImmutableList<string> RedirectUris { get; set; } = ImmutableList<string>.Empty;
        
        public ProductDTO() { }

        public ProductDTO(Product product)
        {
            ID = product.Id;
            ClientID = product.ClientId;
            Name = product.DisplayName??"";
            RedirectUris = JsonConvert.DeserializeObject<ImmutableList<string>>(product.RedirectUris);
        }
    }
}