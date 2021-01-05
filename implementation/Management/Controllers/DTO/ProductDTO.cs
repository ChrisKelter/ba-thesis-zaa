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

        public string? Id { get; set; } = null!;
        public string Name { get; set; } = null!;
        public List<Uri> RedirectUris { get; set; } = null!;

        public override string ToString() => $"{Name} ({Id})";
    }
}