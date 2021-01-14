using System;
using System.Threading.Tasks;
using Auth.Manager;
using Management.Data.Manager;
using Management.Data.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace Test.Manager
{
    public class TokenManagerTest
    {
        private WebApplicationFactory<Auth.Startup>? _factory;
        private ITokenManager _tokenManager = null!;
        private UserManager<User> _userManager = null!;
        private IProductManager _productManager = null!;
        private IConfiguration _configuration = null!;


        [SetUp]
        public void Setup()
        {
            _factory = new CustomWebApplicationFactory<Auth.Startup>();
            var scope = _factory.Services.CreateScope();
            _configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
            
            _tokenManager = scope.ServiceProvider.GetRequiredService<ITokenManager>();
            _userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
            _productManager = scope.ServiceProvider.GetRequiredService<IProductManager>();
        }

        [TearDown]
        public void TearDown()
        {
            _factory?.Dispose();
            _factory = null;
        }

        [Test]
        public async Task GenerateTokenResponse()
        {
            var user = await _userManager.FindByNameAsync("susi");
            var product = (await _productManager.Load("product-test-id"))!;
            var token = await _tokenManager.GenerateTokenResponse(user, product);
            Assert.AreEqual(128,token.refresh_token.Length);
            Assert.IsTrue(token.expiration > DateTime.UtcNow);
        }
    }
}