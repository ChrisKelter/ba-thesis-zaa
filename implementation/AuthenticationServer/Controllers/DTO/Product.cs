using System;
using AuthenticationService.Data.Model;

namespace AuthenticationService.Controllers.DTO
{
    public class Product
    {
        public Product(Data.Model.Product p)
        {
            Id = p.Id;
            Name = p.Name;
            RedirectUri = p.RedirectUri;
        }

        public string Id { get; set; }
        public string Name { get; set; }
        public Uri RedirectUri { get; set; }
    }
}