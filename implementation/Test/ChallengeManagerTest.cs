using Auth;
using Auth.Manager;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace Test
{
    public class ChallengeManagerTest
    {
        private WebApplicationFactory<Startup>? _factory;
        private IChallengeManager _challengeManager = null!;
        private IConfiguration _configuration = null!;


        [SetUp]
        public void SetupTest()
        {
            _factory = new CustomWebApplicationFactory<Startup>();
            var scope = _factory.Services.CreateScope();
            _challengeManager = scope.ServiceProvider.GetRequiredService<IChallengeManager>();
            _configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        }

        [TearDown]
        public void TearDownTest()
        {
            _factory?.Dispose();
            _factory = null;
        }


        [Test]
        public void ExistsEmpty()
        {
            var exists = _challengeManager.Exists("");
            Assert.IsFalse(exists);
        }

        [Test]
        public void Create()
        {
            const string codeChallenge = "12345678901232456789";
            var created = _challengeManager.Create(codeChallenge, new(), new());
            Assert.AreEqual(created.CodeChallenge, codeChallenge);

            Assert.NotNull(created.Code);
            var codeLength = _configuration.GetSection("Oauth:PkceAuthorizationCodeLength").Get<int>();
            Assert.AreEqual(codeLength, created.Code.Length);
        }

        [Test]
        public void ExistsCreated()
        {
            const string codeChallenge = "12345678901232456789";
            _challengeManager.Create(codeChallenge, new(), new());
            var exists = _challengeManager.Exists(codeChallenge);
            Assert.IsTrue(exists);
        }

        [Test]
        public void LoadEmpty()
        {
            var loaded = _challengeManager.Load("");
            Assert.IsNull(loaded);
        }

        [Test]
        public void LoadCreated()
        {
            const string codeChallenge = "12345678901232456789";
            _challengeManager.Create(codeChallenge, new(), new());

            var loaded = _challengeManager.Load(codeChallenge);

            Assert.NotNull(loaded);
            Assert.AreEqual(codeChallenge, loaded!.CodeChallenge);
        }

        [Test]
        public void RemoveCreated()
        {
            const string codeChallenge = "12345678901232456789";
            var created = _challengeManager.Create(codeChallenge, new(), new());

            _challengeManager.Remove(created);
            var afterRemove = _challengeManager.Load(codeChallenge);

            Assert.IsNull(afterRemove);
        }

        [Test]
        public void RemoveNonExisting()
        {
            const string codeChallenge = "12345678901232456789";
            var beforeRemove = _challengeManager.Load(codeChallenge);
            Assert.IsNull(beforeRemove);

            _challengeManager.Remove(new() {CodeChallenge = codeChallenge});
            var afterRemove = _challengeManager.Load(codeChallenge);

            Assert.IsNull(afterRemove);
        }
    }
}