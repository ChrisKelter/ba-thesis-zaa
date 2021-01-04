using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web;
using Auth.Controllers;
using Auth.DTO;
using Auth.Manager;
using AuthenticationService.Data;
using AuthenticationService.Data.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using NUnit.Framework.Internal;

namespace Test
{
    public class AuthControllerTest
    {
        private AuthController _authController;

        [SetUp]
        public void Setup()
        {
            var max = new User {UserName = "max"};
            var sam = new User {UserName = "sam"};
            var jan = new User {UserName = "jan"};
            var userManager = Mocks.UserManager(new List<User> {max, sam, jan});

            var productRepo = Mocks.ProductRepository(new List<Product>
            {
                new() {Id = "1", Users = new() {max, sam}, RedirectUris = new List<Uri>{new("https://test.example.com/1")}},
                new() {Id = "2", Users = new() {max, jan}, RedirectUris = new List<Uri>{new("https://test.example.com/1")}}
            });

            var challengeRepo = Mocks.ChallengeRepository();
            var configuration = Mocks.Configuration(new List<KeyValuePair<string, string>>
            {
                new("Oauth:PkceLifespanMinutes", "2"),
                new("Oauth:PkceAuthorizationCodeLength", "32")
            });
            var refreshTokenRepository = Mocks.RefreshTokenRepository();

            var challengeManager = new ChallengeManager(challengeRepo, configuration);
            var tokenManager = new TokenManager(userManager, Mocks.NopLogger<TokenManager>(), configuration,
                refreshTokenRepository);

            _authController = new AuthController(userManager, productRepo, Mocks.NopLogger<AuthController>(),
                challengeManager, tokenManager);
        }

        [Test]
        public void EmptyLogin()
        {
            var result = _authController.Login(new AuthorizationRequest());
            Assert.AreEqual(typeof(ViewResult),result.GetType());
        }
        
        [Test]
        public async Task InvalidRequest()
        {
            var authorizationRequest = new AuthorizationRequest
            {
                client_id = "1",
                redirect_uri = new Uri("https://test.example.com/1")
            };
            var result = await _authController.Login(null,null,authorizationRequest);
            Assert.AreEqual(typeof(RedirectResult),result.GetType());
            
            var redirectUri = new Uri(((RedirectResult) result).Url).Query;
            var error = HttpUtility.ParseQueryString(redirectUri)["error"];
            
            Assert.AreEqual("invalid_request", error);
        }

     
    }
}