using Management.Data.Model;
using OpenIddict.Abstractions;

// ReSharper disable InconsistentNaming
namespace Auth.ViewModel
{
    public record LoginViewModel
    {
        public Product? product { get; }
        public string? message { get; }
        public OpenIddictRequest request { get;}

        public LoginViewModel(OpenIddictRequest request, Product? product, string? message)
        {
            this.product = product;
            this.message = message;
            this.request = request;
        }
    }
}