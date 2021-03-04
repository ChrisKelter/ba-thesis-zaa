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
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using Startup = Auth.Startup;

namespace Test.Controller
{
    public class AuthControllerTest
    {
        private CustomWebApplicationFactory<Startup>? _factory;
        private HttpClient _client = null!;

        private const string AuthEndpoint = "/connect/form-authorize";
        private const string TokenEndpoint = "/connect/token";

        [SetUp]
        public void SetUp()
        {
            _factory = new CustomWebApplicationFactory<Startup>();
            _client = _factory.CreateClientWithoutTestAuth();
        }

        [TearDown]
        public void TearDown()
        {
            _factory?.Dispose();
            _factory = null;
        }


        [Test]
        public async Task AuthorizeGetNoParams()
        {
            var response = await _client.GetAsync(AuthEndpoint);

            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.IsTrue(responseString.Contains("client_id"));
        }

        [Test]
        public async Task AuthorizeRedirectWindows()
        {
            HttpResponseMessage response = await _client.GetAsync("/connect/authorize");
            Assert.AreEqual(HttpStatusCode.Redirect, response.StatusCode);
            var redirectUri = response.Headers.Location;
            Assert.IsNotNull(redirectUri);
            Assert.IsTrue(redirectUri!.OriginalString.Contains("windows-authorize"));
        }

        [Test]
        public async Task AuthorizeRedirectNoWindows()
        {
            HttpResponseMessage response = await _client.GetAsync("/connect/authorize?state=no-windows");
            Assert.AreEqual(HttpStatusCode.Redirect, response.StatusCode);
            var redirectUri = response.Headers.Location;
            Assert.IsNotNull(redirectUri);
            Assert.IsTrue(redirectUri!.OriginalString.Contains("form-authorize"));
        }

        [Test]
        public async Task InvalidProductId()
        {
            var authRequestUri = AuthRequest(out string state, out string codeVerifier, clientId: "invalid");
            var loginForm = LoginForm("admin", "Passwd1!");
            var authResponse = await _client.PostAsync(authRequestUri, loginForm);

            Assert.AreEqual(HttpStatusCode.OK, authResponse.StatusCode);
            Assert.IsNotNull(authResponse.Content);

            var responseString = await authResponse.Content.ReadAsStringAsync();

            Assert.IsTrue(responseString.Contains("invalid client_id"));
        }

        [Test]
        public async Task InvalidRedirectUri()
        {
            var authRequestUri = AuthRequest(out string state, out string codeVerifier,
                redirectUri: "https://invalid.example.com");
            var loginForm = LoginForm("admin", "Passwd1!");
            var authResponse = await _client.PostAsync(authRequestUri, loginForm);

            Assert.AreEqual(HttpStatusCode.OK, authResponse.StatusCode);
            Assert.IsNotNull(authResponse.Content);

            var responseString = await authResponse.Content.ReadAsStringAsync();

            Assert.IsTrue(responseString.Contains("invalid redirect_uri"));
        }

        [Test]
        public async Task InvalidResponseType()
        {
            var authRequestUri = AuthRequest(out string state, out string codeVerifier, responseType: "invalid");
            var loginForm = LoginForm("admin", "Passwd1!");
            var authResponse = await _client.PostAsync(authRequestUri, loginForm);

            Assert.AreEqual(HttpStatusCode.Redirect, authResponse.StatusCode);
            var redirectUri = authResponse.Headers.Location;
            Assert.IsNotNull(redirectUri);
            var query = HttpUtility.ParseQueryString(redirectUri!.Query);

            Assert.AreEqual(state, query["state"]);
            Assert.AreEqual("invalid_request", query["error"]);
            Assert.AreEqual("invalid response_type", query["error_description"]);
        }

        [Test]
        public async Task InvalidCodeChallengeMethod()
        {
            var authRequestUri = AuthRequest(out string state, out string codeVerifier, codeChallengeMethod: "invalid");
            var loginForm = LoginForm("admin", "Passwd1!");
            var authResponse = await _client.PostAsync(authRequestUri, loginForm);

            Assert.AreEqual(HttpStatusCode.Redirect, authResponse.StatusCode);
            var redirectUri = authResponse.Headers.Location;
            Assert.IsNotNull(redirectUri);
            var query = HttpUtility.ParseQueryString(redirectUri!.Query);

            Assert.AreEqual(state, query["state"]);
            Assert.AreEqual("invalid_request", query["error"]);
            Assert.AreEqual("unsupported code_challenge_method", query["error_description"]);
        }

