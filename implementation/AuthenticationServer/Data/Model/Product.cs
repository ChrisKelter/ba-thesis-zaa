using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AuthenticationService.Data.Model
{
    public class Product
    {
        [Key] public string Id { get; set; } = Guid.NewGuid().ToString();
        public HashSet<User> Users { get; set; } = new();
        public string Name { get; set; } = null!;
        public List<Uri> RedirectUris { get; set; } = null!;
    }
}