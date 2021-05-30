using System.Collections.Immutable;
using Management.Data.Model;
using Newtonsoft.Json;

namespace Management.Controllers.DTO
{
    public class ProductDTO
    {
        /// <summary>
        /// The <c>ProductDTO</c> class.
        /// It is the data transfer object for transferring product data via the REST API.
        /// </summary>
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