using Management.Data.Model;
using OpenIddict.Abstractions;

// ReSharper disable InconsistentNaming
namespace Auth.ViewModel
{
    /// <summary>
    /// The VieModel for the login form (Login.cdhtml) 
    /// </summary>
    public record LoginViewModel
    {
        /// <summary>
        /// The product from which the authentication request got sent.
        /// To customize the appearance of the login form to a specific product
        /// </summary>
        public Product? product { get; }
        
        /// <summary>
        /// An optional error message
        /// </summary>
        public string? message { get; }

        /// <summary>
        /// Containing the required OpenId Connect authorization request parameters.
        /// </summary>
        public OpenIddictRequest request { get;}

        public LoginViewModel(OpenIddictRequest request, Product? product, string? message)
        {
            this.product = product;
            this.message = message;
            this.request = request;
        }
    }
}