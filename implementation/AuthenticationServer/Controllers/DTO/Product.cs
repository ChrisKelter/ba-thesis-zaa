using System;
using System.Collections.Generic;
using AuthenticationService.Data.Model;

namespace AuthenticationService.Controllers.DTO
{
    public class Product
    {
        public Product()
        {
        }

        public Product(Data.Model.Product p)
        {
            Id = p.Id;
            Name = p.Name;
            RedirectUris = p.RedirectUris;
        }

        public string? Id { get; set; }
        public string Name { get; set; }
        public List<Uri> RedirectUris { get; set; }

        public override string ToString() => $"{Name} ({Id})";
    }
}