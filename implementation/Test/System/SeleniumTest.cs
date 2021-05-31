using System;
using Auth.Manager;
using Management;
using Management.Data;
using Management.Data.Manager;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Remote;
using Test.System.Pom;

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
        private RemoteWebDriver _driver = null!;
        private string _managementRoot = null!;
        private string _authRoot = null!;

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
        public void SetupTest()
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
            _driver = new ChromeDriver();
        }

        [TearDown]
        public void TearDownTest()
        {
            _driver.Quit();
            _zaaDbContext.Database.EnsureDeleted();
        }


        [TestCase("susi", "Passwd1!", "Susi Kaufgern")]
        [TestCase("admin", "Passwd1!", "Admin Istrator")]
        public void SuccessfulFormLogin(string username, string password, string fullName)
        {
            _driver.Navigate().GoToUrl(_managementRoot);
            ManageLoginPage manageLoginPage = new(_driver, _managementRoot);
            Assert.IsTrue(manageLoginPage.AllDisplayed());

            manageLoginPage.ToggleWindowsAuth();
            manageLoginPage.StartLogin();

            AuthLoginPage authLoginPage = new(_driver, _authRoot);
            Assert.IsTrue(authLoginPage.AllDisplayed());

            authLoginPage.Login(username, password);

            Console.Out.WriteLine(_driver.Url);

            SecuredPage securedPage = new(_driver, _managementRoot);

            Assert.AreEqual(fullName, securedPage.MyName);
        }
    }
}