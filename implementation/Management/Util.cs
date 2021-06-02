using System;
using System.Collections.Generic;
using System.IO;
using System.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Web;
using System.Security.Claims;
using OpenIddict.Abstractions;

namespace Management
{
    public static class Util
    {
        public static string AppendArguments(this Uri uri, params KeyValuePair<string, string?>[] args)
        {
            var uriBuilder = new UriBuilder(uri);
            var query = HttpUtility.ParseQueryString(uriBuilder.Query);
            foreach (var (key, value) in args)
            {
                if (value is not null)
                    query[key] = value;
            }

            uriBuilder.Query = query.ToString();
            return uriBuilder.ToString();
        }

        public static string RandomString(uint length)
        {
            const string chars = "abcdefghijklmnopqrstuvwxyz0123456789";

            using var rng = new RNGCryptoServiceProvider();
            byte[] randomBytes = new byte[length];
            var randomString = new char[length];

            rng.GetBytes(randomBytes);

            for (var i = 0; i < length; i++)
            {
                randomString[i] = chars[randomBytes[i] % chars.Length];
            }

            return new string(randomString);
        }

        public static X509Certificate2 LoadCertificate(string thumbprint)
        {
            using var certStore = new X509Store(StoreName.My, StoreLocation.CurrentUser);
            certStore.Open(OpenFlags.ReadOnly | OpenFlags.OpenExistingOnly);
            var find = certStore.Certificates.Find(X509FindType.FindByThumbprint, thumbprint, false);
            if (find.Count != 1)
                throw new SecurityException($"Could not find certificate with thumbprint {thumbprint} in store!");
            return find[0]!;
        }

        public static string? UserId(this ClaimsPrincipal user) =>
            user.FindFirst(OpenIddictConstants.Claims.Subject)?.Value;

        public static string ClientAppPath()
        {
            var currentDir = AppContext.BaseDirectory;
            DirectoryInfo? parentDir = Directory.GetParent(currentDir);
            while (parentDir is not null && parentDir.Exists && parentDir.Name.ToLower() != "implementation")
            {
                parentDir = parentDir.Parent;
            }

            if (parentDir is not null && parentDir.Name.ToLower() == "implementation")
            {
                return parentDir.FullName + Path.DirectorySeparatorChar + "Management" + Path.DirectorySeparatorChar +
                       "ClientApp";
            }

            throw new FileNotFoundException("could not find ClientApp directory");
        }
    }
}