using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;
using Auth;
using Newtonsoft.Json;
using OpenIddict.Abstractions;
using OpenIddict.EntityFrameworkCore.Models;

namespace Management.Data.Model
{
    public sealed class Product : OpenIddictEntityFrameworkCoreApplication<string, Authorization, Token>
    {
        public HashSet<User> Users { get; set; } = new();
        public DateTime CreateObjectDateTime { get; set; } = DateTime.Now;
        public DateTime UpdateObjectDateTime { get; set; } = DateTime.Now;

        public User? CreateObjectUser { get; set; }
        public string? CreateObjectUserForeignKey { get; set; } = null!;

        public User? UpdateObjectUser { get; set; }
        public string? UpdateObjectUserForeignKey { get; set; } = null!;


        [NotMapped]
        public ImmutableList<string> RedirectUriStrings
        {
            get => RedirectUris is null
                ? ImmutableList<string>.Empty
                : JsonConvert.DeserializeObject<ImmutableList<string>>(RedirectUris);
            set => RedirectUris = JsonConvert.SerializeObject(value);
        }

        private static readonly string DefaultPermissions = JsonConvert.SerializeObject(
            new List<string>
            {
                OpenIddictConstants.Permissions.Endpoints.Authorization,
                OpenIddictConstants.Permissions.Endpoints.Token,

                OpenIddictConstants.Permissions.GrantTypes.AuthorizationCode,
                OpenIddictConstants.Permissions.GrantTypes.RefreshToken,

                OpenIddictConstants.Permissions.ResponseTypes.Code,

                OpenIddictConstants.Permissions.Prefixes.Scope + OpenIddictConstants.Scopes.Profile,
                OpenIddictConstants.Permissions.Prefixes.Scope +  OpenIddictConstants.Scopes.Email,
                OpenIddictConstants.Permissions.Prefixes.Scope + CustomScopes.WindowsAuth,
            });

        public Product()
        {
            Type = OpenIddictConstants.ClientTypes.Public;
            ConsentType = OpenIddictConstants.ConsentTypes.Implicit;
            Requirements = RequirePkce;
            Permissions = DefaultPermissions;
        }


        private static readonly string RequirePkce = JsonConvert.SerializeObject(
            new List<string>
            {
                OpenIddictConstants.Requirements.Features.ProofKeyForCodeExchange
            });

        private bool Equals(Product other)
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