        [Test]
        public async Task CodeChallengeTooShort()
        {
            var authRequestUri = AuthRequest(out string state, out string codeVerifier, challenge: "too-short");
            var loginForm = LoginForm("admin", "Passwd1!");
            var authResponse = await _client.PostAsync(authRequestUri, loginForm);

            Assert.AreEqual(HttpStatusCode.Redirect, authResponse.StatusCode);
            var redirectUri = authResponse.Headers.Location;
            Assert.IsNotNull(redirectUri);
            var query = HttpUtility.ParseQueryString(redirectUri!.Query);

            Assert.AreEqual(state, query["state"]);
            Assert.AreEqual("invalid_request", query["error"]);
            Assert.AreEqual("invalid code_challenge length", query["error_description"]);
        }

        [Test]
        public async Task CodeChallengeTooLong()
        {
            var authRequestUri = AuthRequest(out string state, out string codeVerifier,
                challenge:
                "too-long-too-long-too-long-too-long-too-long-too-long-too-long-too-long-too-long-too-long-too-long-too-long-too-long-too-long-too");
            var loginForm = LoginForm("admin", "Passwd1!");
            var authResponse = await _client.PostAsync(authRequestUri, loginForm);

            Assert.AreEqual(HttpStatusCode.Redirect, authResponse.StatusCode);
            var redirectUri = authResponse.Headers.Location;
            Assert.IsNotNull(redirectUri);
            var query = HttpUtility.ParseQueryString(redirectUri!.Query);

            Assert.AreEqual(state, query["state"]);
            Assert.AreEqual("invalid_request", query["error"]);
            Assert.AreEqual("invalid code_challenge length", query["error_description"]);
        }

        [Test]
        public async Task DuplicateChallenge()
        {
            var challenge = Util.RandomString(64);
            var authRequestUri = AuthRequest(out string state, out string codeVerifier, challenge: challenge);
            var loginForm = LoginForm("admin", "Passwd1!");

            var authResponse1 = await _client.PostAsync(authRequestUri, loginForm);

            Assert.AreEqual(HttpStatusCode.Redirect, authResponse1.StatusCode);
            var redirectUri1 = authResponse1.Headers.Location;
            Assert.IsNotNull(redirectUri1);
            var query1 = HttpUtility.ParseQueryString(redirectUri1!.Query);

            Assert.AreEqual(state, query1["state"]);
            Assert.IsNotNull(query1["code"]);

            var authResponse2 = await _client.PostAsync(authRequestUri, loginForm);

            Assert.AreEqual(HttpStatusCode.Redirect, authResponse2.StatusCode);
            var redirectUri2 = authResponse2.Headers.Location;
            Assert.IsNotNull(redirectUri2);
            var query2 = HttpUtility.ParseQueryString(redirectUri2!.Query);

            Assert.AreEqual(state, query2["state"]);

            Assert.AreEqual("invalid_request", query2["error"]);
            Assert.AreEqual("duplicate code_challenge", query2["error_description"]);
        }

        [Test]
        public async Task InvalidPassword()
        {
            var authRequestUri = AuthRequest(out string state, out string codeVerifier);
            var loginForm = LoginForm("admin", "invalid");

            var authResponse = await _client.PostAsync(authRequestUri, loginForm);

            Assert.AreEqual(HttpStatusCode.OK, authResponse.StatusCode);
            var responseString = await authResponse.Content.ReadAsStringAsync();

            Assert.IsTrue(responseString.Contains("invalid credentials"));
        }

        [Test]
        public async Task InvalidUsername()
        {
            var authRequestUri = AuthRequest(out string state, out string codeVerifier);
            var loginForm = LoginForm("invalid", "invalid");

            var authResponse = await _client.PostAsync(authRequestUri, loginForm);

            Assert.AreEqual(HttpStatusCode.OK, authResponse.StatusCode);
            var responseString = await authResponse.Content.ReadAsStringAsync();

            Assert.IsTrue(responseString.Contains("invalid credentials"));
        }

