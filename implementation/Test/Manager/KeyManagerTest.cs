using System.Threading.Tasks;
using Auth.Manager;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using NUnit.Framework;

namespace Test.Manager
{
    public class KeyManagerTest
    {
        private WebApplicationFactory<Auth.Startup>? _factory;
        private IServiceScope? _scope;

        private IKeyManager _keyManager = null!;

        [SetUp]
        public void Setup()
        {
            _factory = new CustomWebApplicationFactory<Auth.Startup>();
            _scope = _factory.Services.CreateScope();
            _keyManager = _scope.ServiceProvider.GetRequiredService<IKeyManager>();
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
        public async Task PublicKey()
        {
            var publicKey = await _keyManager.PublicKey();
            Assert.IsNotNull(publicKey);
            Assert.AreNotEqual(publicKey.PrivateKeyStatus, PrivateKeyStatus.Exists);
        }

        [Test]
        public async Task PrivateKey()
        {
            var privateKey = await _keyManager.PrivateKey();
            Assert.IsNotNull(privateKey);
            Assert.AreEqual(privateKey.PrivateKeyStatus, PrivateKeyStatus.Exists);
        }
    }
}