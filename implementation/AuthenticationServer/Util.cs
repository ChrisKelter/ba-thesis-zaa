using System;
using System.Collections.Generic;
using System.Linq;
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
                if (value != null)
                    query[key] = value;
            }
            uriBuilder.Query = query.ToString();
            return uriBuilder.ToString();
        }
    }
}