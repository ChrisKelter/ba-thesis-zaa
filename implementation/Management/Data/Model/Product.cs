using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using OpenIddict.Abstractions;
using OpenIddict.EntityFrameworkCore.Models;

namespace Management.Data.Model
{
    public class Product : OpenIddictEntityFrameworkCoreApplication<string, Authorization, Token>
    {
        public HashSet<User> Users { get; set; } = new();
        public DateTime CreateObjectDateTime { get; set; } = DateTime.Now;
        public DateTime UpdateObjectDateTime { get; set; } = DateTime.Now;
        
        public User? CreateObjectUser { get; set; }
        public string? CreateObjectUserForeignKey { get; set; } = null!;

        public User? UpdateObjectUser { get; set; }
        public string? UpdateObjectUserForeignKey { get; set; } = null!;


        [NotMapped]
        public List<string> RedirectUriStrings
        {
            get => RedirectUris is null ? new List<string>() : JsonConvert.DeserializeObject<List<string>>(RedirectUris);
            set
            {
                Console.Out.WriteLine("setting redirect uris: input is "+value);
                RedirectUris = JsonConvert.SerializeObject(value);
                Console.Out.WriteLine("set redirect uris:new val "+RedirectUris);
            }
        }


        [NotMapped]
        public override string? Permissions
        {
            get => _Permissions;
            set => throw new Exception("can't change permissions");
        }

        [NotMapped] private static readonly string _Permissions = JsonConvert.SerializeObject(
            new List<string>
            {
                OpenIddictConstants.Permissions.Endpoints.Authorization,
                OpenIddictConstants.Permissions.Endpoints.Token,

                OpenIddictConstants.Permissions.GrantTypes.AuthorizationCode,
                OpenIddictConstants.Permissions.GrantTypes.RefreshToken,

                OpenIddictConstants.Permissions.ResponseTypes.Code,
            });

        [NotMapped]
        public override string? Requirements
        {
            get => _Requirements;
            set => throw new Exception("can't change permissions");
        }

        [NotMapped] private static readonly string _Requirements = JsonConvert.SerializeObject(
            new List<string>
            {
                OpenIddictConstants.Requirements.Features.ProofKeyForCodeExchange
            });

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