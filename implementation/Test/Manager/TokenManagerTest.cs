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
        private IServiceScope? _scope;

        
        private ITokenManager _tokenManager = null!;
        private UserManager<User> _userManager = null!;
        private IProductManager _productManager = null!;
        private IConfiguration _configuration = null!;


        [SetUp]
        public void Setup()
        {
            _factory = new CustomWebApplicationFactory<Auth.Startup>();
            _scope = _factory.Services.CreateScope();
            _configuration = _scope.ServiceProvider.GetRequiredService<IConfiguration>();

            _tokenManager = _scope.ServiceProvider.GetRequiredService<ITokenManager>();
            _userManager = _scope.ServiceProvider.GetRequiredService<UserManager<User>>();
            _productManager = _scope.ServiceProvider.GetRequiredService<IProductManager>();
        }

        [TearDown]
        public void TearDown()
        {
            _scope?.Dispose();
            _scope = null;
            
            _factory?.Dispose();
            _factory = null;
        }

        [Test]
        public async Task GenerateTokenResponse()
        {
            var user = await _userManager.FindByNameAsync("susi");
            var product = (await _productManager.Load("product-test-id"))!;
            var token = await _tokenManager.GenerateTokenResponse(user, product);
            Assert.AreEqual(_configuration.GetSection("Oauth:RefreshTokenLength").Get<uint>(),
                token.refresh_token.Length);
            Assert.IsTrue(token.expires_in > 0);
        }

        [Test]
        public async Task FindAndRemoveRefreshToken()
        {
            var user = await _userManager.FindByNameAsync("admin");
            var product = (await _productManager.Load("product-test-id"))!;
            var token = await _tokenManager.GenerateTokenResponse(user, product);

            var timeBeforeGenerate = DateTime.UtcNow;
            var found = await _tokenManager.FindAndRemoveRefreshToken(token.refresh_token);
            Assert.IsNotNull(found);
            Assert.AreEqual(token.refresh_token, found!.Token);
            Assert.AreEqual(product, found!.Product);
            Assert.AreEqual(user, found!.User);
            Assert.IsTrue(found.Expiration > timeBeforeGenerate);
        }
        
        [Test]
        public async Task FindAndRemoveRemovedRefreshToken()
        {
            var user = await _userManager.FindByNameAsync("admin");
            var product = (await _productManager.Load("product-test-id"))!;
            var token = await _tokenManager.GenerateTokenResponse(user, product);
            
            var found = await _tokenManager.FindAndRemoveRefreshToken(token.refresh_token);
            Assert.IsNotNull(found);
            
            var findAgain = await _tokenManager.FindAndRemoveRefreshToken(token.refresh_token);
            Assert.IsNull(findAgain);
        }
        
        [Test]
        public async Task FindAndRemoveInvalid(){
            var found = await _tokenManager.FindAndRemoveRefreshToken("invalid_refresh_token");
            
            Assert.IsNull(found);
        }
    }
}