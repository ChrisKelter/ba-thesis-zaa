using System;
using Management.Data.Model;
using OpenIddict.EntityFrameworkCore.Models;

namespace Management.Data
{
    public sealed class Authorization : OpenIddictEntityFrameworkCoreAuthorization<string, Product, Token>
    {
        public Authorization() => Id = Guid.NewGuid().ToString();
    }

    public sealed class Token : OpenIddictEntityFrameworkCoreToken<string, Product, Authorization>
    {
        public Token() => Id = Guid.NewGuid().ToString();
    }

    public class Scope : OpenIddictEntityFrameworkCoreScope {}
}