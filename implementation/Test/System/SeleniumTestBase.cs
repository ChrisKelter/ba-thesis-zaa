using System;
using Auth.Manager;
using Management;
using Management.Data;
using Management.Data.Manager;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Remote;

namespace Test.System
{
    public abstract class SeleniumTestBase
    {
        public static TimeSpan DefaultTimeOut = TimeSpan.FromSeconds(2);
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
        protected RemoteWebDriver _driver = null!;
        protected string _managementRoot = null!;
        protected string _authRoot = null!;

        private void SetupFactoriesAndManagers()
        {
            // Management
            _managementFactory = new SeleniumWebApplicationFactory<Startup>();
            _managementScope = _managementFactory.Services.CreateScope();
            _productManager = _managementScope.ServiceProvider.GetRequiredService<ProductManager>();
            _userManager = _managementScope.ServiceProvider.GetRequiredService<UserManager>();
            _zaaDbContext = _managementScope.ServiceProvider.GetRequiredService<ZaaDbContext>();
            _managementRoot = _managementFactory!.RootUri!;

            // Auth
            _authFactory = new SeleniumWebApplicationFactory<Auth.Startup>();
            _authScope = _authFactory.Services.CreateScope();
            _authManager = _authScope.ServiceProvider.GetRequiredService<AuthManager>();
            _authRoot = _authFactory!.RootUri!;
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
        public void OneTimeSetUp()
        {
            SetupFactoriesAndManagers();
            _zaaDbContext.Database.EnsureDeleted();
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            DisposeFactories();
        }

        [SetUp]
        public virtual void SetupTest()
        {
            _zaaDbContext.Database.EnsureCreated();
            try
            {
                Utilities.InitializeDbForSelenium(_zaaDbContext);
            }
            catch (Exception)
            {
                Console.Error.WriteLine("Failed to insert data for test");
                throw;
            }

            // _driver = new FirefoxDriver(new FirefoxOptions {AcceptInsecureCertificates = true});
            var chromeOptions = new ChromeOptions();
            _driver = new ChromeDriver(chromeOptions);
        }

        [TearDown]
        public void TearDownTest()
        {
            _driver.Quit();
            _zaaDbContext.Database.EnsureDeleted();
        }
    }
}