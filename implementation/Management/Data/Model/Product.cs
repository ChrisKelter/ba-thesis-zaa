using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using OpenIddict.EntityFrameworkCore.Models;

namespace Management.Data.Model
{
    public class Product : OpenIddictEntityFrameworkCoreApplication<string, Authorization, Token>
    {
        public HashSet<User> Users { get; set; } = new();
        public DateTime CreateObjectDateTime { get; set; } = DateTime.Now;
        public DateTime UpdateObjectDateTime { get; set; } = DateTime.Now;

        [NotMapped]
        public List<string> RedirectUriStrings
        {
            get => JsonConvert.DeserializeObject<List<string>>(RedirectUris);
            set => RedirectUris = JsonConvert.SerializeObject(value);
        }

        public User? CreateObjectUser { get; set; }
        public string? CreateObjectUserForeignKey { get; set; } = null!;

        public User? UpdateObjectUser { get; set; }
        public string? UpdateObjectUserForeignKey { get; set; } = null!;

        protected bool Equals(Product other)
        {
            return this.Id == other.Id;
        }

        public override bool Equals(object? obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((Product) obj);
        }

        public override int GetHashCode()
        {
            return RuntimeHelpers.GetHashCode(Id);
        }

        public override string ToString() => $"DisplayName: {DisplayName}, ClientId: {ClientId}, Id: {Id}";
    }
}