        [Test]
        public async Task UnauthorizedForProduct()
        {
            var authRequestUri = AuthRequest(out string state, out string codeVerifier);
            var loginForm = LoginForm("franz", "Passwd1!");

            var authResponse = await _client.PostAsync(authRequestUri, loginForm);

            Assert.AreEqual(HttpStatusCode.OK, authResponse.StatusCode);
            var responseString = await authResponse.Content.ReadAsStringAsync();

            Assert.IsTrue(responseString.Contains("invalid credentials"));
        }


        [Test]
        public async Task NoGrantType()
        {
            var tokenForm = new FormUrlEncodedContent(new KeyValuePair<string?, string?>[]
            {
                new("client_id", "management"),
            });
            var response = await _client.PostAsync(TokenEndpoint, tokenForm);

            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
            var responseString = await response.Content.ReadAsStringAsync();
            var responseJson = JObject.Parse(responseString);
            var error = responseJson.GetValue("error");
            Assert.IsNotNull(error);
            Assert.AreEqual("unsupported_grant_type", error!.ToString());
        }

        [Test]
        public async Task InvalidGrantType()
        {
            var tokenForm = new FormUrlEncodedContent(new KeyValuePair<string?, string?>[]
            {
                new("grant_type", "invalid_grant"),
                new("client_id", "management"),
            });
            var response = await _client.PostAsync(TokenEndpoint, tokenForm);

            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
            var responseString = await response.Content.ReadAsStringAsync();
            var responseJson = JObject.Parse(responseString);
            var error = responseJson.GetValue("error");
            Assert.IsNotNull(error);
            Assert.AreEqual("unsupported_grant_type", error!.ToString());
        }

        [Test]
        public async Task RefreshWithoutToken()
        {
            var refreshForm = new FormUrlEncodedContent(new KeyValuePair<string?, string?>[]
            {
                new("grant_type", "refresh_token"),
            });

            var refreshResponse = await _client.PostAsync(TokenEndpoint, refreshForm);

            Assert.AreEqual(HttpStatusCode.BadRequest, refreshResponse.StatusCode);
            var result = JObject.Parse(refreshResponse.Content.ReadAsStringAsync().Result);
            Assert.AreEqual("invalid_request", result["error"]?.ToString());
            Assert.AreEqual("refresh_token is required", result["error_description"]?.ToString());
        }

        [Test]
        public async Task RefreshWithInvalidToken()
        {
            var refreshForm = new FormUrlEncodedContent(new KeyValuePair<string?, string?>[]
            {
                new("grant_type", "refresh_token"),
                new("refresh_token", "invalidRefreshToken"),
            });

            var refreshResponse = await _client.PostAsync(TokenEndpoint, refreshForm);

            Assert.AreEqual(HttpStatusCode.BadRequest, refreshResponse.StatusCode);
            var result = JObject.Parse(refreshResponse.Content.ReadAsStringAsync().Result);
            Assert.AreEqual("invalid_grant", result["error"]?.ToString());
            Assert.AreEqual("refresh_token invalid", result["error_description"]?.ToString());
        }

