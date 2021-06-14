using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Auth;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using NUnit.Framework;

namespace Test.Integration.Controller
{
    public class DiscoveryControllerTest
    {
        private CustomWebApplicationFactory<Startup>? _factory;
        private HttpClient _client = null!;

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
        public async Task OpenIdConfiguration()
        {
            var response = await _client.GetAsync("/.well-known/openid-configuration");
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var responseString = await response.Content.ReadAsStringAsync();

            var config = OpenIdConnectConfiguration.Create(responseString);
            Assert.IsNotNull(config);
        }

        [Test]
        public async Task Jwks()
        {
            var response = await _client.GetAsync("/.well-known/jwks");
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var responseString = await response.Content.ReadAsStringAsync();

            var jsonWebKeySet = JsonWebKeySet.Create(responseString);
            Assert.IsNotNull(jsonWebKeySet);
        }
    }
}