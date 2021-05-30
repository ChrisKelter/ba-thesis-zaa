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
    /// <summary>
    /// The <c>Product</c> class.
    /// Describes the product entity and extends the OpenIddict application entity
    /// </summary>
    public sealed class Product : OpenIddictEntityFrameworkCoreApplication<string, Authorization, Token>
    {
        /// <value>Gets and Sets the List of assigned users</value>
        public HashSet<User> Users { get; set; } = new();
        /// <value>Gets and Sets the time of the creation of the product</value>
        public DateTime CreateObjectDateTime { get; set; } = DateTime.Now;
        /// <value>Gets and Sets the time of the last update of the product</value>
        public DateTime UpdateObjectDateTime { get; set; } = DateTime.Now;
        /// <value>Gets and sets the user, that created the product</value>
        public User? CreateObjectUser { get; set; }
        
        public string? CreateObjectUserForeignKey { get; set; } = null!;
        /// <value>Gets and sets the user, that updated the product the last time</value>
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

        
        /// <summary>
        /// Checks is <paramref name="obj"/> is equal by reference or <paramref name="obj"/> has the same type and the value of
        /// the id attribute is equal.
        /// </summary>
        /// <param name="obj">Object to check</param>
        /// <returns>True if the object reference is equal or the type is equal and the id attribute has the same value</returns>
        public override bool Equals(object? obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((Product) obj);
        }

        /// <summary>
        /// Calculates a hash code with the id attribute
        /// </summary>
        /// <returns>A hash code</returns>
        public override int GetHashCode()
        {
            return RuntimeHelpers.GetHashCode(Id);
        }

        public override string ToString() => $"DisplayName: {DisplayName}, ClientId: {ClientId}, Id: {Id}";
    }
}