        [Test]
        public async Task AuthorizeAdminFLow()
        {
            var authRequestUri = AuthRequest(out string state, out string codeVerifier);
            var loginForm = LoginForm("admin", "Passwd1!");
            var authResponse = await _client.PostAsync(authRequestUri, loginForm);

            Assert.AreEqual(HttpStatusCode.Redirect, authResponse.StatusCode);
            Assert.IsNotNull(authResponse.Headers.Location);
            var redirect = authResponse.Headers.Location!;
            var redirectQuery = HttpUtility.ParseQueryString(new UriBuilder(redirect).Query);

            var returnState = redirectQuery["state"];
            Assert.AreEqual(state, returnState);

            var code = redirectQuery["code"];
            Assert.IsNotNull(code);


            var tokenForm = new FormUrlEncodedContent(new KeyValuePair<string?, string?>[]
            {
                new("grant_type", "authorization_code"),
                new("code_verifier", codeVerifier),
                new("code", code),
                new("client_id", "management"),
            });

            var tokenResponse = await _client.PostAsync(TokenEndpoint, tokenForm);
            var tokenResponseBody = await tokenResponse.Content.ReadAsStringAsync();
            Assert.AreEqual(HttpStatusCode.OK, tokenResponse.StatusCode, tokenResponseBody);
            JObject jsonToken = JObject.Parse(tokenResponseBody);

            var accessToken = jsonToken["access_token"]?.ToString();
            var refreshToken = jsonToken["refresh_token"]?.ToString();
            var expiration = jsonToken["expires_in"]?.ToString();

            Assert.IsNotNull(accessToken, jsonToken.ToString());
            Assert.IsNotNull(refreshToken, jsonToken.ToString());
            Assert.IsNotNull(expiration, jsonToken.ToString());
            Assert.GreaterOrEqual(long.Parse(expiration!), 0);


            var refreshForm = new FormUrlEncodedContent(new KeyValuePair<string?, string?>[]
            {
                new("grant_type", "refresh_token"),
                new("refresh_token", refreshToken),
            });

            var refreshResponse = await _client.PostAsync(TokenEndpoint, refreshForm);
            var refreshResponseBody = await refreshResponse.Content.ReadAsStringAsync();
            Assert.AreEqual(HttpStatusCode.OK, refreshResponse.StatusCode, refreshResponseBody);
            jsonToken = JObject.Parse(refreshResponseBody);

            accessToken = jsonToken["access_token"]?.ToString();
            refreshToken = jsonToken["refresh_token"]?.ToString();
            expiration = jsonToken["expires_in"]?.ToString();

            Assert.IsNotNull(accessToken, jsonToken.ToString());
            Assert.IsNotNull(refreshToken, jsonToken.ToString());
            Assert.IsNotNull(expiration, jsonToken.ToString());
            Assert.GreaterOrEqual(long.Parse(expiration!), 0);
        }

        [Test]
        public async Task WindowsAuthorizeNoIdentity()
        {
            var authRequestUri = AuthRequest(out string state, out string codeVerifier,
                authEndpoint: "/connect/windows-authorize");
            var authResponse = await _client.PostAsync(authRequestUri, new StringContent(""));

            Assert.AreEqual(HttpStatusCode.Unauthorized, authResponse.StatusCode);

            var responseString = await authResponse.Content.ReadAsStringAsync();
            Assert.True(responseString.Contains("meta http-equiv=\"refresh\""));
        }

        [Test]
        public async Task WindowsAuthorizeAdmin()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithWindowsAdmin();
            var client = factory.CreateClientWithTestAuth();

            var authRequestUri = AuthRequest(out string state, out string codeVerifier,
                authEndpoint: "/connect/windows-authorize");
            var authResponse = await client.PostAsync(authRequestUri, new StringContent(""));

            Assert.AreEqual(HttpStatusCode.Redirect, authResponse.StatusCode);

            Assert.IsNotNull(authResponse.Headers.Location);
            var redirect = authResponse.Headers.Location!;
            var redirectQuery = HttpUtility.ParseQueryString(new UriBuilder(redirect).Query);

            var returnState = redirectQuery["state"];
            Assert.AreEqual(state, returnState);

            var code = redirectQuery["code"];
            Assert.IsNotNull(code);
        }

        private static string AuthRequest(out string state, out string codeVerifier,
            string clientId = "management",
            string redirectUri = "https://management.example.com/login",
            string responseType = "code",
            string codeChallengeMethod = "S256",
            string? challenge = null,
            string scope = "openid",
            string authEndpoint = AuthEndpoint)
        {
            if (challenge is null)
            {
                codeVerifier = Util.RandomString(128);
                using SHA256 hasher = SHA256.Create();
                var hashed = hasher.ComputeHash(Encoding.UTF8.GetBytes(codeVerifier));
                challenge = Base64UrlEncoder.Encode(hashed);
            }
            else codeVerifier = "";

            state = Util.RandomString(16);

            var query = HttpUtility.ParseQueryString(string.Empty);
            query["response_type"] = responseType;
            query["client_id"] = clientId;
            query["redirect_uri"] = redirectUri;
            query["code_challenge"] = challenge;
            query["code_challenge_method"] = codeChallengeMethod;
            query["state"] = state;
            query["scope"] = scope;

            return $"{authEndpoint}?{query}";
        }

        private static FormUrlEncodedContent LoginForm(string user, string password) =>
            new(new KeyValuePair<string?, string?>[]
            {
                new("user", user),
                new("password", password),
            });
    }
}