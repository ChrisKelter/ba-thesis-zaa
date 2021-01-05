using System;
using System.Collections.Generic;
using Management.Data.Model;

namespace Management.Controllers.DTO
{
    public class ProductDTO
    {
        public ProductDTO()
        {
        }

        public ProductDTO(Product p)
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