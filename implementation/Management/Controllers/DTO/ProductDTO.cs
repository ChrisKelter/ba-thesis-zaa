using System.Collections.Immutable;
using Management.Data.Model;
using Newtonsoft.Json;

namespace Management.Controllers.DTO
{
    /// <summary>
    /// The <c>ProductDTO</c> class.
    /// This class represents the data transfer object for transferring product data via the REST API.
    /// </summary>
    public class ProductDTO
    {
        /// <value>Id that identifies the product</value>
        public string? ID { get; set; }

        /// <value>ClientID of the product, given by the OAuth standard</value>
        public string? ClientID { get; set; }
        /// <value>Name of the product</value>
        public string Name { get; set; } = null!;
        /// <value>Redirect uris for the product</value>
        public ImmutableList<string> RedirectUris { get; set; } = ImmutableList<string>.Empty;

        /// <inheritdoc cref="ProductDTO" />
        public ProductDTO() { }

        /// <summary>
        /// Creates a ProductDTO object from a <paramref name="product"/>
        /// </summary>
        /// <param name="product">Product from which the object should be created.</param>
        public ProductDTO(Product product)
        {
            ID = product.Id;
            ClientID = product.ClientId;
            Name = product.DisplayName??"";
            RedirectUris = JsonConvert.DeserializeObject<ImmutableList<string>>(product.RedirectUris);
        }
    }
}