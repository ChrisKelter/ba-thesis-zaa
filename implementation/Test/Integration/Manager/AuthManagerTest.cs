using System.Threading.Tasks;
using Auth;
using Auth.Manager;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using OpenIddict.Abstractions;

namespace Test.Integration.Manager
{
    public class AuthManagerTest
    {
        private WebApplicationFactory<Startup>? _factory;
        private IServiceScope? _scope;

        private AuthManager _authManager = null!;


        [SetUp]
        public void SetupTest()
        {
            _factory = new CustomWebApplicationFactory<Startup>();
            _scope = _factory.Services.CreateScope();

            _authManager = _scope.ServiceProvider.GetRequiredService<AuthManager>();
        }

        [TearDown]
        public void TearDownTest()
        {
            _scope?.Dispose();
            _scope = null;
            
            _factory?.Dispose();
            _factory = null;
        }
        
        [Test]
        public async Task NullClientIdFormLogin()
        {
            var request = new OpenIddictRequest
            {
                ClientId = null
            };
            
            var loginResult = await _authManager.FormLogin(request);
            Assert.NotNull(loginResult);
            Assert.IsTrue(loginResult is ProductError);
        }
        
        [Test]
        public async Task InvalidClientIdFormLogin()
        {
            var request = new OpenIddictRequest
            {
                ClientId = "invalid"
            };
            
            var loginResult = await _authManager.FormLogin(request);
            Assert.NotNull(loginResult);
            Assert.IsTrue(loginResult is ProductError);
        }
        
        [Test]
        public async Task NullRedirectFormLogin()
        {
            var request = new OpenIddictRequest
            {
                ClientId = "management-client-id",
                RedirectUri = null
            };
            
            var loginResult = await _authManager.FormLogin(request);
            Assert.NotNull(loginResult);
            Assert.IsTrue(loginResult is ProductError);
        }
        
        [Test]
        public async Task InvalidRedirectFormLogin()
        {
            var request = new OpenIddictRequest
            {
                ClientId = "management-client-id",
                RedirectUri = "https://invalid.example.com"
            };
            
            var loginResult = await _authManager.FormLogin(request);
            Assert.NotNull(loginResult);
            Assert.IsTrue(loginResult is ProductError);
        }     
        
        [Test]
        public async Task InvalidCredentialsFormLogin()
        {
            var request = new OpenIddictRequest
            {
                ClientId = "management-client-id",
                RedirectUri = "https://management.example.com/login",
                Username = "invalid",
                Password = "invalid"
            };
            
            var loginResult = await _authManager.FormLogin(request);
            Assert.NotNull(loginResult);
            Assert.IsTrue(loginResult is AuthenticationError);
        }
        
        
        [Test]
        public async Task UnauthorizedProductFormLogin()
        {
            var request = new OpenIddictRequest
            {
                ClientId = "management-client-id",
                RedirectUri = "https://management.example.com/login",
                Username = "susi",
                Password = "Passwd1!"
            };
            
            var loginResult = await _authManager.FormLogin(request);
            Assert.NotNull(loginResult);
            Assert.IsTrue(loginResult is UnauthorizedError);
        }
        
        [Test]
        public async Task SuccessfulProductFormLogin()
        {
            var request = new OpenIddictRequest
            {
                ClientId = "management-client-id",
                RedirectUri = "https://management.example.com/login",
                Username = "admin",
                Password = "Passwd1!"
            };
            
            var loginResult = await _authManager.FormLogin(request);
            Assert.NotNull(loginResult);
            Assert.IsTrue(loginResult is Success);
        }
    }
}