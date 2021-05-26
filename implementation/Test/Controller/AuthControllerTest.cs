using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Management;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using OpenIddict.Abstractions;
using OpenIddict.Server;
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
            var queryString = OpenIdRequestQuery(out string _, out string _);
            HttpResponseMessage response = await _client.GetAsync("/connect/authorize" + queryString);
            Assert.AreEqual(HttpStatusCode.Redirect, response.StatusCode);
            var redirectUri = response.Headers.Location;
            Assert.IsNotNull(redirectUri);
            Assert.IsTrue(redirectUri!.OriginalString.Contains("windows-authorize"), redirectUri.ToString());
        }

        [Test]
        public async Task AuthorizeRedirectNoWindows()
        {
            var queryString = OpenIdRequestQuery(out string _, out string _, scope:"openid");
            HttpResponseMessage response = await _client.GetAsync("/connect/authorize"+queryString);
            Assert.AreEqual(HttpStatusCode.Redirect, response.StatusCode);
            var redirectUri = response.Headers.Location;
            Assert.IsNotNull(redirectUri);
            Assert.IsTrue(redirectUri!.OriginalString.Contains("form-authorize"), redirectUri.ToString());
        }
        
        [Test]
        public async Task GetLoginForm()
        {
            var queryString = OpenIdRequestQuery(out string _, out string _, clientId:"management-client-id");
            HttpResponseMessage response = await _client.GetAsync("/connect/form-authorize"+queryString);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task GetLoginFormInvalidClientId()
        {
            var queryString = OpenIdRequestQuery(out string _, out string _, clientId:"invalid");
            HttpResponseMessage response = await _client.GetAsync("/connect/form-authorize"+queryString);
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Test]
        public async Task InvalidProductId()
        {
            var form = OpenIdRequestForm(out string state, out string codeVerifier, clientId: "invalid",
                username: "admin",
                password: "Passwd1!");

            var authResponse = await _client.PostAsync(AuthEndpoint, form);

            Assert.AreEqual(HttpStatusCode.BadRequest, authResponse.StatusCode);
            Assert.IsNotNull(authResponse.Content);

            var responseString = await authResponse.Content.ReadAsStringAsync();

            Assert.IsTrue(responseString.Contains("invalid_request"));
            Assert.IsTrue(responseString.Contains("client_id"));
        }

        [Test]
        public async Task InvalidRedirectUri()
        {
            var form = OpenIdRequestForm(out string state, out string codeVerifier,
                redirectUri: "https://invalid.example.com");
            var authResponse = await _client.PostAsync(AuthEndpoint, form);

            Assert.AreEqual(HttpStatusCode.BadRequest, authResponse.StatusCode);
            Assert.IsNotNull(authResponse.Content);

            var responseString = await authResponse.Content.ReadAsStringAsync();
            
            Assert.IsTrue(responseString.Contains("invalid_request"));
            Assert.IsTrue(responseString.Contains("redirect_uri"));
        }

        [Test]
        public async Task InvalidResponseType()
        {
            var form = OpenIdRequestForm(out string state, out string codeVerifier, responseType: "invalid");
            var authResponse = await _client.PostAsync(AuthEndpoint, form);

            Assert.AreEqual(HttpStatusCode.BadRequest, authResponse.StatusCode);
            var responseString = await authResponse.Content.ReadAsStringAsync();

            Assert.IsTrue(responseString.Contains("unsupported_response_type"));
        }

        [Test]
        public async Task InvalidCodeChallengeMethod()
        {
            var form = OpenIdRequestForm(out string state, out string codeVerifier, codeChallengeMethod: "invalid");
            var authResponse = await _client.PostAsync(AuthEndpoint, form);

            Assert.AreEqual(HttpStatusCode.BadRequest, authResponse.StatusCode);

            var responseString = await authResponse.Content.ReadAsStringAsync();

                        
            Assert.IsTrue(responseString.Contains("invalid_request"));
            Assert.IsTrue(responseString.Contains("code_challenge_method"));
        }
        
        [Test]
        public async Task InvalidPassword()
        {
            var form = OpenIdRequestForm(out string _, out string codeVerifier, username: "admin", password: "invalid");

            var authResponse = await _client.PostAsync(AuthEndpoint, form);

            Assert.AreEqual(HttpStatusCode.OK, authResponse.StatusCode);
            var responseString = await authResponse.Content.ReadAsStringAsync();

            Assert.IsTrue(responseString.Contains("invalid credentials"));
        }

        [Test]
        public async Task InvalidUsername()
        {
            var form = OpenIdRequestForm(out string state, out string codeVerifier, username: "invalid",
                password: "invalid");

            var authResponse = await _client.PostAsync(AuthEndpoint, form);

            Assert.AreEqual(HttpStatusCode.OK, authResponse.StatusCode);
            var responseString = await authResponse.Content.ReadAsStringAsync();

            Assert.IsTrue(responseString.Contains("invalid credentials"));
        }

        [Test]
        public async Task UnauthorizedForProduct()
        {
            var form = OpenIdRequestForm(out string state, out string codeVerifier, username: "franz",
                password: "Passwd1!");

            var authResponse = await _client.PostAsync(AuthEndpoint, form);

            Assert.AreEqual(HttpStatusCode.OK, authResponse.StatusCode);
            var responseString = await authResponse.Content.ReadAsStringAsync();

            Assert.IsTrue(responseString.Contains("invalid credentials"));
        }


        [Test]
        public async Task NoGrantType()
        {
            var tokenForm = new FormUrlEncodedContent(new KeyValuePair<string?, string?>[]
            {
                new("client_id", "management-client-id"),
            });
            var response = await _client.PostAsync(TokenEndpoint, tokenForm);

            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
            var responseString = await response.Content.ReadAsStringAsync();
            var responseJson = JObject.Parse(responseString);
            var error = responseJson.GetValue("error");
            Assert.IsNotNull(error);
            Assert.AreEqual("invalid_request", error!.ToString());
            Assert.IsTrue(responseJson.GetValue("error_description")!.ToString().Contains("grant_type"));
        }

        [Test]
        public async Task InvalidGrantType()
        {
            var tokenForm = new FormUrlEncodedContent(new KeyValuePair<string?, string?>[]
            {
                new("grant_type", "invalid_grant"),
                new("client_id", "management-client-id"),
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
                new("client_id", "management-client-id"),
            });

            var refreshResponse = await _client.PostAsync(TokenEndpoint, refreshForm);

            Assert.AreEqual(HttpStatusCode.BadRequest, refreshResponse.StatusCode);
            var result = JObject.Parse(refreshResponse.Content.ReadAsStringAsync().Result);
            Assert.AreEqual("invalid_request", result["error"]?.ToString());
            Assert.IsTrue(result["error_description"]!.ToString().Contains("refresh_token"));
        }

        [Test]
        public async Task RefreshWithInvalidToken()
        {
            var refreshForm = new FormUrlEncodedContent(new KeyValuePair<string?, string?>[]
            {
                new("grant_type", "refresh_token"),
                new("client_id", "management-client-id"),
                new("refresh_token", "invalidRefreshToken"),
            });

            var refreshResponse = await _client.PostAsync(TokenEndpoint, refreshForm);

            Assert.AreEqual(HttpStatusCode.BadRequest, refreshResponse.StatusCode);
            var result = JObject.Parse(refreshResponse.Content.ReadAsStringAsync().Result);
            Assert.AreEqual("invalid_grant", result["error"]?.ToString());
            Assert.IsTrue(result["error_description"]?.ToString().Contains("refresh"));
        }

        [Test]
        public async Task AuthorizeAdminFLow()
        {
            var form = OpenIdRequestForm(out string state, out string codeVerifier);
            var authResponse = await _client.PostAsync(AuthEndpoint, form);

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
                new("client_id", "management-client-id"),
                new("redirect_uri", "https://management.example.com/login"),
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
                new("client_id", "management-client-id"),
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
            var form = OpenIdRequestForm(out string state, out string codeVerifier, username: null, password: null);
            var authResponse = await _client.PostAsync("/connect/windows-authorize", form);

            Assert.AreEqual(HttpStatusCode.Unauthorized, authResponse.StatusCode);

            var responseString = await authResponse.Content.ReadAsStringAsync();
            Assert.True(responseString.Contains("meta http-equiv=\"refresh\""));
        }

        [Test]
        public async Task WindowsAuthorizeAdmin()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithWindowsAdmin();
            var client = factory.CreateClientWithTestAuth();

            var form = OpenIdRequestForm(out string state, out string codeVerifier);
            var authResponse = await client.PostAsync("/connect/windows-authorize", form);

            Assert.AreEqual(HttpStatusCode.Redirect, authResponse.StatusCode);

            Assert.IsNotNull(authResponse.Headers.Location);
            var redirect = authResponse.Headers.Location!;
            var redirectQuery = HttpUtility.ParseQueryString(new UriBuilder(redirect).Query);

            var returnState = redirectQuery["state"];
            Assert.AreEqual(state, returnState);

            var code = redirectQuery["code"];
            Assert.IsNotNull(code);
        }       
        
        [Test]
        public async Task AuthorizeProfileEmailScopes()
        {
            var form = OpenIdRequestForm(out string state, out string codeVerifier, scope: "openid offline_access profile email");
            var authResponse = await _client.PostAsync(AuthEndpoint, form);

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
                new("client_id", "management-client-id"),
                new("redirect_uri", "https://management.example.com/login"),
            });

            var tokenResponse = await _client.PostAsync(TokenEndpoint, tokenForm);
            var tokenResponseBody = await tokenResponse.Content.ReadAsStringAsync();
            Assert.AreEqual(HttpStatusCode.OK, tokenResponse.StatusCode, tokenResponseBody);
            JObject jsonToken = JObject.Parse(tokenResponseBody);


            var idToken = jsonToken["id_token"];
            Assert.IsNotNull(idToken,jsonToken.ToString());
            var parsedToken = (JwtSecurityToken) new JwtSecurityTokenHandler().ReadToken(idToken!.ToString());
            var claims = parsedToken.Claims;
            Assert.IsNotNull(claims, parsedToken.ToString());
            var familyName = claims.FirstOrDefault(claim => claim.Type.Equals(OpenIddictConstants.Claims.FamilyName));
            var givenName = claims.FirstOrDefault(claim => claim.Type.Equals(OpenIddictConstants.Claims.GivenName));
            var id = claims.FirstOrDefault(claim => claim.Type.Equals(OpenIddictConstants.Claims.Subject));
            var email = claims.FirstOrDefault(claim => claim.Type.Equals(OpenIddictConstants.Claims.Email));
            
            Assert.IsNotNull(familyName, claims.ToString());
            Assert.IsNotNull(givenName, claims.ToString());
            Assert.IsNotNull(id, claims.ToString());
            Assert.IsNotNull(email, claims.ToString());
        }

        private static FormUrlEncodedContent OpenIdRequestForm(out string state, out string codeVerifier,
            string clientId = "management-client-id",
            string redirectUri = "https://management.example.com/login",
            string responseType = "code",
            string codeChallengeMethod = "S256",
            string? challenge = null,
            string scope = "openid offline_access",
            string? username = "admin",
            string? password = "Passwd1!")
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

            return new FormUrlEncodedContent(new KeyValuePair<string?, string?>[]
            {
                new("response_type", responseType),
                new("client_id", clientId),
                new("redirect_uri", redirectUri),
                new("code_challenge", challenge),
                new("code_challenge_method", codeChallengeMethod),
                new("state", state),
                new("scope", scope),
                new("username", username),
                new("password", password),
            });
        }

        private static string OpenIdRequestQuery(out string state, out string codeVerifier,
            string clientId = "management-client-id",
            string redirectUri = "https://management.example.com/login",
            string responseType = "code",
            string codeChallengeMethod = "S256",
            string? challenge = null,
            string scope = "openid offline_access windows_auth")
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
            return $"?{query}";
        }
    }
}