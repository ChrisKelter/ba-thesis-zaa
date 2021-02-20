using System;
using System.Threading.Tasks;
using Auth;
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
    public class ChallengeManagerTest
    {
        private WebApplicationFactory<Startup>? _factory;
        private IServiceScope? _scope;

        private IChallengeManager _challengeManager = null!;
        private IConfiguration _configuration = null!;

        private User _user = null!;
        private Product _product = null!;

        [SetUp]
        public async Task Setup()
        {
            _factory = new CustomWebApplicationFactory<Startup>();
            _scope = _factory.Services.CreateScope();
            _challengeManager = _scope.ServiceProvider.GetRequiredService<IChallengeManager>();
            _configuration = _scope.ServiceProvider.GetRequiredService<IConfiguration>();

            var userManager = _scope.ServiceProvider.GetRequiredService<UserManager<User>>();
            var productManager = _scope.ServiceProvider.GetRequiredService<IProductManager>();

            _user = await userManager.FindByNameAsync("susi");
            _product = (await productManager.Load("product-test-id"))!;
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
        public async Task ExistsEmpty()
        {
            var exists = await _challengeManager.Exists("");
            Assert.IsFalse(exists);
        }

        [Test]
        public async Task Create()
        {
            const string codeChallenge = "12345678901232456789";
            var created = await _challengeManager.Create(codeChallenge, _user, _product);
            Assert.AreEqual(created.CodeChallenge, codeChallenge);

            Assert.NotNull(created.Code);
            var codeLength = _configuration.GetSection("Oauth:PkceAuthorizationCodeLength").Get<int>();
            Assert.AreEqual(codeLength, created.Code.Length);
        }

        [Test]
        public async Task ExistsCreated()
        {
            const string codeChallenge = "12345678901232456789";
            await _challengeManager.Create(codeChallenge, _user, _product);
            var exists = await _challengeManager.Exists(codeChallenge);
            Assert.IsTrue(exists);
        }

        [Test]
        public async Task LoadEmpty()
        {
            var loaded = await _challengeManager.Load("");
            Assert.IsNull(loaded);
        }

        [Test]
        public async Task LoadCreated()
        {
            const string codeChallenge = "12345678901232456789";
            await _challengeManager.Create(codeChallenge, _user, _product);

            var loaded = await _challengeManager.Load(codeChallenge);

            Assert.NotNull(loaded);
            Assert.AreEqual(codeChallenge, loaded!.CodeChallenge);
        }

        [Test]
        public async Task RemoveCreated()
        {
            const string codeChallenge = "12345678901232456789";
            var created = await _challengeManager.Create(codeChallenge, _user, _product);

            await _challengeManager.Remove(created);
            var afterRemove = await _challengeManager.Load(codeChallenge);

            Assert.IsNull(afterRemove);
        }

        [Test]
        public async Task RemoveNonExisting()
        {
            const string codeChallenge = "12345678901232456789";
            var beforeRemove = await _challengeManager.Load(codeChallenge);
            Assert.IsNull(beforeRemove);

            await _challengeManager.Remove(new PkceChallenge {CodeChallenge = codeChallenge});
            var afterRemove = await _challengeManager.Load(codeChallenge);

            Assert.IsNull(afterRemove);
        }
    }
}