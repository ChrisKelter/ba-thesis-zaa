using System.Threading.Tasks;
using Management;
using Management.Data.Manager;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace Test.Manager
{
    public class ADTest
    {
        private WebApplicationFactory<Startup>? _factory;
        private IServiceScope? _scope;

        private IActiveDirectoryManager _activeDirectoryManager = null!;


        [SetUp]
        public void SetupTest()
        {
            _factory = new CustomWebApplicationFactory<Startup>();
            _scope = _factory.Services.CreateScope();

            _activeDirectoryManager = _scope.ServiceProvider.GetRequiredService<IActiveDirectoryManager>();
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
        public async Task Test()
        {
            var user = await _activeDirectoryManager.Load("aduser");
            var users = await _activeDirectoryManager.Find("u");
        }
    }
}