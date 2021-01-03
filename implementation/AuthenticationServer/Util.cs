using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Web;

namespace AuthenticationService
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
        
        public static string RandomString(int length)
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
    }
}