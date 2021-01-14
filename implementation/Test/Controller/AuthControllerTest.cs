using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Management;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using Startup = Auth.Startup;

namespace Test.Controller
{
    public class AuthControllerTest
    {
        [Test]
        public async Task AuthorizeGetNoParams()
        {
            var factory = new CustomWebApplicationFactory<Startup>();
            var client = factory.CreateClientWithoutTestAuth();
            var response = await client.GetAsync("/auth/authorize");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.IsTrue(responseString.Contains("invalid client_id!"));
        }

        [Test]
        public async Task AuthorizeAdminFLow()
        {
            var factory = new CustomWebApplicationFactory<Startup>();
            var client = factory.CreateClientWithoutTestAuth();

            Uri authEndpoint = new Uri("/auth/authorize", UriKind.Relative);
            var codeVerifier = Util.RandomString(128);

            using SHA256 hasher = SHA256.Create();
            var hashed = hasher.ComputeHash(Encoding.UTF8.GetBytes(codeVerifier));

            var challenge = Base64UrlEncoder.Encode(hashed);

            var state = Util.RandomString(16);

            var query = HttpUtility.ParseQueryString(string.Empty);
            query["response_type"] = "code";
            query["client_id"] = "management";
            query["redirect_uri"] = "https://management.example.com/login";
            query["code_challenge"] = challenge;
            query["code_challenge_method"] = "S256";
            query["state"] = state;
            query["scope"] = "all the access i want";

            var loginForm = new FormUrlEncodedContent(new KeyValuePair<string?, string?>[]
            {
                new("user", "admin"),
                new("password", "Passwd1!"),
            });
            var authResponse = await client.PostAsync($"{authEndpoint}?{query}", loginForm);

            Assert.AreEqual(HttpStatusCode.Redirect, authResponse.StatusCode);
            Assert.IsNotNull(authResponse.Headers.Location);
            var redirect = authResponse.Headers.Location!;
            var redirectQuery = HttpUtility.ParseQueryString(new UriBuilder(redirect).Query);

            var returnState = redirectQuery["state"];
            Assert.AreEqual(state, returnState);

            var code = redirectQuery["code"];
            Assert.IsNotNull(code);

            var tokenEndpoint = new Uri("/auth/token", UriKind.Relative);


            var tokenForm = new FormUrlEncodedContent(new KeyValuePair<string?, string?>[]
            {
                new("grant_type", "authorization_code"),
                new("code_verifier", codeVerifier),
                new("code", code),
                new("client_id", "management"),
            });

            var tokenResponse = await client.PostAsync(tokenEndpoint.ToString(), tokenForm);
            var tokenResponseBody = await tokenResponse.Content.ReadAsStringAsync();
            Assert.AreEqual(HttpStatusCode.OK, tokenResponse.StatusCode, tokenResponseBody);
            JObject jsonToken = JObject.Parse(tokenResponseBody);

            var accessToken = jsonToken["access_token"]?.ToString();
            var refreshToken = jsonToken["refresh_token"]?.ToString();
            var expiration = jsonToken["expiration"]?.ToString();

            Assert.IsNotNull(accessToken, jsonToken.ToString());
            Assert.IsNotNull(refreshToken, jsonToken.ToString());
            Assert.IsNotNull(expiration, jsonToken.ToString());


            var refreshForm = new FormUrlEncodedContent(new KeyValuePair<string?, string?>[]
            {
                new("grant_type", "refresh_token"),
                new("refresh_token", refreshToken),
            });

            var refreshResponse = await client.PostAsync(tokenEndpoint.ToString(), refreshForm);
            var refreshResponseBody = await refreshResponse.Content.ReadAsStringAsync();
            Assert.AreEqual(HttpStatusCode.OK, refreshResponse.StatusCode, refreshResponseBody);
            jsonToken = JObject.Parse(refreshResponseBody);

            accessToken = jsonToken["access_token"]?.ToString();
            refreshToken = jsonToken["refresh_token"]?.ToString();
            expiration = jsonToken["expiration"]?.ToString();

            Assert.IsNotNull(accessToken, jsonToken.ToString());
            Assert.IsNotNull(refreshToken, jsonToken.ToString());
            Assert.IsNotNull(expiration, jsonToken.ToString());
        }
    }
}