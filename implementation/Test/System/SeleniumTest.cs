using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Auth.Manager;
using Management;
using Management.Data;
using Management.Data.Manager;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Remote;
using OpenQA.Selenium.Support.UI;

namespace Test.System
{
    public class SeleniumTest
    {
        // Management
        private SeleniumWebApplicationFactory<Startup>? _managementFactory;
        private IServiceScope? _managementScope;
        private ProductManager _productManager = null!;
        private UserManager _userManager = null!;
        private ZaaDbContext _zaaDbContext = null!;

        // Auth
        private SeleniumWebApplicationFactory<Auth.Startup>? _authFactory;
        private IServiceScope? _authScope;
        private AuthManager _authManager = null!;

        private void SetupFactoriesAndManagers()
        {
            // Management
            _managementFactory = new SeleniumWebApplicationFactory<Startup>();
            _managementScope = _managementFactory.Services.CreateScope();
            _productManager = _managementScope.ServiceProvider.GetRequiredService<ProductManager>();
            _userManager = _managementScope.ServiceProvider.GetRequiredService<UserManager>();
            _zaaDbContext = _managementScope.ServiceProvider.GetRequiredService<ZaaDbContext>();
            
            // Auth
            /*_authFactory = new SeleniumWebApplicationFactory<Auth.Startup>();
            _authScope = _authFactory.Services.CreateScope();
            _authManager = _authScope.ServiceProvider.GetRequiredService<AuthManager>();*/
        }

        private async Task WaitForAngularClient()
        {
            Thread.Sleep(10000);//waits min 10 seconds
            
            var client = _managementFactory?.CreateClient();
            if (client != null && _managementFactory != null)
            {
                HttpResponseMessage response;
                response = await client.GetAsync(_managementFactory.RootUri);
                while (response.StatusCode != HttpStatusCode.OK)
                {
                    Thread.Sleep(2000);
                    response = await client.GetAsync(_managementFactory.RootUri);
                }
            }
            
            
        }

        private void DisposeFactories()
        {
            // Management
            _managementScope?.Dispose();
            _managementScope = null;
            _managementFactory?.Dispose();
            _managementFactory = null;
            
            // Auth
            _authScope?.Dispose();
            _authScope = null;
            _authFactory?.Dispose();
            _authFactory = null;
        }

        [OneTimeSetUp]
        public async Task OneTimeSetUo()
        {
            SetupFactoriesAndManagers();
            await _zaaDbContext.Database.EnsureDeletedAsync();
            await WaitForAngularClient();
        }

        [OneTimeTearDown]
        public void DisposeWebFactories()
        {
            DisposeFactories();
        }
        
        [SetUp]
        public void SetupTest()
        {
            _zaaDbContext.Database.EnsureCreated();
            try
            {
                Utilities.InitializeDbForTests(_zaaDbContext);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Failed to insert data for test");
            }
        }

        [TearDown]
        public void TearDownTest()
        {
            _zaaDbContext.Database.EnsureDeleted();
        }
        
        [Test]
        public void TestWithFirefoxDriver()
        {
            HttpClient? client = _managementFactory?.CreateClient();
            HttpClient? authClient = _authFactory?.CreateClient();

            var ffOptions = new FirefoxOptions();
            ffOptions.AcceptInsecureCertificates = true;

            using (var driver = new FirefoxDriver(ffOptions))
            {
                driver.Navigate().GoToUrl(_managementFactory?.RootUri);
                var rememberLoginSlide = driver.FindElement(By.Id("login-remember"));
                var tryWindowsAuthSlide = driver.FindElement(By.Id("login-tryWindows"));
                var loginButton = driver.FindElement(By.Id("login-button"));
                
                Assert.IsTrue(rememberLoginSlide.Displayed);
                Assert.IsTrue(tryWindowsAuthSlide.Displayed);
                Assert.IsTrue(loginButton.Displayed);
                
                tryWindowsAuthSlide.Click();
                loginButton.Click();
            }
        }

        [Test]
        public void secondTest()
        {
            
        }
    }
}